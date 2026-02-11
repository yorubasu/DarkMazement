using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.UI;


public class DeathIconScript : MonoBehaviour
{
    public MazementScript MazementManager;
    private Image image;
    private bool islight = true;
    private void Start()
    {
        MazementManager = GameObject.FindWithTag("MazementManager").GetComponent<MazementScript>();
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (MazementManager.isLampActive && !islight)
        {
            image.color = new Color(image.color.r, image.color.g, image.color.b, 1f);
            islight = true;
        }
        else if (!MazementManager.isLampActive && islight)
        {
            image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
            islight = false;
        }
    }
}
