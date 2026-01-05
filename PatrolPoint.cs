using SFML.Graphics;
using SFML.System;

class PatrolPoint : Object
{
    RenderWindow window;
    public bool Visible = false;
    public PatrolPoint(RenderWindow _window,float _xPos, float _yPos)
    {
        window = _window;
        xPos = _xPos;
        yPos = _yPos;
        // Hardcoded since this is just a marker to show patrol points for debugging
        width = 10;
        height = 10;
        RectangleShape r = new RectangleShape();
        r.FillColor = Color.Yellow;
        r.Size = new Vector2f(width,height);
        r.Position = new Vector2f(xPos,yPos);
        transformable = r;
        drawable = r;
    }

    public override void Update()
    {
        Show(window);
    }

    public override void Show(RenderWindow w)
    {
        if(Visible)
        {
            base.Show(w);
        }

    }
}