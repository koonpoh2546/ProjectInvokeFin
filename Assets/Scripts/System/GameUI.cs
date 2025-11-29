using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;

    [Header("Game Over / Win Screens")]
    public GameObject canvasWin;
    public GameObject canvasLose;

    [Header("Pause Menu")]
    public GameObject canvasPause;
    private bool isPaused = false;

    [Header("UI References")]
    public GameObject potionUIContainer;
    public TextMeshProUGUI potionText;
    public TextMeshProUGUI healthText;

    [Header("Wave UI")]
    public TextMeshProUGUI waveTimerText;
    public TextMeshProUGUI waveCountText;

    [Header("Weapon Slots Configuration")]
    public GameObject[] weaponHighlights;
    public Image[] weaponIconImages;
    public TextMeshProUGUI[] weaponLevelTexts;
    public Image[] weaponCooldownOverlays;

    [Header("Icon Database")]
    public List<WeaponIconData> iconDatabase;

    [System.Serializable]
    public struct WeaponIconData
    {
        public string weaponID;
        public Sprite iconSprite;
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (canvasWin != null) canvasWin.SetActive(false);
        if (canvasLose != null) canvasLose.SetActive(false);
        if (canvasPause != null) canvasPause.SetActive(false);

        if (PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.onChanged += UpdateAllUI;
            UpdateAllUI();
        }

        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.onHealthChanged += UpdateHealthDisplay;
            UpdateHealthDisplay();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if ((canvasWin != null && canvasWin.activeSelf) || (canvasLose != null && canvasLose.activeSelf))
            {
                return;
            }

            TogglePause();
        }

        UpdateCooldownUI();
        UpdateWaveUI();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (canvasPause != null)
        {
            canvasPause.SetActive(isPaused);
        }

        // Paused ESC
        /* if (isPaused)
        {
            Time.timeScale = 0f; 
        }
        else
        {
            Time.timeScale = 1f; 
        }
        */
    }

    public void ShowWinScreen()
    {
        if (canvasWin != null)
        {
            canvasWin.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void ShowLoseScreen()
    {
        if (canvasLose != null)
        {
            canvasLose.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    private void UpdateWaveUI()
    {
        if (WaveSpawner.Instance == null) return;

        float time = WaveSpawner.Instance.GetTimeRemaining();
        int currentWave = WaveSpawner.Instance.GetCurrentWave();
        int totalWaves = WaveSpawner.Instance.GetTotalWaves();
        bool isBreak = WaveSpawner.Instance.isBreakTime;
        bool isFinished = WaveSpawner.Instance.isGameComplete;

        int timeInt = Mathf.CeilToInt(time);

        if (waveCountText != null)
        {
            waveCountText.text = $"Wave: {currentWave} / {totalWaves}";
        }

        if (waveTimerText != null)
        {
            if (isFinished)
            {
                waveTimerText.text = "VICTORY!";
            }
            else if (isBreak)
            {
                waveTimerText.text = $"Break: {timeInt}";
            }
            else
            {
                waveTimerText.text = $"Wave Time: {timeInt}";
            }
        }
    }

    private void UpdateCooldownUI()
    {
        if (PlayerInventory.Instance == null) return;

        List<Weapon> inventory = PlayerInventory.Instance.weaponList;

        for (int i = 0; i < weaponCooldownOverlays.Length; i++)
        {
            if (weaponCooldownOverlays[i] == null) continue;

            if (i < inventory.Count)
            {
                Weapon w = inventory[i];
                float timeRemaining = w.cooldownReadyTime - Time.time;

                if (timeRemaining > 0)
                {
                    float ratio = timeRemaining / w.attackRate;
                    weaponCooldownOverlays[i].fillAmount = Mathf.Clamp01(ratio);
                }
                else
                {
                    weaponCooldownOverlays[i].fillAmount = 0f;
                }
            }
            else
            {
                weaponCooldownOverlays[i].fillAmount = 0f;
            }
        }
    }

    private void UpdateAllUI()
    {
        UpdatePotionDisplay();
        UpdateWeaponSlots();
    }

    private void UpdatePotionDisplay()
    {
        if (PlayerInventory.Instance == null) return;

        int count = PlayerInventory.Instance.potionCount;

        if (count > 0)
        {
            if (potionUIContainer != null) potionUIContainer.SetActive(true);
            potionText.text = $"Potions: {count}";
        }
        else
        {
            if (potionUIContainer != null) potionUIContainer.SetActive(false);
        }
    }

    private void UpdateHealthDisplay()
    {
        if (PlayerController.Instance != null)
        {
            healthText.text = $"HP: {PlayerController.Instance.CurrentHealth} / {PlayerController.Instance.maxHealth}";
        }
    }

    private void UpdateWeaponSlots()
    {
        if (PlayerInventory.Instance == null) return;

        List<Weapon> inventory = PlayerInventory.Instance.weaponList;
        int currentIndex = PlayerInventory.Instance.currentWeaponIndex;

        for (int i = 0; i < weaponIconImages.Length; i++)
        {
            if (i < inventory.Count)
            {
                weaponIconImages[i].enabled = true;
                weaponIconImages[i].sprite = GetSpriteByID(inventory[i].WeaponID);

                if (i < weaponLevelTexts.Length && weaponLevelTexts[i] != null)
                {
                    weaponLevelTexts[i].text = $"Lv.{inventory[i].currentUpgradeLevel}";
                    weaponLevelTexts[i].gameObject.SetActive(true);
                }

                if (weaponHighlights[i] != null) weaponHighlights[i].SetActive(i == currentIndex);
            }
            else
            {
                weaponIconImages[i].enabled = false;

                if (i < weaponLevelTexts.Length && weaponLevelTexts[i] != null)
                {
                    weaponLevelTexts[i].gameObject.SetActive(false);
                }

                if (weaponHighlights[i] != null) weaponHighlights[i].SetActive(false);
            }
        }
    }

    private Sprite GetSpriteByID(string id)
    {
        foreach (var data in iconDatabase)
        {
            if (data.weaponID == id) return data.iconSprite;
        }
        return null;
    }
}