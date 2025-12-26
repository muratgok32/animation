using UnityEngine;

public class KediSevme : MonoBehaviour
{
    AudioSource sesKutusu;
    Transform kamera;

    // Mesafeyi Unity'den 1.5 veya 1.8 yapabilirsin (Kedi 2 metrede duruyor)
    public float tetiklenmeMesafesi = 1.5f;

    bool zatenMiyavliyor = false;

    void Start()
    {
        sesKutusu = GetComponent<AudioSource>();
        kamera = Camera.main.transform;
    }

    void Update()
    {
        // --- YENÝ EKLENEN KISIM ---
        // Oyun açýldýktan sonraki ilk 2 saniye HÝÇBÝR ÞEY YAPMA (Bekle)
        if (Time.timeSinceLevelLoad < 2.0f) return;
        // --------------------------

        float mesafe = Vector3.Distance(transform.position, kamera.position);

        // Mesafe ayarýmýzdan (1.5) daha yakýna girerse
        if (mesafe < tetiklenmeMesafesi && !zatenMiyavliyor)
        {
            Miyavla();
        }

        // Uzaklaþýnca (Mesafe + 0.5m) sistemi tekrar kur
        if (mesafe > tetiklenmeMesafesi + 0.5f)
        {
            zatenMiyavliyor = false;
        }
    }

    void Miyavla()
    {
        if (!sesKutusu.isPlaying)
        {
            sesKutusu.Play();
            zatenMiyavliyor = true;
        }
    }

    void OnMouseDown()
    {
        Miyavla();
    }
}
