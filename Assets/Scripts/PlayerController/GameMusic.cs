using UnityEngine;

public class GameMusic : MonoBehaviour
{
      
    public bool beingPlayed = false; 

    void Start()
    {
        InvokeRepeating("PlayMusic", 1f, 18f); //hard coded
    } 
    private void PlayMusic()
    {
        SoundManager.PlaySound(SoundType.Music, 0.2f, 0);
    }
}
