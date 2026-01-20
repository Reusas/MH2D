using SFML.Graphics;
using SFML.System;

class Obstacle : Object
{

    public BoxCollider hitBox;
    
    public Obstacle(float _xPos, float _yPos, float _width, float _height)
    {
        name = "Obstacle";
        xPos = _xPos;
        yPos = _yPos;
        width =_width;
        height = _height;
        RectangleShape r = new RectangleShape();
        r.FillColor = Color.Black;
        r.Size = new Vector2f(width,height);
        r.Position = new Vector2f(xPos,yPos);

        transformable = r;
        drawable = r;

        hitBox = new BoxCollider(this,width,height,0,0);
        hitBox.Update(xPos,yPos);

        Game.gameColliders.Add(hitBox);
    }
    public override void Update()
    {
        Show();
    }
    public override void CollisionResolve(Object o)
    {
        base.CollisionResolve(o);
    }
}