using UnityEngine;

public class PlayFireSlash : MonoBehaviour
{
    public void PlayFireSlashSound()
    {
        SoundManager.PlaySound(SoundType.FIRESLASH, 1f);
    }
}
