using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [Header("ManagerSettings")]
    public UnityEngine.Object whichSceneToContinue = null;
    public void ToNextScene()
    {
        // Load the menu screen scene
        SceneManager.LoadScene(whichSceneToContinue.name);
    }

// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
