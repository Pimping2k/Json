using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace SimpleSaves
{
    public class SaveSystem
    {
        private static string PATH => Application.persistentDataPath;        
        
        private readonly JsonSerializerSettings _newtonSettings = new()
        {
            Formatting = Formatting.Indented,
            TypeNameHandling = TypeNameHandling.Auto,
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };

        public void Save<T>(T data, string fileName) where T : class
        {
            try
            {
                var fullPath = Path.Combine(PATH, fileName);
                var json = JsonUtility.ToJson(data, true);

                File.WriteAllText(fullPath, json);
                Debug.Log($"Saved {fileName}");
            }
            catch (Exception _)
            {
                Debug.LogError($"Issue for save{fileName}");
            }
        }

        public T Load<T>(string fileName) where T : class
        {
            var fullPath = Path.Combine(PATH, fileName);

            if (!File.Exists(fullPath))
            {
                Debug.LogWarning($"Did not found {fileName}");
                return null;
            }

            try
            {
                var json = File.ReadAllText(fullPath);
                T data = JsonUtility.FromJson<T>(json);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"Issue for load {fileName}");
                return null;
            }
        }
        
        public void SaveNewton<T>(T data, string fileName) where T : class
        {
            try
            {
                var fullPath = Path.Combine(PATH, fileName);
                var json = JsonConvert.SerializeObject(data, _newtonSettings);

                File.WriteAllText(fullPath, json);
                Debug.Log($"[Newtonsoft] Saved {fileName}");
            }
            catch (Exception e)
            {
                Debug.LogError($"Issue for Newton save {fileName}: {e.Message}");
            }
        }

        public T LoadNewton<T>(string fileName) where T : class
        {
            var fullPath = Path.Combine(PATH, fileName);

            if (!File.Exists(fullPath))
            {
                Debug.LogWarning($"[Newtonsoft] Did not found {fileName}");
                return null;
            }

            try
            {
                var json = File.ReadAllText(fullPath);
                
                T data = JsonConvert.DeserializeObject<T>(json, _newtonSettings);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"Issue for Newton load {fileName}: {e.Message}");
                return null;
            }
        }
    }
}