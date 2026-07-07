using UnityEngine;

namespace SimpleSaves
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        
        private readonly SaveSystem _saveService = new(); 

        [ContextMenu("Save")]
        public void SaveGame()
        {
            var data = player.GetSaveData();
            _saveService.Save(data, "player_save.json");
        }

        [ContextMenu("Load")]
        public void LoadGame()
        {
            var data = _saveService.Load<SimpleSaveData>("player_save.json");
            player.LoadSaveData(data);
        }

        [ContextMenu("Save Newton")]
        public void NewtonSaves()
        {
            var data = player.GetSaveData();
            _saveService.SaveNewton(data, "player_save_newton.json");
        }

        [ContextMenu("Load Newton")]
        public void NewtonLoad()
        {
            var data = _saveService.LoadNewton<SimpleSaveData>("player_save_newton.json");
            player.LoadSaveData(data);
        }
    }
}