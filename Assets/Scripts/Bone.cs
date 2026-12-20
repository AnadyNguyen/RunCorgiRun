using DG.Tweening;
using UnityEngine;

public class bone : TimedObject
{
    public void Start()
    {
        secondsOnScreen = GameParameters.BoneSecondsOnScreen;
        base.Start();

        transform.rotation = Quaternion.Euler(0f, 0f, -GameParameters.BoneWaggleAngle);
        transform.DORotate(new Vector3(0f, 0f, GameParameters.BoneWaggleAngle), 1f / GameParameters.BoneWaggleSpeed)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
