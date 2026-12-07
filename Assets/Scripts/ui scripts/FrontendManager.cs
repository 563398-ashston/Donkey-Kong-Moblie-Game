using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class FrontendManager : MonoBehaviour
{
    [Header("Menu Objects")]
    [SerializeField] private GameObject frontendCanvasGO;
    [SerializeField] private GameObject settingsCanvasGO;
    [SerializeField] private GameObject returnToOsCanvasGO;
    [SerializeField] private GameObject controlsAndHowToPlayCanvasGO;
    [SerializeField] private GameObject audioCanvasGO;

    [Header("First Selected Objects")]
    [SerializeField] private GameObject frontendFirst;
    [SerializeField] private GameObject settingsFirst;
    [SerializeField] private GameObject returnToOsFirst;
    [SerializeField] private GameObject controlsAndHowToPlayFirst;
    [SerializeField] private GameObject audioCanvasFirst;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //AudioManager.instance.PlayMusic("MainMenu");

        frontendCanvasGO.SetActive(true);
        settingsCanvasGO.SetActive(false);
        returnToOsCanvasGO.SetActive(false);
        controlsAndHowToPlayCanvasGO.SetActive(false);
        audioCanvasGO.SetActive(false);
    }

    private void OpenFrontend()
    {
        frontendCanvasGO.SetActive(true);
        returnToOsCanvasGO.SetActive(false);
        controlsAndHowToPlayCanvasGO.SetActive(false);

        EventSystem.current.SetSelectedGameObject(frontendFirst);
    }

    private void OpenReturnToOs()
    {
        frontendCanvasGO.SetActive(false);
        returnToOsCanvasGO.SetActive(true);
        controlsAndHowToPlayCanvasGO.SetActive(false);

        EventSystem.current.SetSelectedGameObject(frontendFirst);
    }

    private void OpenControlsAndHowToPlay()
    {
        frontendCanvasGO.SetActive(false);
        returnToOsCanvasGO.SetActive(false);
        controlsAndHowToPlayCanvasGO.SetActive(true);

        EventSystem.current.SetSelectedGameObject(frontendFirst);
    }

    ////////////////////////////////////////////////////////

    public void OnreturnToOsPress()
    {
        OpenReturnToOs();
    }
    public void OnreturnToOsBackPress()
    {
        OpenFrontend();
    }

    ////////////////////////////////////////////////////////

    public void OnOpenControlsAndHowToPlayPress()
    {
        OpenControlsAndHowToPlay();
    }

    public void OnOpenControlsAndHowToPlayBackPress()
    {
        OpenFrontend();
    }

    public void LoadGame()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void playButtonSFX()
    {
        //AudioManager.instance.PlaySFX("buttonsfx");
    }
}
