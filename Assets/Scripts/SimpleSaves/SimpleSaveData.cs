using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimpleSaves
{
    [Serializable]
    public class SimpleSaveData
    {
        public string PlayerName;
        public int PlayerLevel;
        public Vector3 PlayerPosition;
        public Quaternion PlayerRotation;

        public Dictionary<string, (bool, int)> Quests;
    }
}