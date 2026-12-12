using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum DoorName
    {
        Door1,
        Door2
    }

    public static GameManager Instance;
    public event Action GameFinished;

    [SerializeField] private int requiredDoorCount = 2;
    private readonly HashSet<DoorName> usedDoors = new HashSet<DoorName>();
    private bool hasWon;

    public int doorCount { get; private set; }

    private void Awake()
    {
        Instance = this;
        doorCount = 0;
        hasWon = false;
        usedDoors.Clear();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public bool RegisterDoor(DoorName doorName)
    {
        if (hasWon || !usedDoors.Add(doorName))
            return false;

        doorCount = usedDoors.Count;
        if (doorCount >= requiredDoorCount)
        {
            hasWon = true;
            GameFinished?.Invoke();
        }

        return true;
    }
}
