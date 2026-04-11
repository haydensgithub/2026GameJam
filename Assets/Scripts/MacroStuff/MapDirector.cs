using UnityEngine;
using UnityEngine.SceneManagement;

public class MapDirector : MonoBehaviour
{
    public string MainLevelname;
    public string TitleLevelname;

    public void OpenMainLevel()
    {
        SceneManager.LoadScene(MainLevelname);
    }

    public void OpenTitle()
    {
        SceneManager.LoadScene(TitleLevelname);
    }
}
