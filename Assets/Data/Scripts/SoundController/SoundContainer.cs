using UnityEngine;
[CreateAssetMenu(fileName = "SoundData", menuName = "Game/SoundDatabase")]
public class SoundContainer : ScriptableObject
{
    [System.Serializable]
    public class SoundEntry
    {
        public string Id;
        public AudioClip Clip;
    }

    public SoundEntry[] _sfxSounds;
    public SoundEntry[] _music;

    public AudioClip GetSfx(string id)
    {
        return FindClip(_sfxSounds, id);
    }

    public AudioClip GetMusic(string id)
    {
        return FindClip(_music, id);
    }

    private static AudioClip FindClip(SoundEntry[] entries, string id)
    {
        if (entries == null)
            return null;

        foreach (var entry in entries)
            if (entry != null && entry.Id == id)
                return entry.Clip;

        return null;
    }
}
