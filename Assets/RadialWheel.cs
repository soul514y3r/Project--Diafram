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
            Draw(ctx, new(AngleDist*i, AngleDist*i), Data.actions[i].color);
        }
    }
    void Draw(MeshGenerationContext ctx, Vector2 angle, Color color)
    {
        var painter = ctx.painter2D;
        Vector2 coord = contentRect.size / 2;
        float outer = Mathf.Min(coord.x,coord.y);
        float inner = outer*0.4f;

        painter.fillColor = color;
        painter.BeginPath();
        painter.Arc(coord, outer,  -112.5f + angle.x, -67.5f + angle.y);
        painter.Arc(coord, inner, -67.5f + angle.x, -112.5f + angle.y, ArcDirection.CounterClockwise);
        painter.ClosePath();
        painter.Fill();

    }
}
