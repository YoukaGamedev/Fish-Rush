using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishObject : MonoSingleton<FinishObject>
{
    public List<Transform> finishPoints;
    public List<float> finishPointsTime;
}
