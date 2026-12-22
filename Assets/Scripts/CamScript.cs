using System.Collections;
using UnityEngine;

public class CamScript : MonoBehaviour
{
    GameObject Player;
    public int[] posx;
    public int[] posy;
    public Vector2Int currentcell;
    bool iscam;
    void Awake()
    {
        iscam = false;
        Player = GameObject.Find("Player");
    }
    public void SendToConsole(string str)
    {
        Debug.Log(str);
    }
    
    public void ToPos(Vector3 NewPos)
    {
        Vector3 pos = Camera.main.transform.position;
        StartCoroutine(Smooth(pos, NewPos, 1));

        
    }
    IEnumerator Smooth(Vector3 a, Vector3 b, float duration)
    {
        for(float i = 0; i < duration; i+= Time.deltaTime)
        {
            float D;
            if(i/duration < 0.5f)
            D = 0.5f*Mathf.Pow(2,20*i/duration-10);
            else
            D = 1f - 0.5f * Mathf.Pow(2, -20*i/duration + 10);

            Camera.main.transform.position = Vector3.Lerp(a, b, D);
            yield return new WaitForEndOfFrame();
        }
        iscam = false;
        
    }
    void Update()
    {
        if(iscam != true)
        StartCoroutine(setcam());
    }
    IEnumerator setcam()
    {
        iscam = true;
        Vector2 insidePos = Camera.main.WorldToViewportPoint(Player.transform.position);
        if(insidePos.x<0.9f&&insidePos.y<0.9f&&insidePos.x>0.1f&&insidePos.y>0.1f)
        {
            iscam = false;
            yield break;
        }

        if(insidePos.x < 0.1f)
        {
            //left
            if(currentcell.x != 0)
            currentcell.x -= 1;
            
        }
        else if(insidePos.x > 0.9f)
        {
            //right
            currentcell.x += 1;
        }
        if(insidePos.y < 0.1f)
        {
            //bottom
            if(currentcell.y != 0)
            currentcell.y -= 1;
        }
        else if(insidePos.y > 0.9f)
        {
            //top
            currentcell.y += 1;
        }
        

        Vector3 center = new(posx[currentcell.x],posy[currentcell.y],-10);
        ToPos(center);
        yield return null;

    }

    

}

public static class Terminal
{
    public static void SendToConsole(string str)
    {
        Debug.Log(str);
    }
}
