using UnityEngine;

/// <summary>
/// Controls the speed of the games
/// </summary>
public class DifficultyManager : MonoBehaviour
{
    /// <summary>
    /// Singleton instance of Difficulty Manager
    /// </summary>
    public static DifficultyManager i;

    /// <summary>
    /// Speed multiplier to be used in minigames
    /// </summary>
    public float gameSpeed;


    private void Awake()
    {
        if(i == null)
        {
            i = this;
        }
        else
        {
            Destroy(this);
        }
    }
}
