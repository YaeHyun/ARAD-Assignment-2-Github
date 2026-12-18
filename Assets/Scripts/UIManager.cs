using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject menuContainer;   // parent object that holds all the panels
    [SerializeField] GameObject[] panels;        // panels in order: 0 = first, 1 = second...
    int current;

    public void GoToPanel(int index)
    {
        ShowPanel(index);
    }

    void ShowPanel(int index)
    {
        current = Mathf.Clamp(index, 0, panels.Length - 1);
        for (int i = 0; i < panels.Length; i++)
            panels[i].SetActive(i == current);
    }

}