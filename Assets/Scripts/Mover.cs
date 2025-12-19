using UnityEngine;
using DG.Tweening;

public class Mover : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _duration;

    private void Start()
    {
        transform.DOMove(_target.position, _duration).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
    }
}
