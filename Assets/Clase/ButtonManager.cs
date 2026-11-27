using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    public LevelUpButtons levelUp;
    public XpManager xpManager;
    public GameObject panelLevelUp;


    [Header("Interfaz")]
    public TMP_Text textoNombre;
    public TMP_Text textoDesc;
    public Image imagenItem;


    void Start()
    {
        textoNombre.text = levelUp.nombreItem;
        textoDesc.text = levelUp.descripcion;
        imagenItem.sprite = levelUp.portada;
    }



    public void SubirNivelBase()
    {
        //ataqueBase.enabled = true;
        //panelLevelUp.SetActive(false);
        xpManager.isLevelUp = false;
    }

    public void SubirNivelArea()
    {
        //ataqueArea.enabled = true;
       // panelLevelUp.SetActive(false);
        xpManager.isLevelUp = false;
        //ataqueArea.activated = true;
    }
}
