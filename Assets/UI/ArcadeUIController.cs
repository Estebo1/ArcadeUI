using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ArcadeScreenCycler : MonoBehaviour
{
    private VisualElement[] screens;
    private int currentIndex = 0;
    private Label mechaNameLabel;
    private VisualElement portraitElement;
    private VisualElement[] statBars;
    private readonly string[] mechaNames =
    {
        "STRIKER-01",
        "VANGUARD-X",
        "GOLIATH-IV",
        "PHANTOM-07",
        "VALKYRIES",
        "TITAN",
        "SPECTRE",
        "APEX"
    };

    private readonly float[][] mechaStats =
    {
        new[] { 66f, 78f, 98f, 59f, 54f },
        new[] { 85f, 62f, 74f, 88f, 45f },
        new[] { 96f, 48f, 92f, 95f, 32f },
        new[] { 52f, 95f, 80f, 44f, 98f },
        new[] { 70f, 88f, 76f, 65f, 90f },
        new[] { 90f, 55f, 85f, 91f, 40f },
        new[] { 58f, 92f, 89f, 50f, 94f },
        new[] { 80f, 85f, 95f, 78f, 82f }
    };

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        screens = new VisualElement[]
        {
            root.Q<VisualElement>("MenuScreen"),
            root.Q<VisualElement>("SelectScreen"),
            root.Q<VisualElement>("HudScreen")
        };

        mechaNameLabel = root.Q<Label>("MechaNameLabel");
        portraitElement = root.Q<VisualElement>("SelectedMechaPortrait");
        statBars = root.Query<VisualElement>(className: "stat-line").ToList().ToArray();

        for (int i = 0; i < 8; i++)
        {
            int index = i;
            var slot = root.Q<VisualElement>($"Slot{index}");
            var slotImg = root.Q<VisualElement>($"MechaImage{index}");

            if (slot != null)
            {
                slot.RegisterCallback<PointerEnterEvent>(_ => ApplyMechaData(index, slotImg));
            }
        }
        string[] dirNames = { "BtnDirLeft", "BtnDirBack", "BtnDirFront", "BtnDirRight" };
        Color defaultDirColor = new Color32(28, 34, 42, 255);
        Color hoverDirColor = new Color32(255, 217, 0, 255);
        foreach (string dirName in dirNames)
        {
            var btn = root.Q<VisualElement>(dirName);
            if (btn == null) continue;

            var lbl = btn.Q<Label>();
            btn.RegisterCallback<PointerEnterEvent>(_ =>
            {
                btn.style.backgroundColor = hoverDirColor;
                if (lbl != null) lbl.style.color = Color.black;
            });
            btn.RegisterCallback<PointerLeaveEvent>(_ =>
            {
                btn.style.backgroundColor = defaultDirColor;
                if (lbl != null) lbl.style.color = Color.white;
            });
        }
        ShowScreen(0);
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            currentIndex = (currentIndex + 1) % screens.Length;
            ShowScreen(currentIndex);
        }
    }
    private void ApplyMechaData(int index, VisualElement slotImg)
    {
        if (mechaNameLabel != null) mechaNameLabel.text = mechaNames[index];
        if (portraitElement != null && slotImg != null) portraitElement.style.backgroundImage = slotImg.resolvedStyle.backgroundImage;
        float[] stats = mechaStats[index];
        for (int i = 0; i < statBars.Length && i < stats.Length; i++)
        {
            statBars[i].style.width = Length.Percent(stats[i]);
        }
    }
    private void ShowScreen(int index)
    {
        for (int i = 0; i < screens.Length; i++)
        {
            if (screens[i] == null) continue;
            screens[i].style.display = (i == index) ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}