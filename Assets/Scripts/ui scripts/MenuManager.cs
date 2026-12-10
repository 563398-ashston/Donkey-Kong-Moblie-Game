using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Objects")]
    [SerializeField] private GameObject mainMenuCanvasGO;
    [SerializeField] private GameObject ControlsAndHowToPlayCanvasGO;
    [SerializeField] private GameObject returnToMenuCanvasGo;
    [SerializeField] private GameObject gameOverCanvasGo;
    //[SerializeField] private GameObject gameWinCanvasGo;


    [Header("Player Scripts to Deactivate on Pause")]
    [SerializeField] private PlayerMovement playerMove;

    [Header("first selected options")]
    [SerializeField] private GameObject mainMenuFirst;
    [SerializeField] private GameObject ControlsAndHowToPlayFirst;
    [SerializeField] private GameObject returnToMenuFirst;
    [SerializeField] private GameObject gameOverFirst;
    //[SerializeField] private GameObject gameWinFirst;


    private InputAction MenuClose;

    private bool ispaused;

    private void Start()
    {
        PlayerInput playerInput = playerMove.GetComponent<PlayerInput>();

        MenuClose = playerInput.actions.FindAction("Player/MenuClose");

        MenuClose.Enable();

        mainMenuCanvasGO.SetActive(false);
        ControlsAndHowToPlayCanvasGO.SetActive(false);
        returnToMenuCanvasGo.SetActive(false);
        gameOverCanvasGo.SetActive(false);
        //gameWinCanvasGo.SetActive(false);

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (MenuClose == null)
            return;

        if (MenuClose.WasPressedThisFrame())
        {
            if (!ispaused)
            {
                Pause();
            }
            else
            {
                Unpause();
            }
        }
    }

    public void Pause()
    {
        ispaused = true;
        Time.timeScale = 0f;

        playerMove.enabled = false;

        OpenMainMenu();
    }

    public void Unpause()
    {
        ispaused = false;
        Time.timeScale = 1f;

        playerMove.enabled = true;

        CloseAllMenus();
    }
    
    //open canvas code
    private void OpenMainMenu()
    {
        mainMenuCanvasGO.SetActive(true);
        ControlsAndHowToPlayCanvasGO.SetActive(false);
        returnToMenuCanvasGo.SetActive(false);
        gameOverCanvasGo.SetActive(false);
        //gameWinCanvasGo.SetActive(false);

        EventSystem.current.SetSelectedGameObject(mainMenuFirst);
    }

    private void OpenControlsAndHowToPlayFirstMenu()
    {
        mainMenuCanvasGO.SetActive(false);
        ControlsAndHowToPlayCanvasGO.SetActive(true);
        returnToMenuCanvasGo.SetActive(false);
        gameOverCanvasGo.SetActive(false);
        //gameWinCanvasGo.SetActive(false);

        EventSystem.current.SetSelectedGameObject(ControlsAndHowToPlayFirst);
    }

    private void OpenReturnToMenu()
    {
        mainMenuCanvasGO.SetActive(false);
        ControlsAndHowToPlayCanvasGO.SetActive(false);
        returnToMenuCanvasGo.SetActive(true);
        gameOverCanvasGo.SetActive(false);
        //gameWinCanvasGo.SetActive(false);

        EventSystem.current.SetSelectedGameObject(returnToMenuFirst);
    }

    private void OpenGameOver()
    {
        mainMenuCanvasGO.SetActive(false);
        ControlsAndHowToPlayCanvasGO.SetActive(false);
        returnToMenuCanvasGo.SetActive(false);
        gameOverCanvasGo.SetActive(true);
        //gameWinCanvasGo.SetActive(false);

        EventSystem.current.SetSelectedGameObject(gameOverFirst);
    }

    //close canvas code
    private void CloseAllMenus()
    {
        mainMenuCanvasGO.SetActive(false);
        ControlsAndHowToPlayCanvasGO.SetActive(false);
        returnToMenuCanvasGo.SetActive(false);
        gameOverCanvasGo.SetActive(false);
        //gameWinCanvasGo.SetActive(false);


        EventSystem.current.SetSelectedGameObject(null);
    }

    public void OnreturnToMenuPress()
    {
        OpenReturnToMenu();
    }
    public void OnreturnToMenuBackPress()
    {
        OpenMainMenu();
    }


    public void OnConrollerMenuPress()
    {
        OpenControlsAndHowToPlayFirstMenu();
    }

    public void OnConrollerMenuBackPress()
    {
        OpenMainMenu();
    }

    public void OnResumePress()
    {
        Unpause();
    }

    /*
    public void playButtonSFX()
    {
        AudioManager.instance.PlaySFX("buttonsfx");
    }
    */

    public void QuitToFrontend()
    {
        SceneManager.LoadScene("Front End");
    }
}