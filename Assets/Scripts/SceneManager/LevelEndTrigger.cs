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

        Debug.Log("currentSceneNum: " + currentSceneNum);
        Debug.Log("nextSceneNum: " + nextSceneNum);
        Debug.Log("sceneLimit: " + sceneLimit);

        if (nextSceneName != null && nextSceneName != "")
        {
            //loads the next scene by name
            SceneManager.LoadScene(nextSceneName);
            Debug.Log("nextSceneName was trynna load");
        }
        else if (nextSceneNum > 0 && nextSceneNum < sceneLimit)
        {
            //loads the next scene by its number in Build Settings 
            SceneManager.LoadScene(nextSceneNum);
            Debug.Log("nextSceneNum was trynna load");
        }
        else
        {
            //To prevent crashes, reloads the same scene
            SceneManager.LoadScene(currentSceneNum);
            Debug.Log("currentSceneNum was trynna load");
        }
    }
}
