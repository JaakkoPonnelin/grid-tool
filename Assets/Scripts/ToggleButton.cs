using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToggleButton : MonoBehaviour
{
    [SerializeField] GameObject[] toggleList;

    private GridSettings settings;
    private GridHandler handler;

    private void Start()
    {
        settings = GameObject.Find("Main Camera").gameObject.GetComponent<GridSettings>();
        handler = GameObject.Find("GridContainer").gameObject.GetComponent<GridHandler>();
    }

    public void Toggle(Grid param)
    {
        Toggle toggle = gameObject.GetComponent<Toggle>();
        bool state = toggle.isOn;

        foreach (GameObject gameObject in toggleList)
        {
            Slider slider = gameObject.GetComponent<Slider>();
            TMP_InputField inputField = gameObject.GetComponent<TMP_InputField>();

            if (slider != null)
            {
                slider.interactable = state;
            }
            else if (inputField != null)
            {
                inputField.interactable = state;
            }

            settings.valuesBool[param] = new Values<bool>(state, state, state);
        }
    }

    public void ToggleAlpha()
    {
        Toggle(Grid.AlphaOn);
        handler.UpdateDotAlpha();
    }

    public void ToggleBreathing()
    {
        Toggle(Grid.BreatheOn);
        handler.UpdateDotSize();
    }

    public void SetPreset(Grid param)
    {
        Toggle toggle = gameObject.GetComponent<Toggle>();

        if (settings.valuesBool.TryGetValue(param, out Values<bool> value))
        {
            bool state = value.Value;
            toggle.isOn = state;

            foreach (GameObject gameObject in toggleList)
            {
                Slider slider = gameObject.GetComponent<Slider>();
                TMP_InputField inputField = gameObject.GetComponent<TMP_InputField>();

                if (slider != null)
                {
                    slider.interactable = state;
                }
                else if (inputField != null)
                {
                    inputField.interactable = state;
                }
            }
        }
    }
}
