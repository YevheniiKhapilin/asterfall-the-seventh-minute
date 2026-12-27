using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Liminal.Gravity
{
    public interface IGravityField
    {
        int Priority {get;}
        bool TrySample(V position,out V acceleration);
    }
    public interface IGravityBody
    {
        V Position {get;}
        float Mass {get;}
        void SetGravity(V acceleration);
    }

    public enum Geometry { Uniform, Planet, Cylinder, Stream, Rotor, Still }
    public sealed class Volume : IGravityField
    {
        public int Priority {get;set;}
        public V centre, axis=V.up, vector;
        public float radius, strength=23, angle;
        public Geometry shape;
        public V[] knots;

        public bool TrySample(V p,out V g)
        {
            V delta=centre-p;
            g=V.zero;
            if(shape==Geometry.Stream){
                if(knots==null||knots.Length<2)return false;
                float best=radius*radius;
                for(int i=1;i<knots.Length;i++){
                    V d=knots[i]-knots[i-1];
                    if(d.sqrMagnitude<.0001f)continue;
                    float f=Mathf.Clamp01(V.Dot(p-knots[i-1],d)/d.sqrMagnitude);
                    float r=(knots[i-1]+f*d-p).sqrMagnitude;
                    if(r>best)continue;
                    best=r;g=strength*d.normalized;
                }
                return g.sqrMagnitude>0;
            }
            if(delta.sqrMagnitude>radius*radius)return false;
            switch(shape){
                case Geometry.Uniform:g=vector;break;
                case Geometry.Planet:g=delta.normalized*strength;break;
                case Geometry.Cylinder:g=V.ProjectOnPlane(delta,axis).normalized*strength;break;
                case Geometry.Rotor:g=Quaternion.AngleAxis(angle,axis)*vector;break;
            }
            return true;
        }
    }

    public sealed class FieldMap
    {
        public readonly List<IGravityField> fields=new List<IGravityField>();
        public V fallback=-V.up*23;
        public V Sample(V point)
        {
            int best=int.MinValue,n=0;
            V sum=V.zero;
            foreach(var field in fields){
                if(field.Priority<best||!field.TrySample(point,out var g))continue;
                if(field.Priority>best){sum=V.zero;best=field.Priority;n=0;}
                sum+=g;n++;
            }
            return n==0?fallback:sum/n;
        }
        public void Apply(IGravityBody b)=>b.SetGravity(Sample(b.Position));
    }
}
