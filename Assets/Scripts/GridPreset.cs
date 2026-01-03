using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridPreset
{
    public Dictionary<Grid, Values<float>> valuesFloat = new();
    public Dictionary<Grid, Values<int>> valuesInt = new();
    public Dictionary<Grid, Values<bool>> valuesBool = new();
}
