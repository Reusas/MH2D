using SFML.Graphics;
using SFML.System;

class Shadow : Object
{
    public BoxCollider hitBox;

    public Player player;

    

    public Shadow(float _xPos,float _yPos,float radius)
    {
        name = "Shadow";
        xPos = _xPos;
        yPos = _yPos;
        // Using radius for the box collider a bit ghetto but will work
        width = radius *1.25f;
        height = radius *1.25f;
        CircleShape shadow = new CircleShape();
        shadow.Position = new Vector2f(xPos,yPos);
        shadow.Radius = radius;
        shadow.FillColor = new Color(0,0,0,50);

        drawable = shadow;
        transformable = shadow;
        hitBox = new BoxCollider(this,width,height,-50,-30);
        hitBox.Update(xPos,yPos);

        Game.gameColliders.Add(hitBox);
        
        
    }

    public override void Show()
    {
        base.Show();
        //hitBox.Show(w);
    }

    public override void Update()
    {
        Show();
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