using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[Serializable]
public struct RadialActions
{
    public UnityEvent action;
    public Color color;
    public Sprite sprite;
}

[CreateAssetMenu(menuName = "UI/Radial Menu Data")]
public class RadialMenuData : ScriptableObject
{
    public List<RadialActions> actions = new List<RadialActions>();

}

[UxmlElement]
public partial class RadialWheel : VisualElement
{
    [UxmlAttribute, CreateProperty]
    public RadialMenuData Data;
    public int? indx;
    public Rect spriteRect = new Rect(20, 20, 35, 35);
    
    [UxmlAttribute, CreateProperty]
    public Sprite targetSprite;
    
    
    public RadialWheel()
    {
        generateVisualContent += DrawWedges;
    }
    void DrawWedges(MeshGenerationContext ctx)
    {
        int wedgeCount = Data.actions.Count();
        float AngleDist = 360/wedgeCount;
        for(int i = 0; i < wedgeCount; i++)
        {
            if(indx == null)
            {
            Draw(ctx, new(AngleDist*i, AngleDist*i), Data.actions[i].color, 1, Data.actions[i].sprite);
            }
            else if(i == indx)
            {
                Draw(ctx, new(AngleDist*i, AngleDist*i), Data.actions[i].color, 1.1f, Data.actions[i].sprite);
            }
            else
            Draw(ctx, new(AngleDist*i, AngleDist*i), Data.actions[i].color, 1, Data.actions[i].sprite);
            
        }
    }
    void Draw(MeshGenerationContext ctx, Vector2 angle, Color color, float Size, Sprite sprite)
    {
        var painter = ctx.painter2D;
        Vector2 coord = contentRect.size / 2;
        float outer = Mathf.Min(coord.x,coord.y)*Size;
        float inner = outer*0.4f;

        painter.fillColor = color;
        painter.BeginPath();
        painter.Arc(coord, outer,  -112.5f + angle.x - (Size-1)*50, -67.5f + angle.y + (Size-1)*50);
        painter.Arc(coord, inner, -67.5f + angle.x - (Size-1)*20, -112.5f + angle.y - (Size-1)*20, ArcDirection.CounterClockwise);
        painter.ClosePath();
        painter.Fill();
        painter.strokeColor = new(color.r - 0.7f,color.g-0.7f,color.b-0.7f); 
        painter.lineWidth = Mathf.Pow(Size,10);            
        painter.lineJoin = LineJoin.Round; 
        painter.Stroke();
        float midAngle = -90f + (angle.x + angle.y) * 0.5f;
        float radians = midAngle * Mathf.Deg2Rad;
        float midRadius = (inner + outer) * 0.5f *Size;
        Vector2 offset = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * midRadius;
        Rect offsetRect = new Rect(coord + offset - (spriteRect.size / 2f), spriteRect.size);
        DrawSprite(ctx, sprite, offsetRect, Color.white);

    }

    void DrawSprite(MeshGenerationContext mgc, Sprite sprite, Rect targetRect, Color tint)
    {
        Texture2D tex = sprite.texture;
        Rect texRect = sprite.textureRect;

        // Calculate normalized UV coordinates for the sprite inside its texture/atlas
        float uMin = texRect.xMin / tex.width;
        float uMax = texRect.xMax / tex.width;
        float vMin = texRect.yMin / tex.height;
        float vMax = texRect.yMax / tex.height;

        var vertices = new Vertex[4];
        var indices = new ushort[] { 0, 1, 2, 2, 3, 0 };

        // UI Toolkit Y-axis goes top-to-bottom, while Texture UV Y-axis goes bottom-to-top
        vertices[0] = new Vertex
        {
            position = new Vector3(targetRect.xMin, targetRect.yMax, Vertex.nearZ),
            tint = tint,
            uv = new Vector2(uMin, vMin)
        };
        vertices[1] = new Vertex
        {
            position = new Vector3(targetRect.xMin, targetRect.yMin, Vertex.nearZ),
            tint = tint,
            uv = new Vector2(uMin, vMax)
        };
        vertices[2] = new Vertex
        {
            position = new Vector3(targetRect.xMax, targetRect.yMin, Vertex.nearZ),
            tint = tint,
            uv = new Vector2(uMax, vMax)
        };
        vertices[3] = new Vertex
        {
            position = new Vector3(targetRect.xMax, targetRect.yMax, Vertex.nearZ),
            tint = tint,
            uv = new Vector2(uMax, vMin)
        };

        MeshWriteData mwd = mgc.Allocate(vertices.Length, indices.Length, tex);
        mwd.SetAllVertices(vertices);
        mwd.SetAllIndices(indices);
    }
}
