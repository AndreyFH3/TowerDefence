using UnityEngine;
namespace Core
{
    public class SaveSystem 
    {
        public T Get<T>(string id) where T : class
        {
            if (!PlayerPrefs.HasKey(id))
                return null;
            
            var data = PlayerPrefs.GetString(id);
            try
            {
                return JsonUtility.FromJson<T>(data);
            }
            catch (System.ArgumentException exception)
            {
                Debug.LogWarning($"Could not read save '{id}'. {exception.Message}");
                return null;
            }
        }

        public void Save(object obj, string key)
        {
            var data = JsonUtility.ToJson(obj);
            try
            {
                PlayerPrefs.SetString(key, data);
                PlayerPrefs.Save();
            }
            catch (PlayerPrefsException exception)
            {
                Debug.LogError($"Could not write save '{key}'. {exception.Message}");
            }
        }
    }
}
