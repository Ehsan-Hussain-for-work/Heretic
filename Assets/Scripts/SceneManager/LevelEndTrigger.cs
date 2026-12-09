using UnityEngine;
using UnityEngine.SceneManagement;

// Put on a trigger at the end of the level.
// When the player enters it, save the score and load the End scene.
public class LevelEndTrigger : MonoBehaviour
{
    [SerializeField] private string nextSceneName;

    private void OnTriggerEnter(Collider other)
    {
        // Only the player can finish the level
        if (!other.CompareTag("Player")) return;

        // Save the score BEFORE loading: the ScoreManager is about
        // to be destroyed together with the rest of SampleScene
        ScoreManager.Instance.SaveFinalScore();

        LoadNextScene();

    }

    private void LoadNextScene()
    {
        int currentSceneNum = SceneManager.GetActiveScene().buildIndex;
        int nextSceneNum = currentSceneNum + 1;
        int sceneLimit = SceneManager.sceneCountInBuildSettings;

        if (nextSceneName != null)
        {
            //loads the next scene by name
            SceneManager.LoadScene(nextSceneName);
        }
        else if (nextSceneNum < sceneLimit)
        {
            //loads the next scene by its number in Build Settings 
            SceneManager.LoadScene(nextSceneNum);
        }
        else
        {
            //To prevent crashes, reloads the same scene
            SceneManager.LoadScene(currentSceneNum);
        }
    }
}
