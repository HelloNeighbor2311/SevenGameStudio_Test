using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class GatedLookProvider : MonoBehaviour, AxisState.IInputAxisProvider
{
    public float GetAxisValue(int axis)
    {
        if(!PlayerInputReader.Instance.LookHold) return 0f;
        Vector2 look = PlayerInputReader.Instance.Look;
        switch (axis)
        {
            case 0: return look.x;
            case 1: return look.y;
            default: return 0f;
        }
    }
}
