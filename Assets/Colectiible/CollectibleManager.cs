using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollectibleManager : MonoBehaviour
{
    [SerializeField]
    private Player _player;
    [SerializeField]
    private ScoreManager _scoreManager;

    private List<Collectible> _collectibleList = new List<Collectible>();


    void Start()
    {
        InitCollectibleList();
    }

    private void InitCollectibleList()
    {
        Collectible[] collectibleObjects = FindObjectsByType<Collectible>(FindObjectsSortMode.None);
        for (int i = 0; i < collectibleObjects.Length; i++)
        {
            _collectibleList.Add(collectibleObjects[i]);
            collectibleObjects[i].OnGet += OnCollectibleGet;
        }
        _scoreManager.SetMaxScore(_collectibleList.Count);
        Debug.Log("Collectible List: " + _collectibleList.Count);
    }

    private void OnCollectibleGet(Collectible collectible)
    {
        if (_scoreManager != null)
        {
            _scoreManager.AddScore(1);
        }
        if (collectible.CollectibleType == CollectibleType.PowerUp)
        {
            _player?.GetPowerUp();
        }

        _collectibleList.Remove(collectible);
        Destroy(collectible.gameObject);
        Debug.Log("Collectible List: " + _collectibleList.Count);
        if (_collectibleList.Count == 0)
        {
            SceneManager.LoadScene("WinScreen");
            Debug.Log("Win");
        }
    }
}
