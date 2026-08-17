using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TipBoard : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject tipPanel;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private string tipMessage = "Meo may be";
    
    private bool isOpen = false;
    
    private void Start()
    {
        if (tipPanel != null)
        {
            tipPanel.SetActive(false);
        }
    }
    
    private void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseTipPanel();
        }
    }
    
    public void Interact()
    {
        if (isOpen)
        {
            CloseTipPanel();
        }
        else
        {
            OpenTipPanel();
        }
    }
    
    private void OpenTipPanel()
    {
        isOpen = true;
        if (tipPanel != null)
        {
            tipPanel.SetActive(true);
        }
        
        if (tipText != null)
        {
            tipText.text = tipMessage;
        }
        
        Time.timeScale = 0f;
    }
    
    private void CloseTipPanel()
    {
        isOpen = false;
        if (tipPanel != null)
        {
            tipPanel.SetActive(false);
        }
        Time.timeScale = 1f;
    }
    
    public string GetInteractText()
    {
        return "Nhan  E  de  xem  meo";
    }
}
