using UnityEngine;
using UnityEngine.UI;

public class QuestButtonScript : MonoBehaviour
{
    private MazementScript MazementScript;
    private Button Button;

    private void Awake()
    {
        MazementScript = FindObjectOfType<MazementScript>();
        if (MazementScript == null)
        {
            Debug.LogError("MazementScript not found in scene!");
        }

        Button = GetComponent<Button>();
        if (Button != null)
        {
            // Автоматически подписываемся на клик
            Button.onClick.AddListener(addQuest);
        }
        else
        {
            Debug.LogError("Button component not found on this GameObject!", this);
        }
    }
    public void addQuest()
    {
        MazementScript.AddQuest(gameObject);
    }
}
