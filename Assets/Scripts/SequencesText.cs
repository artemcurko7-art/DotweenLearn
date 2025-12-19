using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SequencesText : MonoBehaviour
{
    [SerializeField] private Text _replacementText;
    [SerializeField] private Text _addText;
    [SerializeField] private Text _bruteForceReplacementText;
    [SerializeField] private string _replacement;
    [SerializeField] private string _add;
    [SerializeField] private string _bruteForceReplacement;
    [SerializeField] private float _duration;

    private void Start()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_replacementText.DOText(_replacement, _duration));
        sequence.Append(_addText.DOText(_add, _duration).SetRelative());
        sequence.Append(_bruteForceReplacementText.DOText(_bruteForceReplacement, _duration, true, ScrambleMode.All));
    }
}
