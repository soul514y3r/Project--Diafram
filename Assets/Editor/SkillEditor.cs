using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.UIElements;


public class SkillEditor : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;
    public Stats stats;

    [MenuItem("Window/UI Toolkit/SkillEditor")]
    public static void ShowExample()
    {
        SkillEditor wnd = GetWindow<SkillEditor>();
        wnd.titleContent = new GUIContent("SkillEditor");
    }

    [OnOpenAsset]
    public static bool OnOpenAsset(EntityId id)
    {
        if (EditorUtility.EntityIdToObject(id) is Stats skillAsset)
    {
        SkillEditor wnd = GetWindow<SkillEditor>();
        wnd.titleContent = new GUIContent(skillAsset.name);
        
        wnd.rootVisualElement.dataSource = skillAsset;
        return true;
    }
    return false;
        
    }

    public void CreateGUI()
    {
        VisualElement root = rootVisualElement;

        // Instantiate UXML
        VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
        root.Add(labelFromUXML);
        
       
    }
}
