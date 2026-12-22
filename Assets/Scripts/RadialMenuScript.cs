
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[NoAutoStaticsCleanup]
public class RadialMenuScript : MonoBehaviour
{
    public static bool RadialIsOpen {get; set;}
    InputAction RadialOpenAction;
    InputAction RadialCloseAction;
    public ScriptableObject RadialObject;
    public float Deadzone;
    PanelRenderer renderer;
    RadialWheel radial;
    public RadialActions[] events;
    void Awake()
    {
        RadialOpenAction = InputSystem.actions.FindAction("Open Radial");
        RadialCloseAction = InputSystem.actions.FindAction("Close Radial");
        renderer = GameObject.Find("RadialMenu").GetComponent<PanelRenderer>();
        RadialIsOpen = false;
    }
    void OnEnable()
    {
        RadialOpenAction.performed += UpdateRadial;
        RadialCloseAction.performed += CloseRadial;
        renderer.RegisterUIReloadCallback(OnUI);
    }
    void OnDisable()
    {
        RadialOpenAction.performed -= UpdateRadial;
        RadialCloseAction.performed -= CloseRadial;
        renderer.UnregisterUIReloadCallback(OnUI);
    }

    void CloseRadial(InputAction.CallbackContext context)
    {
        if(radial == null) return;

        if(radial.style.display != DisplayStyle.None)
        {
            Vector2 screenpos = Pointer.current.position.ReadValue();
            screenpos.y = Screen.height - screenpos.y;
            Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(radial.panel, screenpos);
            Vector2 pos = radial.WorldToLocal(panelPos) - radial.contentRect.center;
            if(pos.magnitude < Deadzone)
            {
            radial.style.display = DisplayStyle.None;
            radial.SetEnabled(false);
            RadialIsOpen = false;
            return; 
            } 
            
            int count = radial.Data.actions.Count;
            float angle = Mathf.Atan2(pos.x, -pos.y) * Mathf.Rad2Deg;
            angle = Mathf.Repeat(angle, 360);
            float step = 360f / count;
            int indx = Mathf.FloorToInt((angle + step / 2f) / step) % count;
            Debug.Log(indx);
            
            radial.style.display = DisplayStyle.None;
            radial.SetEnabled(false);
            events[indx].action.Invoke();
            RadialIsOpen = false;
        }
    }

    void UpdateRadial(InputAction.CallbackContext context)
    {
        if(radial == null) return;

        
        if(radial.style.display != DisplayStyle.Flex)
        {
            radial.Data.actions.Clear();
            radial.Data.actions.AddRange(events);
            
            RadialIsOpen = true;
            Vector2 screenpos = Pointer.current.position.ReadValue();
            screenpos.y = Screen.height - screenpos.y;
            Vector2 pos = RuntimePanelUtils.ScreenToPanel(radial.panel, screenpos);
            pos = radial.parent.WorldToLocal(pos);
            radial.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
            radial.style.left = pos.x;
            radial.style.top = pos.y;
            radial.style.display = DisplayStyle.Flex;
            radial.SetEnabled(true);
        }
        radial.MarkDirtyRepaint();
        Debug.Log("Updated");
    }
    void OnUI(PanelRenderer panelRenderer, VisualElement root, int version)
    {
        radial = root.Q<RadialWheel>("Radial");
        radial.Data = (RadialMenuData)RadialObject;
    }
    void Update()
    {
        if(RadialIsOpen)
        {
            Vector2 screenpos = Pointer.current.position.ReadValue();
            screenpos.y = Screen.height - screenpos.y;
            Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(radial.panel, screenpos);
            Vector2 pos = radial.WorldToLocal(panelPos) - radial.contentRect.center;
            if(pos.magnitude < Deadzone)
            {
            radial.indx = null;
            radial.MarkDirtyRepaint();
            return;  
            } 
            
            int count = radial.Data.actions.Count;
            float angle = Mathf.Atan2(pos.x, -pos.y) * Mathf.Rad2Deg;
            angle = Mathf.Repeat(angle, 360);
            float step = 360f / count;
            int indx = Mathf.FloorToInt((angle + step / 2f) / step) % count;

            radial.indx = indx;
            radial.MarkDirtyRepaint();
        }
    }
}
