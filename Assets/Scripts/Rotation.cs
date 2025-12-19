using UnityEngine;
using DG.Tweening;

public class Rotation : MonoBehaviour
{
    [SerializeField] private Vector3 _rotation;
    [SerializeField] private float _duration;

    private void Start()
    {
        transform.DORotate(_rotation, _duration, RotateMode.FastBeyond360).
            SetEase(Ease.Linear).
            SetLoops(-1, LoopType.Yoyo);
    }
}
