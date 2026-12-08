using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace SixTargets
{
    [Serializable]
    public sealed class UserProfile
    {
        public string id;
        public string name;
        public string createdAtUtc;
    }

    [Serializable]
    public sealed class UserListData
    {
        public string currentId;
        public List<UserProfile> users = new List<UserProfile>();
    }

    /// <summary>
    /// One data root per user. All sessions, calibration files and records are
    /// scoped to the current user so multiple people can share one install.
    /// </summary>
    public static class UserManager
    {
        private const string CurrentIdKey = "sixTargets.currentUser";
        private static readonly List<UserProfile> UsersInternal = new List<UserProfile>();
        private static UserProfile _current;
        private static bool _initialized;

        public static string RootDirectory =>
            Path.Combine(Application.persistentDataPath, "Users");

        public static string DataDirectory =>
            Path.Combine(RootDirectory, _current != null ? _current.id : "default", "AimData");

        public static UserProfile Current
        {
            get
            {
                EnsureInitialized();
                return _current;
            }
        }

        public static IReadOnlyList<UserProfile> Users
        {
            get
            {
                EnsureInitialized();
                return UsersInternal;
            }
        }

        public static void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            Directory.CreateDirectory(RootDirectory);
            Load();
            if (UsersInternal.Count == 0)
            {
                CreateInternal("默认用户", true);
            }

            var stored = PlayerPrefs.GetString(CurrentIdKey, string.Empty);
            var selected = Find(stored) ?? UsersInternal[0];
            _current = selected;
            PlayerPrefs.SetString(CurrentIdKey, _current.id);
            PlayerPrefs.Save();
            Directory.CreateDirectory(DataDirectory);
        }

        public static UserProfile Create(string name)
        {
            EnsureInitialized();
            name = NormalizeName(name);
            if (string.IsNullOrEmpty(name))
            {
                name = "用户 " + (UsersInternal.Count + 1);
            }

            var profile = CreateInternal(name, false);
            Save();
            return profile;
        }

        public static bool Switch(string id)
        {
            EnsureInitialized();
            var profile = Find(id);
            if (profile == null)
            {
                return false;
            }

            _current = profile;
            PlayerPrefs.SetString(CurrentIdKey, _current.id);
            PlayerPrefs.Save();
            Directory.CreateDirectory(DataDirectory);
            return true;
        }

        private static UserProfile CreateInternal(string name, bool migrateLegacy)
        {
            var profile = new UserProfile
            {
                id = Guid.NewGuid().ToString("N").Substring(0, 10),
                name = name,
                createdAtUtc = DateTime.UtcNow.ToString("o")
            };
            UsersInternal.Add(profile);
            _current = profile;
            Directory.CreateDirectory(Path.Combine(RootDirectory, profile.id, "AimData"));
            if (migrateLegacy)
            {
                MigrateLegacyData(profile.id);
                MigrateLegacyPrefs(profile.id);
            }

            Save();
            return profile;
        }

        private static void MigrateLegacyPrefs(string userId)
        {
            var prefix = "sixTargets." + userId + ".";
            if (PlayerPrefs.HasKey(prefix + "bestScore"))
            {
                return;
            }

            CopyInt("bestScore", prefix + "bestScore");
            CopyFloat("bestAccuracy", prefix + "bestAccuracy");
            CopyInt("bestCombo", prefix + "bestCombo");
            CopyInt("games", prefix + "games");
            if (PlayerPrefs.HasKey("sixTargets.sensitivity"))
            {
                PlayerPrefs.SetFloat(prefix + "sensitivity",
                    PlayerPrefs.GetFloat("sixTargets.sensitivity", 0.4f));
            }
        }

        private static void CopyInt(string oldKey, string newKey)
        {
            if (PlayerPrefs.HasKey("sixTargets." + oldKey))
            {
                PlayerPrefs.SetInt(newKey, PlayerPrefs.GetInt("sixTargets." + oldKey, 0));
            }
        }

        private static void CopyFloat(string oldKey, string newKey)
        {
            if (PlayerPrefs.HasKey("sixTargets." + oldKey))
            {
                PlayerPrefs.SetFloat(newKey, PlayerPrefs.GetFloat("sixTargets." + oldKey, 0f));
            }
        }

        private static void MigrateLegacyData(string userId)
        {
            try
            {
                var legacy = Path.Combine(Application.persistentDataPath, "AimData");
                if (!Directory.Exists(legacy))
                {
                    return;
                }

                var target = Path.Combine(RootDirectory, userId, "AimData");
                Directory.CreateDirectory(target);
                foreach (var file in Directory.GetFiles(legacy, "*.json"))
                {
                    var destination = Path.Combine(target, Path.GetFileName(file));
                    if (!File.Exists(destination))
                    {
                        File.Copy(file, destination);
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("User data migration skipped: " + exception.Message);
            }
        }

        private static UserProfile Find(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            for (var i = 0; i < UsersInternal.Count; i++)
            {
                if (UsersInternal[i].id == id)
                {
                    return UsersInternal[i];
                }
            }

            return null;
        }

        private static string NormalizeName(string name)
        {
            name = (name ?? string.Empty).Trim();
            if (name.Length > 16)
            {
                name = name.Substring(0, 16);
            }

            return name;
        }

        private static void Load()
        {
            UsersInternal.Clear();
            var path = Path.Combine(RootDirectory, "users.json");
            if (!File.Exists(path))
            {
                return;
            }

            try
            {
                var data = JsonUtility.FromJson<UserListData>(File.ReadAllText(path));
                if (data != null && data.users != null)
                {
                    for (var i = 0; i < data.users.Count; i++)
                    {
                        if (data.users[i] != null && !string.IsNullOrEmpty(data.users[i].id))
                        {
                            UsersInternal.Add(data.users[i]);
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("User list load failed: " + exception.Message);
            }
        }

        private static void Save()
        {
            try
            {
                Directory.CreateDirectory(RootDirectory);
                var data = new UserListData
                {
                    currentId = _current != null ? _current.id : string.Empty,
                    users = UsersInternal
                };
                File.WriteAllText(Path.Combine(RootDirectory, "users.json"),
                    JsonUtility.ToJson(data, true), new UTF8Encoding(false));
            }
            catch (Exception exception)
            {
                Debug.LogWarning("User list save failed: " + exception.Message);
            }
        }
    }

    public static class UserPrefs
    {
        private static string Key(string key)
        {
            UserManager.EnsureInitialized();
            return "sixTargets." + UserManager.Current.id + "." + key;
        }

        public static int GetInt(string key, int fallback)
        {
            return PlayerPrefs.GetInt(Key(key), fallback);
        }

        public static void SetInt(string key, int value)
        {
            PlayerPrefs.SetInt(Key(key), value);
        }

        public static float GetFloat(string key, float fallback)
        {
            return PlayerPrefs.GetFloat(Key(key), fallback);
        }

        public static void SetFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(Key(key), value);
        }
    }
}
