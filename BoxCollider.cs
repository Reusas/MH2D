using SFML.Graphics;
using SFML.System;
class BoxCollider
{
    Object parent;
    public float xPos,yPos;
    public float width,height;
    public float xOffset,yOffset;

    bool isColliding = false;

    Vector2f topLeft,topRight,bottomLeft,bottomRight;
    BoxCollider otherCol;
    public BoxCollider(Object _parent,float _width,float _height,float _xOffset,float _yOffset)
    {

        parent = _parent;
        width = _width;
        height = _height;
        xOffset = _xOffset;
        yOffset = _yOffset;
        
    }

    public void Show()
    {
        RectangleShape r = new RectangleShape();
        r.OutlineColor = Color.Green;
        r.OutlineThickness =2;
        r.FillColor = Color.Transparent;
        r.Size = new Vector2f(width,height);
        r.Position = new Vector2f(xPos ,yPos);
        Game.windowSingleton.Draw(r);
    }

    public void Update(float _xPos,float _yPos)
    {
        xPos = _xPos - xOffset;
        yPos = _yPos  - yOffset;

        topLeft = new Vector2f(xPos,yPos);
        topRight = new Vector2f(xPos + width,yPos);
        bottomLeft = new Vector2f(xPos,yPos + height);
        bottomRight = new Vector2f(xPos + width,yPos + height);

    }

    public void checkCollisions(BoxCollider o)
    {
        if(this.xPos + this.width > o.xPos && this.xPos < o.xPos + o.width && this.yPos + this.height > o.yPos && this.yPos < o.yPos + o.height)
        {
            this.parent.CollisionResolve(o.parent);
            isColliding = true;
            otherCol = o;
            o.parent.CollisionResolve(this.parent);
            o.isColliding = true;
            o.otherCol = this;
        }
        else
        {
            if(otherCol == o && isColliding)
            {
                otherCol.parent.OnCollisionExit();
                isColliding = false;
                otherCol.isColliding = false;
                parent.OnCollisionExit();
            }
        }

    }


}