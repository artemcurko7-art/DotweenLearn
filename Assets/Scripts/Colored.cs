using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(MeshRenderer))]
public class Colored : MonoBehaviour
{
    [SerializeField] private Color _color;
    [SerializeField] private float _duration;

    private MeshRenderer _meshRenderer;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        _meshRenderer.material.DOColor(_color, _duration).
            SetEase(Ease.Linear).
            SetLoops(-1, LoopType.Yoyo);
    }
}
