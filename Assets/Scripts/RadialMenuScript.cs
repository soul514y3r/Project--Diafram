
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;



[NoAutoStaticsCleanup]
public class RadialMenuScript : MonoBehaviour
{
    public static bool RadialIsOpen {get; set;}
    public float Deadzone;
    HighlightTile highlightTile;
    public Sprite HighlightSprite;
    [Header("Actions")]public RadialActions[] events;
    InputAction RadialOpenAction;
    InputAction RadialCloseAction;
    InputAction PointerDownAction;
    RadialMenuData RadialObject;
    Animator anim;
    PanelRenderer renderer;
    RadialWheel radial;
    Tilemap HighlightMap;
    Vector3Int lastCellPos;

    void Awake()
    {
        RadialObject = ScriptableObject.CreateInstance<RadialMenuData>();
        RadialOpenAction = InputSystem.actions.FindAction("Open Radial");
        RadialCloseAction = InputSystem.actions.FindAction("Close Radial");
        PointerDownAction = InputSystem.actions.FindAction("PointerDown");
        renderer = GameObject.Find("RadialMenu").GetComponent<PanelRenderer>();
        HighlightMap = GameObject.Find("Highlight").GetComponent<Tilemap>();
        highlightTile = ScriptableObject.CreateInstance<HighlightTile>();
        anim = gameObject.GetComponent<Animator>();
        RadialIsOpen = false;
    }
    void OnEnable()
    {
        RadialOpenAction.performed += UpdateRadial;
        RadialCloseAction.performed += CloseRadial;
        PointerDownAction.performed += Pulse;
        renderer.RegisterUIReloadCallback(OnUI);
    }
    void OnDisable()
    {
        RadialOpenAction.performed -= UpdateRadial;
        RadialCloseAction.performed -= CloseRadial;
        PointerDownAction.performed -= Pulse;
        renderer.UnregisterUIReloadCallback(OnUI);
    }
    void Pulse(InputAction.CallbackContext context)
    {
        anim.SetTrigger("Pulse");
    }


    void CloseRadial(InputAction.CallbackContext context)
    {
        if(RadialIsOpen != true) return;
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
        if(AssignPerkScript.isOpen) return;


        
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
        radial.Data = RadialObject;
        radial.SetEnabled(false);
    }
    void Update()
    {
        if(AssignPerkScript.isOpen) return;
        ShowHighlight();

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
    void ShowHighlight()
    {
        Vector2 screenpos;
        Vector3Int cellpos;

        if(RadialIsOpen)
        {
            cellpos = lastCellPos;
        }
        else
        {
        screenpos = Pointer.current.position.ReadValue();
        
        cellpos = HighlightMap.WorldToCell(Camera.main.ScreenToWorldPoint(screenpos));
        cellpos.x -= 5;
        cellpos.y -= 5;
        cellpos.z = 0;
        }
        
        
        
        
        if(lastCellPos == cellpos)
        {
            
            highlightTile.sprite = HighlightSprite;
            HighlightMap.ClearAllTiles();
            HighlightMap.SetTile(cellpos, highlightTile);
        }
        else
        {
            if(GameObject.Find("Tilemap").GetComponent<Tilemap>().GetTile<WalkableTile>(cellpos) != null)
            {
                
                highlightTile.sprite = HighlightSprite;
                HighlightMap.ClearAllTiles();
                HighlightMap.SetTile(cellpos, highlightTile);
                lastCellPos = cellpos;
                
            }
            else {highlightTile.sprite = HighlightSprite; HighlightMap.ClearAllTiles();}
            
        }
        
        
        
    }
}
