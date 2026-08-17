using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private float healDelay;
    [SerializeField] private float healRate;
    [SerializeField] private AudioClip hurtSound;

    private float timeLastDamaged;
    private float timeLastHealed;

    public HealthSystem healthSystem;

    private PerkInventory perkInventory;
    
    private Texture2D crosshairTexture;

    private void Awake()
    {
        healthSystem = new HealthSystem(health);
        healthSystem.OnDamaged += OnDamaged;

        perkInventory = GetComponent<PerkInventory>();
        perkInventory.OnPerkAdd += PerkInventory_OnPerkAdd;
        
        // Setup crosshair cursor
        SetupCrosshairCursor();
    }
    
    private void SetupCrosshairCursor()
    {
        int size = 16;
        crosshairTexture = new Texture2D(size, size);
        
        Color transparent = new Color(0, 0, 0, 0);
        Color white = Color.white;
        Color outline = new Color(0, 0, 0, 0.8f);
        
        // Clear texture
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                crosshairTexture.SetPixel(x, y, transparent);
        
        int center = size / 2;
        
        // Draw crosshair
        for (int x = 3; x <= 12; x++)
        {
            if (x >= 7 && x <= 8) continue;
            crosshairTexture.SetPixel(x, center, white);
            crosshairTexture.SetPixel(x, center - 1, outline);
            crosshairTexture.SetPixel(x, center + 1, outline);
        }
        
        for (int y = 3; y <= 12; y++)
        {
            if (y >= 7 && y <= 8) continue;
            crosshairTexture.SetPixel(center, y, white);
            crosshairTexture.SetPixel(center - 1, y, outline);
            crosshairTexture.SetPixel(center + 1, y, outline);
        }
        
        crosshairTexture.SetPixel(center, center, white);
        crosshairTexture.Apply();
        crosshairTexture.filterMode = FilterMode.Point;
        
        Vector2 hotspot = new Vector2(center, center);
        Cursor.SetCursor(crosshairTexture, hotspot, CursorMode.Auto);
    }
    
    private void OnDestroy()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    private void PerkInventory_OnPerkAdd(object sender, PerkSO perk)
    {
        if (perk.type == PerkSO.Type.Juggernog)
        {
            healthSystem.SetHealthMax(healthSystem.GetHealth() + 100, false);
            healthSystem.Heal(100);
        }
    }

    private void OnDamaged(object sender, EventArgs e)
    {
        if (healthSystem.GetHealth() > 0)
        {
            SoundManager.PlaySound(hurtSound, 1f, 0.1f);
        }

        timeLastDamaged = Time.time;
    }

    private void Update()
    {
        if (Time.time - timeLastDamaged > healDelay && Time.time - timeLastHealed > healRate)
        {
            timeLastHealed = Time.time;
            healthSystem.Heal(1);
        }
    }

    public HealthSystem GetHealthSystem()
    {
        return healthSystem;
    }
}
