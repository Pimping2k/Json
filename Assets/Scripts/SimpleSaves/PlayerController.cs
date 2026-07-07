using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SimpleSaves
{
    public class PlayerController : MonoBehaviour, ISavable<SimpleSaveData>
    {
        [SerializeField] private string _playerName;
        [SerializeField] private int _playerLevel;

        private Dictionary<string, (bool, int)> _quests = new()
        {
            {"Quest Name of Andrey", new (true,1) },
            {"Quest Level", new (false,123213) },
            {"Quest Position", new (true,123213) },
            {"Quest Rotation", new (false,123213) },
        };

        private string _pool = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        
        [ContextMenu("Add Random Dictionary item")]
        public void AddRandomItem()
        {
            var randomLength = Random.Range(0, _pool.Length);
            var randomNumber = Random.Range(0, 848848);
            var randomName = "";
            var isTrue = Random.Range(0, 2) == 0;
            
            for (var i = 0; i < randomLength; i++)
            {
                randomName += _pool[Random.Range(0, _pool.Length)];
            }
            
            _quests.Add(randomName, (isTrue, randomNumber));
        }
        
        public SimpleSaveData GetSaveData()
        {
            return new SimpleSaveData()
            {
                PlayerName = _playerName,
                PlayerLevel = _playerLevel,
                PlayerPosition = transform.position,
                PlayerRotation = transform.rotation,
                Quests = _quests,
            };
        }

        public void LoadSaveData(SimpleSaveData data)
        {
            if(data == null)
            {
                Debug.Log($"Save data is null");
                return;
            }
            
            _playerName = data.PlayerName;
            _playerLevel = data.PlayerLevel;
            transform.position = data.PlayerPosition;
            transform.rotation = data.PlayerRotation;
            _quests = data.Quests;
        }
    }
}