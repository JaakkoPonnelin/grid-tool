using AnotherFileBrowser.Windows;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] private GridSettings settings;
    [SerializeField] private GridHandler handler;
    [SerializeField] private RawImage backgroundImage;
    private string imagePath;
    [Space(5)]
    [SerializeField] private MyButton[] buttons;
    [SerializeField] private ToggleButton toggleAlphaButton;
    [SerializeField] private ToggleButton toggleBreatheButton;

    private void Start()
    {
        foreach (MyButton button in buttons)
        {
            String name = button.gameObject.name;
            Grid param = (Grid)Enum.Parse(typeof(Grid), name);

            if (settings.valuesFloat.TryGetValue(param, out Values<float> valuesFloat))
            {
                float min = valuesFloat.Min;
                float max = valuesFloat.Max;
                float startValue = valuesFloat.Value;
                InitializeButton(button, param, min, max, startValue, false);

            } else if (settings.valuesInt.TryGetValue(param, out Values<int> valuesInt))
            {
                int min = valuesInt.Min;
                int max = valuesInt.Max;
                int startValue = valuesInt.Value;
                InitializeButton(button, param, min, max, startValue, true);
            }
        }

        LoadPreset(1);
    }

    private void InitializeButton(MyButton button, Grid param, float min, float max, float startValue, bool isInteger)
    {
        Action<float> action = null;

        switch (param)
        {
            case Grid.Rows:
                action = (value) => handler.UpdateDotCount();
                break;
            case Grid.ShiftY:
                action = (value) => handler.UpdateGrid();
                break;
            case Grid.Cutoff:
                action = (value) => handler.UpdateDotSize();
                break;
            case Grid.SizeStart:
                action = (value) => handler.UpdateDotSize();
                break;
            case Grid.SizeEnd:
                action = (value) => handler.UpdateDotSize();
                break;
            case Grid.ScalingStart:
                action = (value) => handler.UpdateDotSize();
                break;
            case Grid.ScalingEnd:
                action = (value) => handler.UpdateDotSize();
                break;
            case Grid.AlphaStart:
                action = (value) => handler.UpdateDotAlpha();
                break;
            case Grid.AlphaEnd:
                action = (value) => handler.UpdateDotAlpha();
                break;
            case Grid.TransitionTime: break;
            case Grid.DotTransitionTime: break;
            case Grid.AnimationAngle: break;
            case Grid.BreathingAmplitude: break;
            case Grid.BreathingSpeed: break;
            case Grid.WaveLength: break;
        }

        button.Initialize(param, min, max, startValue, isInteger, action);
    }

    public void SavePreset()
    {
        foreach (var entry in settings.valuesInt)
        {
            string key = entry.Key.ToString() + settings.CurrentPreset;
            int value = entry.Value.Value;
            PlayerPrefs.SetInt(key.ToString(), value);
        }

        foreach (var entry in settings.valuesFloat)
        {
            string key = entry.Key.ToString() + settings.CurrentPreset;
            float value = entry.Value.Value;
            PlayerPrefs.SetFloat(key, value);
        }

        foreach (var entry in settings.valuesBool)
        {
            string key = entry.Key.ToString() + settings.CurrentPreset;
            int value = entry.Value.Value ? 1 : 0;
            PlayerPrefs.SetInt(key, value);
        }

        PlayerPrefs.SetString($"BG{settings.CurrentPreset}", imagePath);
    }

    public void LoadPreset(int num)
    {
        settings.CurrentPreset = num;

        // change title
        GameObject presetNum = GameObject.Find("PresetNum");
        TextMeshProUGUI presetText = presetNum.GetComponent<TextMeshProUGUI>();
        presetText.text = "PRESET " + num;

        // load playerprefs
        foreach (var entry in settings.valuesInt)
        {
            string key = entry.Key.ToString() + settings.CurrentPreset;
            entry.Value.Value = PlayerPrefs.GetInt(key, entry.Value.Value);
        }

        foreach (var entry in settings.valuesFloat)
        {
            string key = entry.Key.ToString() + settings.CurrentPreset;
            entry.Value.Value = PlayerPrefs.GetFloat(key, entry.Value.Value);
        }

        foreach (var entry in settings.valuesBool)
        {
            string key = entry.Key.ToString() + settings.CurrentPreset;
            entry.Value.Value = PlayerPrefs.GetInt(key, entry.Value.Value ? 1 : 0) == 1;
        }

        // update buttons settings
        foreach (MyButton button in buttons)
        {
            button.SetPreset();
        }

        // got a little lazy implementing these so just hardcoding these two
        toggleAlphaButton.SetPreset(Grid.AlphaOn);
        toggleBreatheButton.SetPreset(Grid.BreatheOn);

        // update grid and background image
        handler.UpdateGrid();

        imagePath = PlayerPrefs.GetString($"BG{settings.CurrentPreset}");
        StartCoroutine(LoadImage(imagePath));
    }

    public void ImportImage()
    {
        var bp = new BrowserProperties
        {
            filter = "PNG (*.png) | *.png",
            filterIndex = 0
        };

        new FileBrowser().OpenFileBrowser(bp, path =>
        {
            imagePath = path;
            StartCoroutine(LoadImage(path));
        });
    }

    private IEnumerator LoadImage(string path)
    {
        using (UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(path))
        {
            yield return uwr.SendWebRequest();

            if (uwr.result == UnityWebRequest.Result.ConnectionError || uwr.result == UnityWebRequest.Result.ProtocolError)
            {
                backgroundImage.texture = null;
            }
            else
            {
                var uwrTexture = DownloadHandlerTexture.GetContent(uwr);
                backgroundImage.texture = uwrTexture;
            }
        }
    }
}