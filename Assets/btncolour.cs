using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class btncolour : MonoBehaviour
{
    public Button[] buttons;
    private Color redcolor=new Color(1f,0.4481f,0.4481f);
    // Start is called before the first frame update
    void Start()
    {
        foreach (var button in buttons)
        {
            button.onClick.AddListener(()=>clickChangecolour(button));
            button.image.color=new Color(0.5f,0.5f,0.5f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void clickChangecolour(Button clickbutton)
    {
        foreach(var button in buttons)
        {
            button.image.color=new Color(0.5f,0.5f,0.5f);
        }
        clickbutton.image.color=redcolor;
    }
}
