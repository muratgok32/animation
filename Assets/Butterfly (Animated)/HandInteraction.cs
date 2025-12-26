using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class HandInteraction : MonoBehaviour
{
    public ARHumanBodyManager bodyManager;
    public GameObject handCursor;
    public GameObject targetObject;
    public float catchDistance = 0.5f; // Mesafeyi biraz artýrdým, daha kolay olsun

    void Update()
    {
        // Tüm insanlarý tara
        foreach (var humanBody in bodyManager.trackables)
        {
            // Eðer bir insan algýlandýysa (Kemiklere bakmaksýzýn)
            if (humanBody.trackingState != TrackingState.None)
            {
                // Topu direkt o insanýn VÜCUT MERKEZÝNE (Göbeðine) taþý
                // (Eðer top çok aþaðýda kalýrsa sonuna + Vector3.up ekleriz)
                Vector3 targetPosition = humanBody.transform.position;

                // Biraz yukarý kaldýralým (Göðüs hizasý olsun)
                targetPosition.y += 1.2f;

                if (handCursor != null)
                {
                    handCursor.transform.position = targetPosition;
                    handCursor.SetActive(true);
                }

                // Yakalama Kontrolü
                if (targetObject != null && targetObject.activeSelf)
                {
                    float distance = Vector3.Distance(targetPosition, targetObject.transform.position);
                    if (distance < catchDistance)
                    {
                        targetObject.SetActive(false); // Kelebeði yakala
                    }
                }
            }
        }
    }
}
