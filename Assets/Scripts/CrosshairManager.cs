using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class CrosshairManager : MonoBehaviour
{
    public static CrosshairManager Instance { get; private set; }

    public Image crosshairImg;
    public Vector3 baseScale = Vector3.one;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        baseScale = crosshairImg.transform.localScale;
    }

    public void SetCrosshair(Sprite crosshairToSet, Vector3? scaleSet = null)
    {
        crosshairImg.sprite = crosshairToSet;
        if (scaleSet != null)
        {
            crosshairImg.transform.localScale = (Vector3)scaleSet;
            baseScale = (Vector3)scaleSet;
        }
        else
        {
            crosshairImg.transform.localScale = Vector3.one;
            baseScale = Vector3.one;
        }
    }

    public void CrosshairImpulse(float amount, float timeInwards, float timeOutwards)
    {
        StopAllCoroutines();
        StartCoroutine(Pulse(amount, timeInwards, timeOutwards));
    }

    IEnumerator Pulse(float amount, float timeInwards, float timeOutwards)
    {
        for (float t = 0; t < timeInwards; t += Time.deltaTime)
        {
            crosshairImg.transform.localScale = Vector3.Lerp(baseScale, baseScale * amount, t / timeInwards);
            yield return null;
        }

        for (float t = 0; t < timeOutwards; t += Time.deltaTime)
        {
            crosshairImg.transform.localScale = Vector3.Lerp(baseScale * amount, baseScale, t / timeOutwards);
            yield return null;
        }

        crosshairImg.transform.localScale = baseScale;
    }
}
