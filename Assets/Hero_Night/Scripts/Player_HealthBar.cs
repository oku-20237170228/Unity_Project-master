using UnityEngine;
using UnityEngine.UI;

public class Player_HealthBar : MonoBehaviour
{
    public Image BackGroundImg;
    public Image HealtImg;

    public float MaxHealth = 100f; 
    float CurrentHealth;
    public bool isDead = false;

    private Player_Script playerScript;

    void Start()
    {
        CurrentHealth = MaxHealth;
        playerScript = FindFirstObjectByType<Player_Script>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K)) GetDamage(10);

        if (HealtImg.fillAmount != BackGroundImg.fillAmount)
        {
            BackGroundImg.fillAmount = Mathf.Lerp(BackGroundImg.fillAmount, HealtImg.fillAmount, 0.05f);
        }
    }

    public void GetDamage(float damage) 
    {
        // --- BLOCK KONTROLÜ ---
        if (playerScript != null && playerScript.isBlocking)
        {
            // 1. BlockHit animasyonunu çalıştır (Senin 'Block' dediğin sarsılma)
            playerScript.TriggerBlockHit();

            // 2. Hasarı engelle
            return; 
        }

        // --- NORMAL HASAR ---
        CurrentHealth -= damage;
        HealtImg.fillAmount = CurrentHealth / MaxHealth;

        if(playerScript != null && !isDead)
        {
            playerScript.TriggerHurt(); // Normal Hurt animasyonu
        }

        if(CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            isDead = true;
        }
    }
}