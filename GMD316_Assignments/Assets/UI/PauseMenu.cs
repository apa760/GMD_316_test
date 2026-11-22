using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject gfx;

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P))
        {
            gfx.SetActive(!gfx.activeSelf);
        }
    }
}
