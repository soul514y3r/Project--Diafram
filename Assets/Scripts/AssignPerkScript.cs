using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[NoAutoStaticsCleanup]
public partial class AssignPerkScript : MonoBehaviour
{
    public static bool isOpen {get; set;}
    public Stats stats;
    public List<PerkDefinition> perks = new List<PerkDefinition>();
    public PanelRenderer PerkUI;
    InputAction PerkUIAction;
    ScrollView listView;
    Label PerkDesc;
    [AutoStaticsCleanup]
    public static PerkList PerkBase{get; set;}

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Load()
    {
    PerkBase = Resources.Load<PerkList>("Perk List");
    PerkLookup.Build(PerkBase.perks);
    }
    void Awake()
    {
        isOpen = false;
        PerkUIAction = InputSystem.actions.FindAction("PerkUI");
        PerkUI.RegisterUIReloadCallback(OnUI);
        ReloadPerks();
    }
    void OnDestroy()
    {
        PerkUI.UnregisterUIReloadCallback(OnUI);
    }
    void OnEnable()
    {
        PerkUIAction.performed += SwitchUIOnOff;
    }
    void OnDisable()
    {
        PerkUIAction.performed -= SwitchUIOnOff;
    }

    void SwitchUIOnOff(InputAction.CallbackContext ctx)
    {
        if(listView.enabledInHierarchy)
        ClosePerkList();
        else
        OpenPerkList();
    }
    void OnUI(PanelRenderer renderer, VisualElement root, int versioned)
    {
        listView = root.Q<ScrollView>("PerkListContainer");
        PerkDesc = root.Q<Label>("PerkDescription");
        listView.Clear();
        for (int i = 0; i < PerkBase.perks.Count(); i++)
        {
            PerkDefinition prk = PerkBase.perks[i];
            var perkbutton = new Button{text = prk.displayName};
            perkbutton.AddToClassList("unity-button");
            if(!HasReq(prk))
            {
                perkbutton.SetEnabled(false);
            }
            else
            {
                perkbutton.SetEnabled(true);
            }
            perkbutton.clicked += () => AddPerk(prk);
            perkbutton.RegisterCallback<PointerEnterEvent>(_ => Describe(prk));
            listView.Add(perkbutton);
        }
        listView.SetEnabled(false);
        PerkDesc.SetEnabled(false);
    }
    void AddPerk(PerkDefinition perk)
    {
        stats.perks.Add(perk.displayName);
        ReloadPerks();
    }
    void ReloadPerks()
    {
        perks.Clear();
        foreach(string perkID in stats.perks)
        {
            PerkLookup.TryGetIndex(perkID, out int indx);
            perks.Add(PerkBase.perks[indx]);
        }
    }
    void Describe(PerkDefinition perk)
    { 
        PerkDesc.text = perk.displayName + "\n ";
       var requriementsList = new List<string>();
       foreach(Requirement req in perk.requirements)
        {
            if(perks.Contains(perk))
            {
                PerkDesc.text += "\n " + "Perk Owned";
                return;
            }
            Color color = stats.Get(req.StatReq) >= req.NumReq ? new Color(0,1,0) : new Color(1,0,0);
            string hex = UnityEngine.ColorUtility.ToHtmlStringRGB(color);
            string reqStr = req.StatReq.ToString() + ": " + req.NumReq.ToString();
            PerkDesc.text += "\n " + $"<color=#{hex}>{reqStr}</color>";
            requriementsList.Add(reqStr);
        }
         
    }
    bool HasReq(PerkDefinition perk) => !perks.Contains(perk) &&
        perk.requirements.All(r => stats.Get(r.StatReq) >= r.NumReq);
    
    

    void OpenPerkList()
    {
        listView.SetEnabled(true);
        PerkDesc.SetEnabled(true);
        listView.Focus();
        Time.timeScale = 0.1f;
        isOpen = true;
    }
    void ClosePerkList()
    {
        listView.SetEnabled(false);
        PerkDesc.SetEnabled(false);
        Time.timeScale = 1;
        isOpen = false;
    }

    [ContextMenu("Open Perk List")] void Open() => OpenPerkList();
    [ContextMenu("Close Perk List")] void Close() => ClosePerkList();


}

