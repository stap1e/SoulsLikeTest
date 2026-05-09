namespace SoulsLike
{
    public interface IPersistentWorldObject
    {
        string CapturePersistentState();
        void RestorePersistentState(string stateJson);
    }
}
