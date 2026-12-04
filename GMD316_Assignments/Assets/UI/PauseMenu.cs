using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject gfx;

   

    void Start()
    {
        gfx.SetActive(false);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P))
        {
            gfx.SetActive(!gfx.activeSelf);
        }
    }
}
