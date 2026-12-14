// ESCAPE
using UnityEngine;
using System.Collections.Generic;

// Optional adapter. Ordinary walking and stair physics retain ownership until entry.
public class EstateMover : MonoBehaviour {
    public EstatePoint active {get;private set;}
    public bool Hidden => active && active.kind==EstatePoint.Kind.Hide;
    public bool Riding => active && active.kind==EstatePoint.Kind.Line;
    Rigidbody2D body;
    PlayerController walk;
    PlayerHealth health;
    GrayboxTraversal stairs;
    readonly List<Behaviour> paused=new List<Behaviour>();
    float gravity,speed,unlock;
    RigidbodyConstraints2D savedConstraints;
    float slideInput;
    Vector2 target;
    public bool Available => isActiveAndEnabled && !active && walk && walk.enabled && !stairs.OnStairs && !health.IsDown && !health.IsDead;
    void Awake(){
        body=GetComponent<Rigidbody2D>();walk=GetComponent<PlayerController>();
        health=GetComponent<PlayerHealth>();stairs=GetComponent<GrayboxTraversal>();
    }
    void Pause(Behaviour b){if(b&&b.enabled){paused.Add(b);b.enabled=false;}}
    public bool Enter(EstatePoint p){
        return Enter(p,Input.GetKey(KeyCode.S));
    }
    public bool Enter(EstatePoint p,bool down){
        if(!p || p.actor!=this || !p.isActiveAndEnabled)return false;
        if(!Available || Time.time<unlock)return false;
        Vector2 pos=p.transform.position;
        if(p.kind==EstatePoint.Kind.Line){
            if(Mathf.Abs(body.position.y-pos.y)>.95f || Mathf.Abs(body.position.x-pos.x)>p.halfWidth+.5f)return false;
            speed=body.velocity.x;
        }else{
            if(Vector2.Distance(pos,body.position)>p.InteractionRange||Mathf.Abs(body.velocity.y)>.2f)return false;
            if(p.kind!=EstatePoint.Kind.Hide){
                int step=down?-1:1;
                if(p.floor+step<1||p.floor+step>8)return false;
                target=pos+Vector2.up*(6*step);
            }
        }
        active=p;gravity=body.gravityScale;body.gravityScale=0;body.velocity=Vector2.zero;
        Pause(walk);Pause(GetComponent<PlayerAttack>());Pause(GetComponent<Lighter>());
        savedConstraints=body.constraints;
        if(Hidden)body.constraints|=RigidbodyConstraints2D.FreezePositionX;
        else GetComponent<Collider2D>().isTrigger=true;
        Debug.Log("[Estate] Enter "+p.name);
        return true;
    }
    public void Release(bool jump=false){
        if(!active)return;
        body.constraints=savedConstraints;
        GetComponent<Collider2D>().isTrigger=false;body.gravityScale=gravity;
        body.velocity=jump?new Vector2(speed,walk.jumpForce):Vector2.zero;
        foreach(var b in paused)if(b&&!health.IsDown&&!health.IsDead)b.enabled=true;
        paused.Clear();Debug.Log("[Estate] Leave "+active.name+" jump="+jump);
        active=null;unlock=Time.time+.35f;
    }
    void OnDisable(){Release();}
    void Update(){
        if(!active)return;
        if(health.IsDown||health.IsDead){Release();return;}
        if(Riding){
            slideInput=Input.GetAxisRaw("Horizontal");
            if(PlayerController.JumpPressed)Release(true);
        }
    }
    void FixedUpdate(){
        if(!stairs.OnStairs)stairs.SyncDeck(Mathf.Round((body.position.y-.77f)/6)*6);
        if(!active||Hidden)return;
        if(Riding){
            Slide(slideInput);
        }else{
            body.position=Vector2.MoveTowards(body.position,target,5*Time.fixedDeltaTime);
            if(Vector2.Distance(body.position,target)<.001f)Release();
        }
    }
    void Slide(float input){
            speed=Mathf.MoveTowards(speed,input*9,Time.fixedDeltaTime*14);
            Vector2 mid=active.transform.position;
            float x=body.position.x+speed*Time.fixedDeltaTime;
            body.position=new Vector2(x,mid.y-.65f);
            if(Mathf.Abs(x-mid.x)>=active.halfWidth)Release();
    }
}
