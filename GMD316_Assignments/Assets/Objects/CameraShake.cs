using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public float shakeDuration = 1f;
    public float shakeMagnitude = 2f;
    public float dampingSpeed = 1f;

    public void TriggerShake()
    {
        StartCoroutine(Shake());
    }


    private IEnumerator Shake()
    {
        float currentTime = 0f;
        Vector3 initialPosition = transform.position;
        while(currentTime < shakeDuration)
        {
            float magnitude = shakeMagnitude * Mathf.Exp(-dampingSpeed * currentTime);
            float xOffset = Random.Range(-1f, 1f) * magnitude;
            float yOffset = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(initialPosition.x + xOffset, initialPosition.y + yOffset, initialPosition.z);
            currentTime += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = initialPosition;
        
    }



}
