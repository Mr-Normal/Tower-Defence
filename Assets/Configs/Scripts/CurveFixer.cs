using UnityEngine;

public class CurveFixer
{

    public void FixedCurve(AnimationCurve curve, float start, float end)
    {
        if(curve == null)
        {
            return;
        }
        int time = 0;
        while (curve.length < 2)
        {
            curve.AddKey(new Keyframe(time++, 1));
        }
        end = Mathf.Max(start, end);
        Keyframe[] keys = curve.keys;
        keys[0].time = start;
        keys[curve.keys.Length - 1].time = end;
        curve.keys = keys;
    }
}
