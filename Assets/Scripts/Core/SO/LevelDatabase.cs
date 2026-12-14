using UnityEngine;

[CreateAssetMenu(fileName = "LevelDatabase", menuName = "Scriptable Objects/LevelDatabase")]
public class LevelDatabase : ScriptableObject
{
    [System.Serializable]
    public struct Level
    {
        public int id;
        public string levelName;
    }

    public Level[] allLevels;

    public string GetLevelById(int id)
    {
        foreach (var level in allLevels)
        {
            if (level.id == id)
            {
                return level.levelName;
            }
        }

        return allLevels[0].levelName;
    }
}
