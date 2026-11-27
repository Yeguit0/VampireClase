using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XpManager : MonoBehaviour
{
    public float currentXp = 0;
    public float maxXp = 20;
    public int currentLevel = 1;
    public bool isLevelUp = false;
    public TextMeshProUGUI levelText;
    public GameObject levelUpPanel;
    public LayerMask xpLayer;
    public Image xpBar;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        xpBar.fillAmount = currentXp / maxXp;
        levelText.text = "Nivel: " + currentLevel.ToString();

        if (currentXp >= maxXp)
        {
            currentXp = 0;
            maxXp *= 1.25f;
            currentLevel++;
            isLevelUp = true;
        }

        if (isLevelUp)
        {
            levelUpPanel.SetActive(true);
        }
        else
        {
            levelUpPanel.SetActive(false);
        }
    }

    public void AddXp(float amount)
    {
        currentXp += amount;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if ((xpLayer & (1 << collision.gameObject.layer)) != 0)
        {
            AddXp(1);
            collision.gameObject.SetActive(false);

        }
    }
}
