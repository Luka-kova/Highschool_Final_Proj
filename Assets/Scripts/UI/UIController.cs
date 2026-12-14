
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class UIController : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;
    [SerializeField] PlayerDataSO playerData;
    [SerializeField] ItemsDataBase itemsDB;
    [SerializeField] AudioMixer audioMixer;
    private bool isGamePaused = false;
    private Color myColor = (Color)new Color32(221, 182, 120, 255);

    private string changedRes = $"{Screen.width}x{Screen.height}";

    VisualElement root;
    VisualElement settingsMenu;
    VisualElement pauseMenu;
    VisualElement pickupTip;
    VisualElement inventoryMenu;
    List<VisualElement> itemSlots;
    Button settingsBackButton;
    Button settingsButton;
    Slider musicVolumeSlider;
    Slider sfxVolumeSlider;
    Slider volumeSlider;
    Button resumeButton;
    Button quitButton;
    Button dropItemButton;
    DropdownField resDropdown; 
    Toggle fullScreenToggle;
    Toggle vsyncToggle;
    Label itemDescription;
    Label itemName;
    int selectedInventorySlot;

    void Start()
    {
        LoadOptions();

        //UpdateItemsInUI();

        resumeButton.clicked += ResumeGame;
        quitButton.clicked += QuitGame;
        settingsBackButton.clicked += CloseSettings;
        settingsButton.clicked += OpenSettings;
        dropItemButton.clicked += DropItem;
        foreach (var slot in itemSlots)
        {
            var clickHandler = new Clickable(() => 
            {
                int slotID = itemSlots.IndexOf(slot);
                selectedInventorySlot = slotID;
                ShowItemInfo(slotID);
            });
            slot.AddManipulator(clickHandler);
        }
    }

    void DropItem()
    {
        Instantiate(itemsDB.GetItemById(playerData.itemIDs[selectedInventorySlot]).onGroundPrefab, playerData.playerPosition, Quaternion.identity);
        playerData.itemIDs[selectedInventorySlot] = 0;
        playerData.RaiseInvChange();
        dropItemButton.visible = false;
    }

    void UpdateInventory()
    {
        Debug.Log($"Updating Inventory \nselected slot: {selectedInventorySlot}");
        UpdateItemsInUI();
        ShowItemInfo(selectedInventorySlot);
    }

    void ShowItemInfo(int slotIndex)
    {
        itemName.text = "";
        itemDescription.text = "";
        dropItemButton.visible = false;
        try
        {
            var item = itemsDB.GetItemById(playerData.itemIDs[slotIndex]);
            itemName.text = item.name;
            itemDescription.text = item.description;
            dropItemButton.visible = playerData.itemIDs[slotIndex] != 0;
        }
        catch { }
    }

    void ResumeGame()
    {
        pauseMenu.visible = false;
        isGamePaused = false;
        Time.timeScale = 1;
    }

    void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    // Update is called once per frame
    void Update()
    {
        var keyboard = Keyboard.current;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (!isGamePaused)
            {
                pauseMenu.visible = true;
                isGamePaused = true;
                Time.timeScale = 0;
            }
            else
            {
                pauseMenu.visible = false;
                settingsMenu.visible = false;
                SaveOptions();
                isGamePaused = false;
                Time.timeScale = 1;
            }
        }

        if (keyboard.tabKey.wasPressedThisFrame)
        {
            if(!pauseMenu.visible && !settingsMenu.visible)
            {
                if(!isGamePaused)
                {
                    inventoryMenu.visible = true;
                    UpdateItemsInUI();
                    isGamePaused = true;
                    Time.timeScale = 0;
                }
                else
                {
                    inventoryMenu.visible = false;
                    dropItemButton.visible = false;
                    isGamePaused = false;
                    Time.timeScale = 1;
                }
            }
        }

        if (playerData.selectedItemSprite != null)
        {
            pickupTip.visible = true;
        }
        else pickupTip .visible = false;

            List<VisualElement> items = uiDocument.rootVisualElement.Q<VisualElement>().Children().ToList();
        foreach (VisualElement item in items)
        {
            //item.style.backgroundColor = Color.red;
        }
    }
    enum Sound { Master, SFX, Music };
    private void Awake()
    {
        playerData.itemInventoryChange += UpdateInventory;

        root = uiDocument.rootVisualElement;
        resDropdown = root.Q<DropdownField>(name: "ResolutionDropdown");
        fullScreenToggle = root.Q<Toggle>(name: "FullScreenToggle");
        vsyncToggle = root.Q<Toggle>(name: "V-SyncToggle");
        volumeSlider = root.Q<Slider>(name: "VolumeSlider");
        sfxVolumeSlider = root.Q<Slider>(name: "SFXVolumeSlider");
        musicVolumeSlider = root.Q<Slider>(name: "MusicVolumeSlider");
        settingsMenu = root.Q<VisualElement>(name: "SettingsMenu");
        settingsBackButton = root.Q<Button>(name: "SettingsBackButton");
        settingsButton = root.Q<Button>(name: "SettingsButton");
        resumeButton = root.Q<Button>(name: "ResumeButton");
        quitButton = root.Q<Button>(name: "QuitButton");
        pauseMenu = root.Q<VisualElement>(name: "PauseMenu");
        pickupTip = root.Q<VisualElement>(name: "PickupTip");
        itemSlots = root.Query<VisualElement>(name: "itemSlot").ToList();
        inventoryMenu = root.Q<VisualElement>(name: "InventoryMenu");
        itemName = root.Q<Label>(name: "ItemNameLabel");
        itemDescription = root.Q<Label>(name: "ItemDescription");
        dropItemButton = root.Q<Button>(name: "DropItemButton");

        // 1. Get unique resolutions (prevents duplicates from refresh rates)
        List<string> options = new List<string>();
        foreach (var res in Screen.resolutions)
        {
            string s = $"{res.width}x{res.height}";
            if (!options.Contains(s)) options.Add(s);
        }
        resDropdown.choices = options;

        // 2. Set initial UI state
        string currentRes = $"{Screen.width}x{Screen.height}";
        resDropdown.value = options.Contains(currentRes) ? currentRes : options[0];
        fullScreenToggle.value = Screen.fullScreen;

        // 3. Register Callbacks (Pass the ACTUAL current values of the UI)
        resDropdown.RegisterValueChangedCallback(evt => {
            ApplySettings(evt.newValue, fullScreenToggle.value);
        });

        fullScreenToggle.RegisterValueChangedCallback(evt => {
            ApplySettings(resDropdown.value, evt.newValue);
        });

        vsyncToggle.RegisterValueChangedCallback(evt =>
        {
            UpdateVSync(evt.newValue);
        });

        volumeSlider.RegisterValueChangedCallback(evt =>
        {
            UpdateSound(evt.newValue, Sound.Master);
        });

        musicVolumeSlider.RegisterValueChangedCallback(evt =>
        {
            UpdateSound(evt.newValue, Sound.Music);
        });

        sfxVolumeSlider.RegisterValueChangedCallback(evt =>
        {
            UpdateSound(evt.newValue, Sound.SFX);
        });
    }

    void OpenSettings()
    {
        pauseMenu.visible = false;
        settingsMenu.visible = true;
        settingsMenu.Q<VisualElement>("SettingsPanel").visible = true;
    }
    void CloseSettings()
    {
        pauseMenu.visible = true;
        settingsMenu.visible = false;
        settingsMenu.Q<VisualElement>("SettingsPanel").visible = false;
        SaveOptions();
    }

    private void UpdateSound(float value, Sound soundToChange)
    {
        float volumeInDb = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20;

        switch(soundToChange)
        {
            case (Sound.Master):
                {
                    audioMixer.SetFloat("Master", volumeInDb);
                    break;
                }
            case (Sound.Music):
                {
                    audioMixer.SetFloat("Music", volumeInDb);
                    break;
                }
            case (Sound.SFX):
                {
                    audioMixer.SetFloat("SFX", volumeInDb);
                    break;
                }
        }
    }

    private void UpdateVSync(bool state)
    {
        QualitySettings.vSyncCount = state ? 1 : 0;
    }

    void ApplySettings(string resString, bool isFull)
    {
        changedRes = resString;

        // Simple split: "1920x1080" -> ["1920", "1080"]
        string[] parts = resString.Split('x');
        if (parts.Length < 2) return;

        int w = int.Parse(parts[0]);
        // Take only the first part of the height in case of "1080 16:9"
        int h = int.Parse(parts[1].Split(' ')[0]);

        FullScreenMode mode = isFull ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed;
        Screen.SetResolution(w, h, mode);
    }

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        // 1. Find your dropdown by name or type
        var dropdown = root.Q<DropdownField>("ResolutionDropdown");

        if (dropdown != null)
        {
            // 2. We listen for the "AttachToPanelEvent" on the dropdown's internal elements
            // Because the popup is created dynamically, we target the dropdown itself
            // and wait for it to spawn its menu.
            dropdown.RegisterCallback<PointerDownEvent>(evt => {
                // We use a brief schedule to wait for the menu to actually exist in the DOM
                dropdown.schedule.Execute(() => {
                    ApplyPopupStyles(dropdown);
                }).ExecuteLater(1); // 50ms delay is usually enough for the popup to spawn
            });
        }
    }

    void ApplyPopupStyles(DropdownField dropdown)
    {
        // 3. Find the popup container in the panel. 
        // Popups are added to the 'panel.visualTree' at the root level.
        var panelRoot = dropdown.panel.visualTree;

        // Unity's internal class for the dropdown popup
        var popup = panelRoot.Q(className: "unity-base-dropdown__container-inner");
        if (popup == null) return;
        var scroll = popup.Q(className: "unity-scroll-view__vertical-scroller").Q(name: "unity-drag-container");
        if (scroll == null) return;
        scroll.style.borderBottomWidth = 0;
        scroll.style.borderTopWidth = 0;
        scroll.style.borderRightWidth = 0;
        scroll.style.borderLeftWidth = 0;

        var tracker = scroll.Q(name: "unity-tracker");
        var draggerBorder = scroll.Q(name: "unity-dragger-border");
        var dragger = scroll.Q(name: "unity-dragger");
        var arrowUp = popup.Q(name: "unity-low-button");
        var arrowDown = popup.Q(name: "unity-high-button");

        tracker.style.backgroundColor = new Color(0, 0, 0, 0.5f);
        tracker.style.borderBottomWidth = 0;
        tracker.style.borderTopWidth = 0;
        tracker.style.borderRightWidth = 0;
        tracker.style.borderLeftWidth = 0;
        dragger.style.backgroundColor = myColor;
        dragger.style.width = 5;
        dragger.style.right = StyleKeyword.Auto;
        dragger.style.left = StyleKeyword.Auto;
        dragger.style.alignSelf = Align.Center;
        arrowUp.style.unityBackgroundImageTintColor = myColor;
        arrowUp.style.backgroundColor = new Color(0, 0, 0, 0.5f);
        arrowUp.style.borderBottomWidth = 0;
        arrowUp.style.borderTopWidth = 0;
        arrowUp.style.borderRightWidth = 0;
        arrowUp.style.borderLeftWidth = 0;

        arrowDown.style.unityBackgroundImageTintColor = myColor;
        arrowDown.style.backgroundColor = new Color(0, 0, 0, 0.5f);
        arrowDown.style.borderBottomWidth = 0;
        arrowDown.style.borderTopWidth = 0;
        arrowDown.style.borderRightWidth = 0;
        arrowDown.style.borderLeftWidth = 0;

        if (popup != null)
        {
            // Set the background of the whole menu
            popup.style.backgroundColor = new Color(0, 255, 0, 0);

            // 4. Find all items inside that popup and style them
            var items = popup.Query(className: "unity-base-dropdown__item").ToList();

            foreach (var item in items)
            {
                item.style.backgroundColor = new Color(0, 0, 0, 0.5f);
                item.Q<Label>().style.color = myColor;
                item.Q(className: "unity-base-dropdown__checkmark").style.unityBackgroundImageTintColor = myColor;
            }
        }
    }

    void SaveOptions()
    {
        PlayerPrefs.SetInt("FullScreen", fullScreenToggle.value ? 1 : 0);
        PlayerPrefs.SetInt("V-Sync", vsyncToggle.value ? 1 : 0);
        #if !UNITY_EDITOR
            PlayerPrefs.SetString("Resolution", $"{Screen.width}x{Screen.height}"); 
        #else
            PlayerPrefs.SetString("Resolution", changedRes);
        #endif
        PlayerPrefs.SetFloat("MasterVolume", volumeSlider.value);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolumeSlider.value);
        PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);
        PlayerPrefs.Save();
    }

    void LoadOptions()
    {
        if (PlayerPrefs.HasKey("FullScreen") && PlayerPrefs.HasKey("Resolution"))
        {
            fullScreenToggle.value = PlayerPrefs.GetInt("FullScreen") == 1;
            ApplySettings(PlayerPrefs.GetString("Resolution"), PlayerPrefs.GetInt("FullScreen") == 1);
        }
        if (PlayerPrefs.HasKey("V-Sync"))
        {
            vsyncToggle.value = PlayerPrefs.GetInt("V-Sync") == 1;
            UpdateVSync(PlayerPrefs.GetInt("V-Sync") == 1);
        }
        if (PlayerPrefs.HasKey("MasterVolume")) volumeSlider.value = PlayerPrefs.GetFloat("MasterVolume");
        if (PlayerPrefs.HasKey("SFXVolume")) sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume");
        if (PlayerPrefs.HasKey("MusicVolume")) musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume");
    }

    void UpdateItemsInUI()
    {
        for (int i = 0; i < 9; i++)
        {
            if (itemsDB.GetItemById(playerData.itemIDs[i]) != null)
            {
                itemSlots[i].style.backgroundImage = new StyleBackground(itemsDB.GetItemById(playerData.itemIDs[i]).itemSprite);
                itemSlots[i].userData = playerData.itemIDs[i];
            }
            else itemSlots[i].style.backgroundImage = null;
        }
    }
}
