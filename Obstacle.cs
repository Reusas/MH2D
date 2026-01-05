using SFML.Graphics;
using SFML.System;

class Obstacle : Object
{
    RenderWindow window;
    public BoxCollider hitBox;
    
    public Obstacle(RenderWindow _window,float _xPos, float _yPos, float _width, float _height)
    {
        name = "Obstacle";
        window = _window;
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
    }
    public override void Update()
    {
        Show(window);
    }
    public override void Show(RenderWindow w)
    {
        base.Show(w);
    }

    public override void CollisionResolve(Object o)
    {
        base.CollisionResolve(o);
    }
}