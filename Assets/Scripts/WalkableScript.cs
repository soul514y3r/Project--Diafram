using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public enum MoveTypeEnum
{
    Ground,
    Swim,
    Flight,
    Teleport
};


public class WalkableScript : MonoBehaviour
{ 
    [Header("Options")]
    public float WalkTime;
    public float sprintTime;
    [Header("Debug")]
    public Tilemap tilemap;
    public Tilemap Playermap;
    public Vector3Int PlayerPos;
    public GameObject Player;
    List<Vector2Int> path = new List<Vector2Int>();
    Vector3Int cellPos = new Vector3Int(99999,99999,0);
    Coroutine walking;
    Coroutine Smoothing;
    InputAction ClickAction;
    Func<Vector2Int, bool> Walkable;
    public Stats stats;
    
    void Awake()
    {
        if(tilemap == null)
        {
            try {tilemap = GameObject.Find("Tilemap").GetComponent<Tilemap>();}
            catch {Debug.LogError("No Tilemap for the pathfinding named Tilemap");}
        }
        

        if(Playermap == null)
        {
            try {Playermap = GameObject.Find("PlayerMap").GetComponent<Tilemap>();}
            catch{Debug.LogError("No Tilemap for the Player named PlayerMap");}
            
        }
        
        

        ClickAction = InputSystem.actions.FindAction("ClickToMove", true);
        Walkable = new(p => tilemap.GetTile<WalkableTile>(new Vector3Int(p.x, p.y, 0)) != null);
    }
    void OnEnable()
    {
        ClickAction.performed += PointerDown;
    }

    void OnDisable()
    {
        ClickAction.performed -= PointerDown;
    }

    void PointerDown(InputAction.CallbackContext context)
    {
        if(RadialMenuScript.RadialIsOpen) return;
        if(AssignPerkScript.isOpen) return;

        Vector2 screenPos = Pointer.current.position.ReadValue();
        Vector3 screenPosWithDepth = new(screenPos.x, screenPos.y, -Camera.main.transform.position.z);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPosWithDepth);
        worldPos.z = 0f;
        Checkwalkable(worldPos);
        
    }

    void Checkwalkable(Vector3 worldPos)
    {
        Vector3Int NewCellPos = tilemap.WorldToCell(worldPos);
        
        
        if(NewCellPos == cellPos)
        {
            if(walking != null) {StopCoroutine(walking); StopCoroutine(Smoothing); Debug.Log("Started Sprinting");}
            path = AStarScript.FindPath(new Vector2Int(PlayerPos.x, PlayerPos.y),new Vector2Int(cellPos.x, cellPos.y), Walkable,tile => 1);
            if(path == null){Debug.Log("No Path"); return;}
            walking = StartCoroutine(Walk(path, sprintTime));
        }
        else
        {
            cellPos = NewCellPos;
            WalkableTile tile = tilemap.GetTile<WalkableTile>(cellPos);
        if (tile == null) Debug.Log("Hit nothing");

        // 3. Identify by reference or asset name
        if (tile != null)
        {
            Debug.Log("Hit Walkable!");
            
            path = AStarScript.FindPath(new Vector2Int(PlayerPos.x, PlayerPos.y),new Vector2Int(cellPos.x, cellPos.y), Walkable,p => 1);
            if(path == null){Debug.Log("No Path"); return;}
            if(walking != null) {StopCoroutine(walking); StopCoroutine(Smoothing); Debug.Log("Stopped Coroutine");}
            walking = StartCoroutine(Walk(path, WalkTime));
        } 
        }
        
        

    }
    IEnumerator Walk(List<Vector2Int> positions, float WaitTime)
    {
        Vector2Int pos;
        Vector3 toWorldPos;
        for(int i = 1; i < positions.Count; i++)
        {
            pos = positions[i];
            toWorldPos = Playermap.GetCellCenterWorld(new(pos.x,pos.y,0));
            PlayerPos = new Vector3Int(pos.x,pos.y,0);
            yield return Smoothing = StartCoroutine(SmoothWalk(Player.transform.position, toWorldPos, WaitTime));
        }
        walking = null;
    }
    IEnumerator SmoothWalk(Vector3 a, Vector3 b, float duration)
    {
        Vector3 c = (a + b) / 2 + Vector3.left * 0.1f;
        float elapsed = 0;
    while (elapsed < duration)
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        Player.transform.position = Bezier(a, c, b, t);
        yield return null;
    }
    if(Walkable((Vector2Int)Playermap.WorldToCell(b)))
    Player.transform.position = b;
    }
    static Vector3 Bezier(Vector3 a, Vector3 c, Vector3 b, float t)
    {
    Vector3 ac = Vector3.Lerp(a, c, t);
    Vector3 cb = Vector3.Lerp(c, b, t);
    return Vector3.Lerp(ac, cb, t);
    }

    [ContextMenu("AddShooting10")]
    void AddShooting10()
    {
        stats.skills.Shooting += 10;
    }
    [ContextMenu("AddLuck5")]
    void AddLuck5()
    {
        stats.skills.Luck += 5;
    }
}
