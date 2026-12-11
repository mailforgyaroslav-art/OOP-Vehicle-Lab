
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Метод запускает игровую сцену.
    public void StartGame()
    {
        SceneManager.LoadScene("VehicleLab");
    }
}

