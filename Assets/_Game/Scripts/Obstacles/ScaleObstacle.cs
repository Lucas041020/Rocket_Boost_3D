using UnityEngine;
using DG.Tweening;

public class ScaleObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 scale = new Vector3(0,3f,0);
    [SerializeField] private float duration = 2f;
    [SerializeField] private float delay = 0f;

    void Start()
    {
        transform.DOScale(transform.localScale + scale, duration)
            .SetLink(gameObject)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1,LoopType.Yoyo)
            .SetDelay(delay);
    }

}
