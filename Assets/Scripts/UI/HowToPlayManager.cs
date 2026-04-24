using UnityEngine;
using TMPro;

public class HowToPlayManager : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text contentText;
    public GameObject elementsContainer;

    private int page = 0;

    string[] pages = new string[]
    {
        "OBJECTIVE\n\nYou are trapped in a maze.\nYour goal is to find the EXIT.\n\n• Explore the maze step-by-step\n• Find the KEY to unlock the door\n• Reach the EXIT safely\n• Avoid traps and wrong paths",

        "CONTROLS\n\nUse keyboard to move:\n\n• W / ↑ → Move Up\n• S / ↓ → Move Down\n• A / ← → Move Left\n• D / → Move Right\n\n• R → Respawn to last checkpoint\n• H → Show hint (AI mode only)",

        "TRIAL MODE (GUIDED MODE)\n\nBest for beginners.\n\n• You have unlimited lives\n• You can use hints anytime (press H)\n• Your path is compared with the optimal AI path\n• Try to reach the goal with fewer steps",

        "HARDCORE MODE (CHALLENGE MODE)\n\nFor experienced players.\n\n• Limited lives — be careful!\n• No hints available\n• Traps will reduce your lives\n• Game ends if lives reach 0\n• Score depends on your performance",

        "\n\n"
    };

    void Start()
    {
        UpdatePage();
    }

    public void OpenPanel()
    {
        panel.SetActive(true);
        page = 0;
        UpdatePage();
    }

    public void ClosePanel()
    {
        panel.SetActive(false);
    }

    public void NextPage()
    {
        if (page < pages.Length - 1)
        {
            page++;
            UpdatePage();
        }
    }

    public void PrevPage()
    {
        if (page > 0)
        {
            page--;
            UpdatePage();
        }
    }

    void UpdatePage()
    {
        contentText.text = pages[page];

        // Show icons only on last page
        if (page == 4)
            elementsContainer.SetActive(true);
        else
            elementsContainer.SetActive(false);
    }
}