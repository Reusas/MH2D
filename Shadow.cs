using SFML.Graphics;
using SFML.System;

class Shadow : Object
{
    public BoxCollider hitBox;
    RenderWindow window;

    public Player player;

    bool isInShadow = false;

    public Shadow(RenderWindow _window,float _xPos,float _yPos,float radius)
    {
        name = "Shadow";
        xPos = _xPos;
        yPos = _yPos;
        // Using radius for the box collider a bit ghetto but will work
        width = radius *1.25f;
        height = radius *1.25f;
        window = _window;
        CircleShape shadow = new CircleShape();
        shadow.Position = new Vector2f(xPos,yPos);
        shadow.Radius = radius;
        shadow.FillColor = new Color(0,0,0,50);

        drawable = shadow;
        transformable = shadow;
        hitBox = new BoxCollider(this,width,height,-50,-30);
        hitBox.Update(xPos,yPos);
        
        
    }

    public override void Show(RenderWindow w)
    {
        base.Show(w);
        //hitBox.Show(w);
    }

    public override void Update()
    {
        Show(window);
        base.Update();
    }

    public override void CollisionResolve(Object o)
    {
        if(o.name == "Player" && !player.isSeen)
        {
            
            player.isVisible = false;
            player.setInShadow();
        }
    }

    public override void OnCollisionExit()
    {
        player.isVisible = true;
        player.setOutShadow();
        
    }
}