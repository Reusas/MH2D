using SFML.Graphics;
using SFML.System;
class Bar
{
    float width, height,xPos,yPos;
    float startingHeight;


    RectangleShape barBG;
    RectangleShape bar; 

    Color barColor;
    Color bGColor;

    public Bar(float _width,float _height,float _xPos,float _yPos, Color _bgColor,Color _barColor)
    {
       width = _width;
       // - to decrease from the top instead of from the bottom
       height = -_height;
       startingHeight = height;
       xPos =_xPos;
       yPos = _yPos;

       barColor = _barColor;
       bGColor = _bgColor;

       barBG = new RectangleShape();
       barBG.Position = new Vector2f(xPos,yPos);
       barBG.Size = new Vector2f(width,-height);
       barBG.FillColor = bGColor;

       bar = new RectangleShape();
       bar.Position = new Vector2f(xPos,yPos);
       bar.Size = new Vector2f(width,-height);
       bar.FillColor = barColor;
       
    }

    public void Draw()
    {
        Game.windowSingleton.Draw(barBG);
        Game.windowSingleton.Draw(bar);
    }

    public void Update(float maxValue,float currentValue)
    {
        
        
        float barValue = startingHeight / maxValue * currentValue;
        
        height = barValue;
        bar.Size = new Vector2f(width,-height);
    }
}