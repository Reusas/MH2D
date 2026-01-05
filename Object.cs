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



    public virtual void CollisionResolve(Object o)
    {
        Console.WriteLine("Collided");
    }

    public virtual void OnCollisionExit()
    {
        Console.WriteLine($"{name}:Exiting collision");
    }
    public virtual void Update()
    {
        
    }

    public virtual void Show(RenderWindow w)
    {
        transformable.Position =new Vector2f(xPos,yPos);
        w.Draw(drawable);

    }

}