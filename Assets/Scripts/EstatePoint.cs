// ESCAPE
using UnityEngine;
public class EstatePoint : MonoBehaviour,IInteractable {
    public enum Kind { Hide, Lift, AC, Line }
    public Kind kind;
    public int floor;
    public float halfWidth;
    public EstateMover actor;
    public string InteractionName=>name;
    public string InteractionAction=>kind==Kind.Hide?(actor.active==this?"离开":"躲藏"):(floor==8?"按住 S 下行":floor==1?"上行":"上行 / 按住 S 下行");
    public Vector2 InteractionPosition=>transform.position;
    public float InteractionRange=>1.25f;
    public bool IsInteractionEligible=>actor && (actor.Available||actor.active==this&&actor.Hidden);
    void OnEnable(){if(kind!=Kind.Line)InteractionManager.Register(this);}
    void OnDisable(){InteractionManager.Unregister(this);if(actor&&actor.active==this)actor.Release();}
    public bool TryInteract(){
        if(!IsInteractionEligible)return false;
        if(actor.active==this){actor.Release();return true;}
        return actor.Enter(this);
    }
    void OnTriggerStay2D(Collider2D c){
        if(kind==Kind.Line&&actor&&c.attachedRigidbody==actor.GetComponent<Rigidbody2D>())actor.Enter(this);
    }
}
