using SFML.Graphics;
using SFML.System;

class UI
{
    float width, height;

    public float healthBarW,healthBarH;
    public static UI UISingleton;

    Bar healthBar;
    Color healthBarColor = Color.Green;
    Color barBGColor = new Color(69,69,69,255);

    Bar staminaBar;
    Color staminaBarColor = Color.Yellow;

    public UI(float _width,float _height)
    {
    
       width = _width;
       height = _height;
       healthBar = new Bar(width,height,Game.windowSingleton.Size.X-300,Game.windowSingleton.Size.Y-100,barBGColor,healthBarColor);
       staminaBar = new Bar(width,height,Game.windowSingleton.Size.X-200,Game.windowSingleton.Size.Y-100,barBGColor,staminaBarColor);
       UISingleton = this;
    }

    public void Draw()
    {
       healthBar.Draw();
       staminaBar.Draw();
    }

    public void UpdateHealthBar(float maxV,float currentV)
    {
        healthBar.Update(maxV,currentV);
    }

    public void UpdateStaminaBar(float maxV,float currentV)
    {
        staminaBar.Update(maxV,currentV);
    }



    
}