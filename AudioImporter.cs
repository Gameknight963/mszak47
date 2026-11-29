using UnityEngine;

namespace mszguns
{
    public static class AudioImporter
    {
        public static AudioClip Load(string filePath)
            => VoidLib2.AudioImporter.NAudio.Load(filePath);
    }
}
