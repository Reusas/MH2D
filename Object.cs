using SFML.Graphics;
using SFML.System;
using SFML.Window;

class Object
{

    public bool isVisible = false;
    public string name;
    public float xPos;
    public float yPos;
    public float width,height;

    public Transformable transformable;
    public Drawable drawable;


    public virtual void Show()
    {
        transformable.Position =new Vector2f(xPos,yPos);
        Game.windowSingleton.Draw(drawable);

    }
    public virtual void CollisionResolve(Object o)
    {
        
    }

    public virtual void OnCollisionExit()
    {
        
    }
    public virtual void Update()
    {
        
    }



}