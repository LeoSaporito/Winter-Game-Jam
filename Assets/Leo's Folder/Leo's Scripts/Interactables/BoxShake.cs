using System.Security.Cryptography;
using UnityEngine;
using System.Collections;

public class BoxShake : MonoBehaviour
{
    [Header("Object Shake")]
    public float duration;
    public AnimationCurve curve;
    public Coroutine powerMeterShakeCoroutine;
    private float shakePower;
    public float dampenShake;
    public void StartShakeCoroutine(float throwPower)
    {
        if (powerMeterShakeCoroutine == null)
        {
            powerMeterShakeCoroutine = StartCoroutine(ShakeObj(throwPower));
        }

        shakePower = throwPower;
    }
    private IEnumerator ShakeObj(float throwPower)
    {
        GameObject grabbedObjSprite = GetComponentInChildren<SpriteRenderer>().gameObject;

        float currentTime = 0;
        Vector2 originalPos = transform.position;

        while (currentTime < duration)
        {
            //grabbedObjSprite.transform.position = Random.insideUnitCircle * curve.Evaluate(currentTime / duration);
            grabbedObjSprite.transform.position = originalPos + (Random.insideUnitCircle * shakePower) / dampenShake;

            currentTime += Time.deltaTime;
            yield return null;
        }

        grabbedObjSprite.transform.position = transform.position;
        powerMeterShakeCoroutine = null;

        yield return null;
    }
    public void StopShakeCoroutine()
    {
        if (powerMeterShakeCoroutine != null)
        {
            StopCoroutine(powerMeterShakeCoroutine);
            powerMeterShakeCoroutine = null;
        }
    }
}
