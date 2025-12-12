using SFML.Graphics;

class Object
{

    public string name;
    public float xPos;
    public float yPos;
    public float width,height;


    public virtual void CollisionResolve(Object o)
    {
        Console.WriteLine("Collided");
    }

}