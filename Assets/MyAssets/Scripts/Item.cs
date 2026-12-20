using DG.Tweening;
using RDG;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    private PlatformManager platformManager;
    private bool isMouseDown, isFirstMove = true;
    [HideInInspector] public bool isUsed;
    public int id;

    private float jumpHeight = -1;
    private float jumpDuration = .1f;
    private float destroyTime = .4f;
    private float moveDuration = .2f;

    private int previousIndex = -1;
    private float invokeTime = .3f;
    public Ease ease;
    private AudioSource click;

    private void Start()
    {
        platformManager = FindObjectOfType<PlatformManager>();
        click = GetComponent<AudioSource>();
    }

    void OnMouseDown()
    {
        isMouseDown = true;
    }

    private void OnMouseUp()
    {
        if(isMouseDown)
        {
            Vibration.Vibrate(30);
            click.Play();

            isMouseDown = false;
            isUsed = true;
            platformManager.AddItem(this);
            GetComponent<Outline>().enabled = true;
            Destroy(GetComponent<Outline>(), .1f);
        }
    }

    public void MoveToTarget(int platformIndex)
    {
        if (previousIndex != platformIndex)
        {
            previousIndex = platformIndex;
            Move();
        }
    }

    private void Move()
    {
        transform.parent = null;

        float moveToTargetDuration = 7;

        if (isFirstMove)
        {
            isFirstMove = false;
            Destroy(GetComponent<Rigidbody>());
            Destroy(GetComponent<MeshCollider>());
            Invoke(nameof(InvokePlatformJumpAnim), .1f);
        }
        else
        {
            moveToTargetDuration = 3;
        }

        transform.DOLocalRotate(new Vector3(-90, 90, 90), .3f);

        if (platformManager.platformPoints[previousIndex])
            StartCoroutine(Jump(transform.position, platformManager.platformPoints[previousIndex].position, moveToTargetDuration, .5f));

        transform.DOScale(.6f, .3f);
    }

    IEnumerator Jump(Vector3 initialPosition, Vector3 target , float movementSpeed, float _jumpHeight)
    {
        float elapsedTime = 0f;

        while (elapsedTime < 1f)
        {
            float yOffset = Mathf.Sin(Mathf.PI * elapsedTime) * _jumpHeight;
            Vector3 newPosition = Vector3.Lerp(initialPosition, target, elapsedTime) + Vector3.up * yOffset;
            transform.position = newPosition;
            elapsedTime += Time.deltaTime * movementSpeed;
            yield return null;
        }

        transform.position = target;
    }

    private void InvokePlatformJumpAnim()
    {
        transform.DOMoveZ(-1.64f, .1f)
        .OnComplete(() =>
        {
            transform.DOMoveZ(-1.408f, .1f);
            transform.position = platformManager.platformPoints[previousIndex].position;
        });

        if (platformManager.platformPoints[previousIndex])
            FindObjectOfType<PlatformManager>().PlayWobbleAnimation(previousIndex);
    }

    public void JumpAndMoveRight()
    {
        Invoke(nameof(JumpAndMoveRightInvoke), invokeTime);       
    }

    void JumpAndMoveRightInvoke()
    {
        transform.DOMoveZ(jumpHeight, jumpDuration).SetEase(ease)
          .OnComplete(() => {
              transform.DOMoveX(transform.position.x + .38f, moveDuration).SetEase(ease);
              Destroy(gameObject, destroyTime);
          });
    }

    public void Jump()
    {
        FindObjectOfType<ItemsSpawner>().matchedItemsCount--;
        Invoke(nameof(JumpInvoke), invokeTime);       
    }

    void JumpInvoke()
    {
        transform.DOMoveZ(jumpHeight, jumpDuration).SetEase(ease)
                    .OnComplete(() =>
                    {
                        AudioManager.Instance.Play("Merge");

                        GameObject mergeParticle = Resources.Load<GameObject>("MergeParticle");
                        Instantiate(mergeParticle, transform.position, Quaternion.identity);
                        Vibration.Vibrate(60);

                        Destroy(gameObject, destroyTime);
                    });
    }

    public void JumpAndMoveLeft()
    {
        Invoke(nameof(JumpAndMoveLeftInvoke), invokeTime-.05f);     
    }

    void JumpAndMoveLeftInvoke()
    {
        transform.DOMoveZ(jumpHeight, jumpDuration).SetEase(ease)
            .OnComplete(() => {
                transform.DOMoveX(transform.position.x - .38f, moveDuration).SetEase(ease);
                Destroy(gameObject, destroyTime);
            });
    }
}
