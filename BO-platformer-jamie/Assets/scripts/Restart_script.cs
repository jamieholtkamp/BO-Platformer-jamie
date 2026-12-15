using UnityEngine;

public class Restart_script : MonoBehaviour
{
   public void Loadcurrentscene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        Time.timeScale = 1;
    }
}
