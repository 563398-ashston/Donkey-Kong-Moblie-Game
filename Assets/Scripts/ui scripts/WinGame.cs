using UnityEngine;
using UnityEngine.EventSystems;

public class WinGame : MonoBehaviour
{
    [SerializeField] private GameObject gameWinCanvasGo;
    [SerializeField] private GameObject gameWinFirst;

    private void Start()
    {
        gameWinCanvasGo.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player hit win collider");
            gameWinCanvasGo.SetActive(true);

            Time.timeScale = 0f;

            EventSystem.current.SetSelectedGameObject(gameWinFirst);
        }
    }
}
