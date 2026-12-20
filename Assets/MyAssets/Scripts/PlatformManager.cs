using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    private List<Item> items = new List<Item>(7);
    private List<Item> tempItems;
    public List<Transform> platformPoints;
    private bool itemAdded;
    private bool isAnyDestroyed;
    public GameManager gameManager;
    public GameObject blockMouseInput;
    public Color platformChangeColor;

    public void AddItem(Item _item)
    {
        StartCoroutine(AddItemCoroutine(_item));
    }

    IEnumerator AddItemCoroutine(Item _item)
    {
        if (items.Count > 1)
        {
            for (int i = 0; i < items.Count - 1; i++)
            {
                if (items[i].id == _item.id)
                {
                    if (items[i + 1].id == _item.id)
                    {
                        int count = items.Count;

                        for (int j = i + 2; j < count; j++)
                        {
                            tempItems.Add(items[j]);
                        }

                        for (int j = i + 2; j < count; j++)
                        {
                            items.Remove(items[i + 2]);
                        }

                        for (int k = 0; k < tempItems.Count; k++)
                        {
                            tempItems[k].MoveToTarget(k + 3);
                        }

                        items.Add(_item);
                        _item.MoveToTarget(i + 2);
                        itemAdded = true;

                        foreach (Item item in tempItems)
                        {
                            items.Add(item);
                        }

                        if (itemAdded)
                        {
                            itemAdded = false;
                            break;
                        }
                    }
                }
            }
        }

        // Reset TempItemsList
        tempItems = new List<Item>();

        if (!items.Contains(_item))
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].id == _item.id)
                {
                    int count = items.Count;

                    for (int j = i + 1; j < count; j++)
                    {
                        tempItems.Add(items[j]);
                    }

                    for (int j = i + 1; j < count; j++)
                    {
                        items.Remove(items[i + 1]);
                    }

                    for (int k = 0; k < tempItems.Count; k++)
                    {
                        tempItems[k].MoveToTarget(k + items.Count + 1);
                    }
                }
            }
        }

        if (!items.Contains(_item))
        {
            _item.MoveToTarget(items.Count);
            //yield return new WaitForSeconds(1f);

            items.Add(_item);
        }

        foreach (Item tempItem in tempItems)
        {
            items.Add(tempItem);
        }

        // Reset TempItemsList
        tempItems = new List<Item>();

        if (items.Count > 2)
        {
            for (int i = 0; i < items.Count - 2; i++)
            {
                if (items[i].id == items[i + 1].id)
                {
                    if (items[i + 1].id == items[i + 2].id)
                    {
                        items[i].JumpAndMoveRight();
                        items[i + 1].Jump();
                        items[i + 2].JumpAndMoveLeft();

                        items.Remove(items[i]);
                        items.Remove(items[i]);
                        items.Remove(items[i]);

                        isAnyDestroyed = true;
                        break;
                    }
                }
            }
        }

        MovePlatformItems();

        CheckPlatformFilled();

        CheckItemAvailable();

        yield return null;
    }

    private void MovePlatformItems()
    {
        if (isAnyDestroyed)
        {
            isAnyDestroyed = false;

            for (int i = 0; i < items.Count; i++)
            {
                items[i].MoveToTarget(i);
            }
        }
    }

    private void CheckPlatformFilled()
    {
        if (items.Count == 7)
        {
            CheckItemAvailable();

            blockMouseInput.SetActive(true);
            gameManager.Retry();
        }
    }

    private void CheckItemAvailable()
    {
        if(FindObjectOfType<ItemsSpawner>().matchedItemsCount == 0)
            gameManager.Win();
    }

    public void PlayWobbleAnimation(int index)
    {
        Material platformMat = platformPoints[index].parent.GetComponent<MeshRenderer>().material;
        Color defaultColor = platformMat.color;

        platformMat.DOColor(platformChangeColor, .3f);

        platformPoints[index].parent.DOMoveZ(-1.74f, .1f)
       .OnComplete(() =>
       {
           platformPoints[index].parent.DOMoveZ(-1.601f, .1f);
           platformMat.DOColor(defaultColor, .3f);
       });
    }
}