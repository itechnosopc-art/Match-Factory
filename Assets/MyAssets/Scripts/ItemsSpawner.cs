using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ItemsSpawner : MonoBehaviour
{
    public List<GameObject> itemPrefabs;
    public List<Transform> itemSpawnPoints;
    private bool canIncrListIndex;
    List<int> dividedPartsNoList;
    int dividedPartsNoIndex = 0;
    private int itemsListIndex = -4;
    private bool runRandom;
    private bool canShuffle;
    [HideInInspector] public int matchedItemsCount;

    private void Start()
    {
        itemsListIndex = PlayerPrefs.GetInt("itemsListIndex", -4);

        dividedPartsNoList = DivideNumber(80, 4, 15);

        foreach (int dividedPart in dividedPartsNoList)
        {
            matchedItemsCount += (int)dividedPart / 3;
        }

        if ("True" == PlayerPrefs.GetString("CanIncrListIndex", "True"))
            canIncrListIndex = true;
        else
            canIncrListIndex = false;

        if (canIncrListIndex)
        {
            if (itemsListIndex == 196)
                runRandom = true;
            else
            {
                itemsListIndex += 4;
                PlayerPrefs.SetInt("itemsListIndex", itemsListIndex);
                PlayerPrefs.SetString("CanIncrListIndex", "False");
            }
        }

        if (runRandom)
        {
            if ("False" == PlayerPrefs.GetString("CanShuffle", "False"))
                canShuffle = false;
            else
                canShuffle = true;

            if (canShuffle)
            {
                PlayerPrefs.SetString("CanShuffle", "False");
                ShuffleList(itemPrefabs);
                SaveGame();
            }
            else
                LoadGame();

            for (int i = 0; i < 4; i++)
            {
                SpawnItem(i);
            }
        }
        else
        {
            for (int i = itemsListIndex; i < itemsListIndex+4; i++)
            {
                SpawnItem(i);
            }
        }
    }

    private void SpawnItem(int index)
    {    
        GameObject itemToSpawn = itemPrefabs[index];

        for (int i = 0; i < dividedPartsNoList[dividedPartsNoIndex]; i++)
        {
            Transform spawnPoint = itemSpawnPoints[i];
            Instantiate(itemToSpawn, spawnPoint.position, Quaternion.identity);
        }

        dividedPartsNoIndex++;
    }

    public List<int> DivideNumber(int number, int parts, int minPartValue)
    {
        List<int> dividedNumbers = new List<int>();
        int remaining = number - minPartValue * (parts - 1);
        dividedNumbers.Add(minPartValue);

        for (int i = 0; i < parts - 1; i++)
        {
            int randomNumber = Random.Range(0, remaining + 1);
            dividedNumbers.Add(randomNumber + minPartValue);
            remaining -= randomNumber;
        }

        // Shuffle the list
        for (int i = 0; i < dividedNumbers.Count; i++)
        {
            int temp = dividedNumbers[i];
            int randomIndex = Random.Range(i, dividedNumbers.Count);
            dividedNumbers[i] = dividedNumbers[randomIndex];
            dividedNumbers[randomIndex] = temp;
        }

        return dividedNumbers;
    }

    public static void ShuffleList<T>(List<T> list)
    {
        System.Random rng = new System.Random();

        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    private void SaveGame()
    {
        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            PlayerPrefs.SetString(i.ToString(), itemPrefabs[i].name);
        }
    }

    private void LoadGame()
    {
        for (int i = 0; i < 200; i++)
        {
            string name = PlayerPrefs.GetString(i.ToString(), itemPrefabs[i].name);
            int index = GetIndexByName(name);

            if(index != i)
                Swap(itemPrefabs, index, i);
        }
    }

    // Function to get the index of a GameObject by its name
    public int GetIndexByName(string gameObjectName)
    {
        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            if (itemPrefabs[i].name == gameObjectName)
                return i;
        }

        // If the GameObject with the given name is not found, return -1 or handle accordingly
        return -1;
    }

    // Function to swap two items in a list
    public static void Swap<T>(List<T> list, int index1, int index2)
    {
        // Check if indices are valid
        if (index1 < 0 || index1 >= list.Count || index2 < 0 || index2 >= list.Count)
        {
            Debug.LogError("Invalid indices provided for swapping.");
            return;
        }

        // Swap the items
        T temp = list[index1];
        list[index1] = list[index2];
        list[index2] = temp;
    }
}