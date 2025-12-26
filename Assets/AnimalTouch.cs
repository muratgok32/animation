using UnityEngine;

public class AnimalTouch : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Geyiðin üzerindeki Audio Source bileþenini bulur
        audioSource = GetComponent<AudioSource>();

        // Oyun baþlar baþlamaz sesin çalmasýný engeller (Garanti önlem)
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.Stop();
        }
    }

    // Parmaðýndaki "Joint" objesi hayvana deðdiðinde çalýþýr
    void OnTriggerEnter(Collider other)
    {
        // Sadece ismi "Joint" içeren bir parça dokunursa sesi çal
        if (other.name.Contains("Joint"))
        {
            if (audioSource != null && !audioSource.isPlaying)
            {
                audioSource.Play();
                Debug.Log("Baþarýyla parmak ile dokunuldu!");
            }
        }
    }
}
