using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class GridSettings : MonoBehaviour
{
    public Dictionary<Grid, Values<float>> valuesFloat = new();
    public Dictionary<Grid, Values<int>> valuesInt = new();
    public Dictionary<Grid, Values<bool>> valuesBool = new();

    // LAYOUT
    public int Rows => valuesInt[Grid.Rows].Value;
    public float ShiftY => valuesFloat[Grid.ShiftY].Value;
    public float Cutoff => valuesFloat[Grid.Cutoff].Value;


    // DOT SIZE
    public float SizeStart => valuesFloat[Grid.SizeStart].Value;
    public float SizeEnd => valuesFloat[Grid.SizeEnd].Value;
    public float ScalingStart => valuesFloat[Grid.ScalingStart].Value;
    public float ScalingEnd => valuesFloat[Grid.ScalingEnd].Value;

    // ALPHA
    public float AlphaStart => valuesFloat[Grid.AlphaStart].Value;
    public float AlphaEnd => valuesFloat[Grid.AlphaEnd].Value;
    public bool AlphaOn => valuesBool[Grid.AlphaOn].Value;

    // TRANSITION
    public float TransitionTime => valuesFloat[Grid.TransitionTime].Value;
    public float DotTransitionTime => valuesFloat[Grid.DotTransitionTime].Value;
    public int AnimationAngle => valuesInt[Grid.AnimationAngle].Value;

    // BREATHING
    public float BreathingAmplitude => valuesFloat[Grid.BreathingAmplitude].Value;
    public float BreathingSpeed => valuesFloat[Grid.BreathingSpeed].Value;
    public int WaveLength => valuesInt[Grid.WaveLength].Value;
    public bool BreatheOn => valuesBool[Grid.BreatheOn].Value;

    [HideInInspector] public bool Transition = false;
    [HideInInspector] public int CurrentPreset = 1;


    private void Awake()
    {
        // layout settings
        valuesInt.Add(Grid.Rows, new Values<int>(3, 40, 5));
        valuesFloat.Add(Grid.ShiftY, new Values<float>(0f, 1.00f, 0.5f));
        valuesFloat.Add(Grid.Cutoff, new Values<float>(0f, 1.00f, 0f));

        // dot size settings
        valuesFloat.Add(Grid.SizeStart, new Values<float>(0f, 5.00f, 0f));
        valuesFloat.Add(Grid.SizeEnd, new Values<float>(0f, 5.00f, 1f));
        valuesFloat.Add(Grid.ScalingStart, new Values<float>(0f, 1.00f, 0f));
        valuesFloat.Add(Grid.ScalingEnd, new Values<float>(0f, 1.00f, 1f));

        // alpha settings
        valuesFloat.Add(Grid.AlphaStart, new Values<float>(0f, 1.00f, 0f));
        valuesFloat.Add(Grid.AlphaEnd, new Values<float>(0f, 1.00f, 1f));
        valuesBool.Add(Grid.AlphaOn, new Values<bool>(true, true, true));

        // transition settings
        valuesFloat.Add(Grid.TransitionTime, new Values<float>(0.1f, 10.00f, 1f));
        valuesFloat.Add(Grid.DotTransitionTime, new Values<float>(0.1f, 10.00f, 1f));
        valuesInt.Add(Grid.AnimationAngle, new Values<int>(0, 90, 45));

        // breathing settings
        valuesFloat.Add(Grid.BreathingAmplitude, new Values<float>(0.1f, 5.00f, 1.5f));
        valuesFloat.Add(Grid.BreathingSpeed, new Values<float>(0.1f, 10.00f, 1));
        valuesInt.Add(Grid.WaveLength, new Values<int>(10, 400, 100));
        valuesBool.Add(Grid.BreatheOn, new Values<bool>(false, false, false));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Transition = true;
        }
    }
}
