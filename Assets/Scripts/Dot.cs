using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Dot : MonoBehaviour
{
    private GridSettings settings;
    public RectTransform rectTransform;
    private float distanceToCorner;
    private float baseScale;

    private RawImage rawImage;
    private Material dotMaterial;

    private void Start()
    {
        distanceToCorner = Mathf.Sqrt(Mathf.Pow(Screen.width / 2f, 2) + Mathf.Pow(Screen.height / 2f, 2));
    }

    private void Update()
    {
        if (settings.BreatheOn)
        {
            Breathe();
        }
    }

    public void Initialize(GridSettings settings)
    {
        this.settings = settings;
        rectTransform = GetComponent<RectTransform>();

        rawImage = GetComponent<RawImage>();
        dotMaterial = Instantiate(rawImage.material);
        rawImage.material = dotMaterial;
    }

    public void UpdatePos(Vector2 position)
    {
        rectTransform.anchoredPosition = position;
        UpdateSize();
    }

    public void UpdateSize()
    {
        Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);
        float distance = Vector2.Distance(rectTransform.anchoredPosition, center);

        float t = Mathf.InverseLerp(settings.ScalingStart * distanceToCorner, settings.ScalingEnd * distanceToCorner, distance);
        float size = Mathf.Lerp(settings.SizeStart, settings.SizeEnd, t);

        if (t <= settings.Cutoff)
        {
            SetSize(0f);

        } else { SetSize(size); }
    }

    public void UpdateAlpha()
    {
        float alpha = 1f;

        if (settings.AlphaOn)
        {
            float size = Mathf.InverseLerp(settings.SizeStart, settings.SizeEnd, rectTransform.localScale.x);
            alpha = Mathf.Lerp(settings.AlphaStart, settings.AlphaEnd, size);
        }

        dotMaterial.SetFloat("_Alpha", alpha);
    }

    public IEnumerator ChangeSize(float endSize)
    {
        float elapsedTime = 0f;

        while (elapsedTime < settings.DotTransitionTime)
        {
            yield return null;

            float t = elapsedTime / settings.DotTransitionTime;
            float easedT = Mathf.Sin(Mathf.PI * t / 2);
            float size = Mathf.Lerp(settings.SizeStart, settings.SizeEnd, easedT);

            SetSize(size);

            elapsedTime += Time.deltaTime;
        }

        SetSize(settings.SizeEnd);
    }

    public void SetSize(float scale)
    {
        rectTransform.localScale = new Vector3(scale, scale, 1);
        baseScale = scale;

        if (settings.AlphaOn)
        {
            UpdateAlpha();
        }
    }

    // overload to not set base size for breathing effect
    public void SetSize(float size, bool setBaseScale)
    {
        rectTransform.localScale = new Vector3(size, size, 1);
        if (setBaseScale) { baseScale = size; }

        if (settings.AlphaOn)
        {
            UpdateAlpha();
        }
    }

    private void Breathe()
    {
        float angle = settings.AnimationAngle;
        float waveLength = settings.WaveLength;
        float breathingSpeed = settings.BreathingSpeed;
        float breathingAmplitude = settings.BreathingAmplitude;

        float angleRad = angle * Mathf.Deg2Rad;
        float projectedPos = (-rectTransform.anchoredPosition.x * Mathf.Cos(angleRad)) +
                             (rectTransform.anchoredPosition.y * Mathf.Sin(angleRad));
        float offset = projectedPos / waveLength;

        float speed = Mathf.PI / breathingSpeed;
        float wave = (1f + Mathf.Sin(Time.time * speed + offset)) / 2f;
        float normalizedWave = Mathf.Lerp(baseScale, baseScale * breathingAmplitude, wave);

        SetSize(normalizedWave, false);
    }
}