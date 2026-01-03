using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridHandler : MonoBehaviour
{
    [SerializeField] GridSettings settings;
    [SerializeField] GameObject spritePrefab;

    private int amountY;
    private int amountX;
    private int currentDots;

    private List<Dot> dots = new List<Dot>();

    private void Awake()
    {
        // fix anchor position
        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = new Vector3(-Screen.width / 2f, -Screen.height / 2f, 0);

        InitializeGrid();
    }

    private void Update()
    {
        if (settings.Transition)
        {
            settings.Transition = false;
            StartCoroutine(PlayTransition());
        }
    }

    private void InitializeGrid()
    {
        int maxRows = settings.valuesInt[Grid.Rows].Max;
        int maxY = maxRows + 1;
        int maxX = maxRows * 2;
        int maxDots = maxY * maxX; 

        for (int i = 0; i < maxDots; i++)
        {
            GameObject newDot = Instantiate(spritePrefab, transform);
            Dot dotScript = newDot.GetComponent<Dot>();
            dotScript.Initialize(settings);
            dots.Add(dotScript);
        }

        currentDots = dots.Count;
    }

    public void UpdateDotCount()
    {
        // one extra row to ensure dots are properly visible with shifting
        amountY = settings.Rows + 1;
        amountX = settings.Rows * 2;

        int requiredDots = amountX * amountY;

        if (currentDots <= requiredDots)
        {
            for (int i = currentDots; i < requiredDots; i++)
            {
                dots[i].gameObject.SetActive(true);
            }
        }
        else if (currentDots > requiredDots)
        {
            for (int i = requiredDots; i < currentDots; i++)
            {
                dots[i].gameObject.SetActive(false);
            }
        }

        currentDots = requiredDots;
        UpdateGrid();
    }

    public void UpdateDotSize()
    {
        foreach (Dot dot in dots)
        {
            dot.UpdateSize();
        }
    }

    public void UpdateDotAlpha()
    {
        foreach (Dot dot in dots)
        {
            dot.UpdateAlpha();
        }
    }

    public void UpdateGrid()
    {
        int index = 0;
        float gridSpaceY = Screen.height / (settings.Rows - 1);
        float shiftAmount = settings.ShiftY * gridSpaceY;

        for (int x = 0; x < amountX; x++)
        {
            for (int y = 0; y < amountY; y++)
            {
                float posX = Mathf.Lerp(0, Screen.width, (float)x / (amountX - 1));
                float posY = Mathf.Lerp(0, Screen.height + 2 * gridSpaceY, (float)y / amountY);

                // change shifting and offset
                posY += x * shiftAmount;
                posY = Mathf.Repeat(posY, Screen.height + (2 * gridSpaceY)) - gridSpaceY;

                Vector2 position = new Vector2(posX, posY);

                dots[index].UpdatePos(position);
                index++;
            }
        }

        index = 0;
        for (int x = 0; x < amountX; x++)
        {
            for (int y = 0; y < amountY; y++)
            {
                dots[index].UpdateSize();
                index++;
            }
        }
    }

    public IEnumerator PlayTransition()
    {
        float elapsedTime = 0f;
        List<Dot> animatedDots = new List<Dot>(dots);

        foreach (Dot dot in animatedDots)
        {
            dot.SetSize(0f);
        }

        while (elapsedTime < settings.TransitionTime)
        {
            float t = elapsedTime / settings.TransitionTime;
            float easedT = (1 - Mathf.Cos(Mathf.PI * t)) / 2f;

            // angled line
            float bottomDotPos = -Mathf.Tan(settings.AnimationAngle * Mathf.Deg2Rad) * Screen.height;
            float easedPos = Mathf.Lerp(0f, Screen.width - bottomDotPos, easedT);

            // calculate line intersections with screen top and bottom
            Vector2 bottomPoint = new Vector2(bottomDotPos + easedPos, 0);
            Vector2 topPoint = new Vector2(easedPos, Screen.height);

            for (int i = animatedDots.Count - 1; i >= 0;  i--)
            {
                Dot dot = animatedDots[i];

                if (IsLeft(dot, bottomPoint, topPoint))
                {
                    StartCoroutine(dot.ChangeSize(settings.SizeEnd));
                    animatedDots.RemoveAt(i);
                }
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }

    private bool IsLeft(Dot dot, Vector2 a, Vector2 b)
    {
        Vector2 c = dot.rectTransform.anchoredPosition;
        return (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x) > 0;
    }
}