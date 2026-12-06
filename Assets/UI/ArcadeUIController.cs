using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ArcadeUISimulator : MonoBehaviour
{
    [System.Serializable]
    public struct MechaSlotData
    {
        public string mechaName;
        public Sprite fullPortrait;
        public Sprite slotIcon;
        [Range(0.1f, 1f)] public float hp;
        [Range(0.1f, 1f)] public float stamina;
        [Range(0.1f, 1f)] public float damage;
        [Range(0.1f, 1f)] public float defense;
        [Range(0.1f, 1f)] public float movility;
    }

    [Header("Datos de los 8 Mechas (Opcional asignar Sprites)")]
    [SerializeField]
    private MechaSlotData[] mechas = new MechaSlotData[8]
    {
        new MechaSlotData { mechaName = "00 RISER",       hp = 0.66f, stamina = 0.78f, damage = 0.98f, defense = 0.59f, movility = 0.54f },
        new MechaSlotData { mechaName = "HEAVY ARMS",     hp = 0.92f, stamina = 0.50f, damage = 0.88f, defense = 0.90f, movility = 0.35f },
        new MechaSlotData { mechaName = "DEATHSCYTHE",    hp = 0.60f, stamina = 0.95f, damage = 0.82f, defense = 0.48f, movility = 0.96f },
        new MechaSlotData { mechaName = "WING ZERO",      hp = 0.72f, stamina = 0.85f, damage = 0.94f, defense = 0.65f, movility = 0.88f },
        new MechaSlotData { mechaName = "SANDROCK",       hp = 0.84f, stamina = 0.68f, damage = 0.74f, defense = 0.86f, movility = 0.52f },
        new MechaSlotData { mechaName = "SHENLONG",       hp = 0.70f, stamina = 0.80f, damage = 0.85f, defense = 0.62f, movility = 0.79f },
        new MechaSlotData { mechaName = "TALLGEESE",      hp = 0.76f, stamina = 0.90f, damage = 0.86f, defense = 0.70f, movility = 0.92f },
        new MechaSlotData { mechaName = "Epyon",          hp = 0.80f, stamina = 0.84f, damage = 0.96f, defense = 0.75f, movility = 0.85f }
    };

    private enum ScreenState { Menu, CharacterSelect }
    private ScreenState currentScreen = ScreenState.Menu;

    private VisualElement menuScreen;
    private VisualElement selectScreen;
    private Label pressStartLabel;
    private Label pressSelectLabel;

    // Elementos de Selección
    private Label mechaNameLabel;
    private VisualElement selectedMechaPortrait;
    private Button[] slotButtons = new Button[8];
    private VisualElement[] slotThumbs = new VisualElement[8];

    private VisualElement barHP;
    private VisualElement barStamina;
    private VisualElement barDamage;
    private VisualElement barDefense;
    private VisualElement barMovility;

    private int selectedIndex = 0;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        menuScreen = root.Q<VisualElement>("MenuScreen");
        selectScreen = root.Q<VisualElement>("SelectScreen");
        pressStartLabel = root.Q<Label>("PressStartLabel");
        pressSelectLabel = root.Q<Label>("PressSelectLabel");

        mechaNameLabel = root.Q<Label>("MechaNameLabel");
        selectedMechaPortrait = root.Q<VisualElement>("SelectedMechaPortrait");

        barHP = root.Q<VisualElement>("BarHP");
        barStamina = root.Q<VisualElement>("BarStamina");
        barDamage = root.Q<VisualElement>("BarDamage");
        barDefense = root.Q<VisualElement>("BarDefense");
        barMovility = root.Q<VisualElement>("BarMovility");

        for (int i = 0; i < 8; i++)
        {
            int idx = i;
            slotButtons[idx] = root.Q<Button>($"SlotBtn{idx}");
            slotThumbs[idx] = root.Q<VisualElement>($"SlotThumb{idx}");

            if (slotButtons[idx] != null)
            {
                slotButtons[idx].clicked += () => SelectSlot(idx);
            }

            if (slotThumbs[idx] != null && idx < mechas.Length && mechas[idx].slotIcon != null)
            {
                slotThumbs[idx].style.backgroundImage = new StyleBackground(mechas[idx].slotIcon);
                slotThumbs[idx].style.backgroundColor = Color.clear;
            }
        }

        GoToScreen(ScreenState.Menu);
    }

    private void Update()
    {
        if (currentScreen == ScreenState.Menu)
        {
            if (pressStartLabel != null)
            {
                pressStartLabel.style.opacity = Mathf.PingPong(Time.time * 2f, 1f) > 0.3f ? 1f : 0.15f;
            }

            // Cualquier tecla pasa a Selección de Personaje
            if (Input.anyKeyDown)
            {
                GoToScreen(ScreenState.CharacterSelect);
            }
        }
        else if (currentScreen == ScreenState.CharacterSelect)
        {
            if (pressSelectLabel != null)
            {
                pressSelectLabel.style.opacity = Mathf.PingPong(Time.time * 2f, 1f) > 0.3f ? 1f : 0.15f;
            }

            // Navegar entre los 8 slots con A/D o Flechas
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                SelectSlot((selectedIndex + 1) % 8);

            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                SelectSlot((selectedIndex + 7) % 8);

            // ESC regresa al Menú Principal
            if (Input.GetKeyDown(KeyCode.Escape))
                GoToScreen(ScreenState.Menu);
        }
    }

    private void SelectSlot(int index)
    {
        selectedIndex = index;

        for (int i = 0; i < slotButtons.Length; i++)
        {
            if (slotButtons[i] == null) continue;
            if (i == selectedIndex)
                slotButtons[i].AddToClassList("yellow-slot-active");
            else
                slotButtons[i].RemoveFromClassList("yellow-slot-active");
        }

        if (mechas == null || selectedIndex >= mechas.Length) return;

        MechaSlotData data = mechas[selectedIndex];
        if (mechaNameLabel != null) mechaNameLabel.text = data.mechaName;

        if (selectedMechaPortrait != null && data.fullPortrait != null)
        {
            selectedMechaPortrait.style.backgroundImage = new StyleBackground(data.fullPortrait);
            selectedMechaPortrait.style.backgroundColor = Color.clear;
        }

        if (barHP != null) barHP.style.width = Length.Percent(data.hp * 100f);
        if (barStamina != null) barStamina.style.width = Length.Percent(data.stamina * 100f);
        if (barDamage != null) barDamage.style.width = Length.Percent(data.damage * 100f);
        if (barDefense != null) barDefense.style.width = Length.Percent(data.defense * 100f);
        if (barMovility != null) barMovility.style.width = Length.Percent(data.movility * 100f);
    }

    private void GoToScreen(ScreenState nextScreen)
    {
        currentScreen = nextScreen;

        if (menuScreen != null) menuScreen.style.display = nextScreen == ScreenState.Menu ? DisplayStyle.Flex : DisplayStyle.None;
        if (selectScreen != null) selectScreen.style.display = nextScreen == ScreenState.CharacterSelect ? DisplayStyle.Flex : DisplayStyle.None;

        if (nextScreen == ScreenState.CharacterSelect)
            SelectSlot(selectedIndex);
    }
}