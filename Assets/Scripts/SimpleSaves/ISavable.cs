namespace SimpleSaves
{
    public interface ISavable<T> where T : class
    {
        public T GetSaveData();
        public void LoadSaveData(T data);
    }
}