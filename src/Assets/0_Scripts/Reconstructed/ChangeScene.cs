// Stand-in written from how the rest of the project uses this class: the original was never committed.
// If you find the original (check Assets/OtherAssets on the computer where the game was made), delete this
// folder and use it instead.
using UnityEngine;
using UnityEngine.SceneManagement;

// Used by the main menu button
public class ChangeScene : MonoBehaviour
{
    public void SwitchScene()
    {
        SceneManager.LoadScene("House");
    }
}
