using DG.Tweening;
using UnityEngine;

public class Scalling : MonoBehaviour
{
    [SerializeField] private float _scale;
    [SerializeField] private float _duration;

    private void Start()
    {
        transform.DOScale(_scale, _duration).
            SetEase(Ease.Linear).
            SetLoops(-1, LoopType.Yoyo);
    }
}
