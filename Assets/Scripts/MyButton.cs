using System;
using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using AnotherFileBrowser.Windows;
using static UnityEngine.Rendering.DebugUI;

public class MyButton : MonoBehaviour
{
    private Grid param;
    private float min;
    private float max;
    private float currentValue;
    private bool isInteger;
    public Action<float> OnValueChanged;

    private Slider slider;
    private TMP_InputField inputField;

    private GridSettings settings;

    private void Awake()
    {
        slider = GetComponentInChildren<Slider>();
        inputField = GetComponentInChildren<TMP_InputField>();
        settings = GameObject.Find("Main Camera").gameObject.GetComponent<GridSettings>();
    }

    public void Initialize(Grid param, float min, float max, float startValue, bool isInteger, Action<float> valueChangedCallBack = null)
    {
        // init variables
        this.param = param;
        this.min = min;
        this.max = max;
        this.isInteger = isInteger;
        OnValueChanged = valueChangedCallBack;

        // init gameobjects
        slider.wholeNumbers = isInteger;
        inputField.contentType = isInteger ? TMP_InputField.ContentType.IntegerNumber : TMP_InputField.ContentType.DecimalNumber;
        slider.minValue = min;
        slider.maxValue = max;

        slider.onValueChanged.AddListener(OnSliderValueChanged);
        inputField.onEndEdit.AddListener(OnInputFieldChanged);

        SetValue(startValue);
    }

    private void SetValue(float value)
    {
        currentValue = Mathf.Clamp(value, min, max);
        slider.value = currentValue;
        inputField.text = isInteger ? currentValue.ToString("0") : currentValue.ToString("0.00");

        if (settings.valuesFloat.TryGetValue(param, out Values<float> valuesFloat))
        {
            valuesFloat.Value = currentValue;

        }
        else if (settings.valuesInt.TryGetValue(param, out Values<int> valuesInt))
        {
            valuesInt.Value = (int)currentValue;
        }

        OnValueChanged?.Invoke(currentValue);
    }

    public void SetPreset()
    {
        float newValue;

        if (isInteger)
        {
            settings.valuesInt.TryGetValue(param, out var valI);
                newValue = valI.Value;
        } else
        {
            settings.valuesFloat.TryGetValue(param, out var valF);
            newValue = valF.Value;
        }

        SetValue(newValue);
    }

    private void OnSliderValueChanged(float value)
    {
        SetValue(value);
    }

    private void OnInputFieldChanged(string input)
    {
        if (float.TryParse(input, out float newValue))
        {
            SetValue(newValue);
        }
        else
        {
            inputField.text = currentValue.ToString();
        }
    }

    public void ExitApplication()
    {
        Application.Quit();
    }
}