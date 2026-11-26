using System;
using DG.Tweening;
using UnityEngine;

public class FlyingEnemy : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float loseRange = 7f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float floatingHeight = 1f;
    [SerializeField] private float floatingDuration = 1f;

    private Transform playerTransform;
    private Vector3 startPosition;
    private Tween floatingTween;
    
    private enum EnemyState
    {
        Idle,
        Chasing,
        Attacking
    }
    private EnemyState currentState = EnemyState.Idle;

    private float distanceToPlayer;

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        startPosition = transform.position;

        StartFloating();
    }

    void Update()
    {
        if(playerTransform == null) return;
        distanceToPlayer = Vector3.Distance(transform.position,playerTransform.position);
        if(distanceToPlayer <= detectionRange)
        {
            StartChasing();
        }
        else if(currentState == EnemyState.Chasing && distanceToPlayer>loseRange)
        {
            ReturnToStartPosition();
        }
    }

    private void ReturnToStartPosition()
    {
        currentState = EnemyState.Idle;
        floatingTween.Kill();
        floatingTween = transform
        .DOMove(startPosition,Mathf.Max(0.1f,(Vector3.Distance(transform.position,startPosition)) / moveSpeed))
        .SetLink(gameObject)
        .SetEase(Ease.Linear)
        .OnComplete(()=>StartFloating());
    }

    private void StartChasing()
    {
        currentState = EnemyState.Chasing;
        floatingTween.Kill();
        floatingTween = transform.DOMove(playerTransform.position,Mathf.Max(0.1f,distanceToPlayer / moveSpeed))
        .SetLink(gameObject)
        .SetEase(Ease.Linear);
    }

    private void StartFloating()
    {
        floatingTween = transform.DOMoveY(startPosition.y+
        floatingHeight,floatingDuration)
        .SetLink(gameObject)
        .SetLoops(-1, LoopType.Yoyo)
        .SetEase(Ease.InOutSine);
    }
}
