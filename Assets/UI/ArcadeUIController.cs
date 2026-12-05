using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ArcadeUIController : MonoBehaviour
{
    private enum ScreenState { Menu, CharacterSelect, InGameHUD }
    private ScreenState currentScreen = ScreenState.Menu;

    private VisualElement menuScreen;
    private VisualElement selectScreen;
    private VisualElement hudScreen;
    private Label pressStartLabel;
    private Button[] mechaCards = new Button[3];
    private readonly string[] mechaTitles = { "UNIT-01 // STRIKER", "UNIT-02 // BASTION", "UNIT-03 // PHANTOM" };
    private int selectedMechaIndex = 0;
    private Label hudMechaName;
    private Label hudScoreLabel;
    private Label hudTimerLabel;
    private VisualElement hudHpFill;
    private VisualElement hudEnergyFill;

    private float simTimer = 88f;
    private int simScore = 14850;
    private float simHp = 85f;
    private float simEnergy = 65f;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        menuScreen = root.Q<VisualElement>("MenuScreen");
        selectScreen = root.Q<VisualElement>("SelectScreen");
        hudScreen = root.Q<VisualElement>("HudScreen");
        pressStartLabel = root.Q<Label>("PressStartLabel");

        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            mechaCards[idx] = root.Q<Button>($"BtnMecha{idx}");
            if (mechaCards[idx] != null)
            {
                mechaCards[idx].clicked += () =>
                {
                    SelectMecha(idx);
                    GoToScreen(ScreenState.InGameHUD);
                };
            }
        }
        hudMechaName = root.Q<Label>("HudMechaName");
        hudScoreLabel = root.Q<Label>("HudScoreLabel");
        hudTimerLabel = root.Q<Label>("HudTimerLabel");
        hudHpFill = root.Q<VisualElement>("HudHpFill");
        hudEnergyFill = root.Q<VisualElement>("HudEnergyFill");

        GoToScreen(ScreenState.Menu);
    }

    private void Update()
    {
        switch (currentScreen)
        {
            case ScreenState.Menu:
                if (pressStartLabel != null)
                {
                    float alpha = Mathf.PingPong(Time.time * 2f, 1f) > 0.3f ? 1f : 0.15f;
                    pressStartLabel.style.opacity = alpha;
                }
                if (Input.anyKeyDown)
                {
                    GoToScreen(ScreenState.CharacterSelect);
                }
                break;

            case ScreenState.CharacterSelect:
                if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                    SelectMecha((selectedMechaIndex + 1) % 3);

                if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                    SelectMecha((selectedMechaIndex + 2) % 3);

                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                    GoToScreen(ScreenState.InGameHUD);

                if (Input.GetKeyDown(KeyCode.Escape))
                    GoToScreen(ScreenState.Menu);
                break;

            case ScreenState.InGameHUD:
                simTimer = Mathf.Max(0f, simTimer - Time.deltaTime);
                simEnergy = Mathf.PingPong(Time.time * 25f, 100f);

                if (hudTimerLabel != null)
                {
                    int mins = Mathf.FloorToInt(simTimer / 60f);
                    int secs = Mathf.FloorToInt(simTimer % 60f);
                    hudTimerLabel.text = $"TIME {mins:00}:{secs:00}";
                }

                if (hudEnergyFill != null)
                    hudEnergyFill.style.width = Length.Percent(simEnergy);
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    simScore += 500;
                    simHp = simHp <= 25f ? 100f : simHp - 15f;

                    if (hudScoreLabel != null) hudScoreLabel.text = simScore.ToString("N0");
                    if (hudHpFill != null) hudHpFill.style.width = Length.Percent(simHp);
                }
                if (Input.GetKeyDown(KeyCode.Escape))
                    GoToScreen(ScreenState.Menu);
                break;
        }
    }

    private void SelectMecha(int index)
    {
        selectedMechaIndex = index;
        for (int i = 0; i < mechaCards.Length; i++)
        {
            if (mechaCards[i] == null) continue;
            if (i == selectedMechaIndex)
                mechaCards[i].AddToClassList("mecha-card-selected");
            else
                mechaCards[i].RemoveFromClassList("mecha-card-selected");
        }

        if (hudMechaName != null)
            hudMechaName.text = mechaTitles[selectedMechaIndex];
    }

    private void GoToScreen(ScreenState nextScreen)
    {
        currentScreen = nextScreen;

        if (menuScreen != null) menuScreen.style.display = nextScreen == ScreenState.Menu ? DisplayStyle.Flex : DisplayStyle.None;
        if (selectScreen != null) selectScreen.style.display = nextScreen == ScreenState.CharacterSelect ? DisplayStyle.Flex : DisplayStyle.None;
        if (hudScreen != null) hudScreen.style.display = nextScreen == ScreenState.InGameHUD ? DisplayStyle.Flex : DisplayStyle.None;

        if (nextScreen == ScreenState.CharacterSelect)
            SelectMecha(selectedMechaIndex);
    }
}