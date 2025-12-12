using SFML.Graphics;
using SFML.System;
class BoxCollider
{
    Object parent;
    public float xPos,yPos;
    public float width,height;
    public float xOffset,yOffset;
    public BoxCollider(Object _parent,float _width,float _height,float _xOffset,float _yOffset)
    {

        parent = _parent;
        width = _width;
        height = _height;
        xOffset = _xOffset;
        yOffset = _yOffset;
    }

    public void Show(RenderWindow window)
    {
        RectangleShape r = new RectangleShape();
        r.OutlineColor = Color.Green;
        r.OutlineThickness =2;
        r.FillColor = Color.Transparent;
        r.Size = new Vector2f(width,height);
        r.Position = new Vector2f(xPos ,yPos);
        window.Draw(r);
    }

    public void Update(float _xPos,float _yPos)
    {
        xPos = _xPos - xOffset;
        yPos = _yPos  - yOffset;
    }

    public void checkCollisions(BoxCollider o)
    {
        if(this.xPos + this.width > o.xPos && this.xPos < o.xPos + o.width && this.yPos + this.height > o.yPos && this.yPos < o.yPos + o.height)
        {
            Console.WriteLine($"{this.xPos} + {this.width} > {o.xPos}");
            this.parent.CollisionResolve(o.parent);
            o.parent.CollisionResolve(this.parent);
        }
    }


}