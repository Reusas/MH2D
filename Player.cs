using System.Numerics;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

class Player : Object
{
        float prevXpos;
        float prevYpos;
    public BoxCollider hitBox;
    private bool isSprinting = false;
    private int moveSpeed =1;
    private int walkSpeed =2;
    private int sprintSpeed =6;

    private RenderWindow window;

    Texture playerTexture;
    Sprite playerSprite;

    View gameView;
    public Player(RenderWindow Window)
    {
        name = "Player";
        window = Window;
        gameView= window.GetView();
        xPos = window.Size.X / 2;
        yPos = window.Size.Y / 2;
        playerTexture = new Texture("Sprites/Player.png");
        playerSprite = new Sprite(playerTexture);
        playerSprite.Scale= new Vector2f(.5f,.5f);
        playerSprite.Origin = new Vector2f(playerSprite.TextureRect.Width/2,playerSprite.TextureRect.Height/2);

        hitBox = new BoxCollider(this,100,100,50,50);
    }

    public void Show()
    {

        playerSprite.Position = new Vector2f(xPos,yPos);
        
        
        
        window.Draw(playerSprite);
        //hitBox.Show(window);

        //Update camera
        gameView.Center = new Vector2f(xPos,yPos);
        window.SetView(gameView);


    }
    public void Move()
    {
        prevXpos = xPos;
        prevYpos = yPos;

        // walking
        if(Keyboard.IsKeyPressed(Keyboard.Key.LShift))
        {
            isSprinting = true;
            moveSpeed = sprintSpeed;
        }
        else
        {
            isSprinting = false;
            moveSpeed = walkSpeed;
        }
        if(Keyboard.IsKeyPressed(Keyboard.Key.A))
        {
            xPos -=moveSpeed;
        }
        if(Keyboard.IsKeyPressed(Keyboard.Key.D))
        {
            xPos +=moveSpeed;
                    
        }
        if(Keyboard.IsKeyPressed(Keyboard.Key.W))
        {
            yPos -=moveSpeed;
        }
        if(Keyboard.IsKeyPressed(Keyboard.Key.S))
        {
            yPos +=moveSpeed;
        }

        Console.WriteLine($"{prevXpos}:{xPos}");

        // Rotation to mouse

        Vector2f mousePosP = (Vector2f)Mouse.GetPosition(window);
        
        Vector2f mousePos = window.MapPixelToCoords((Vector2i)mousePosP);
        Vector2f dir = mousePos - new Vector2f(xPos,yPos);

        // Move camera


        float newRotation = MathF.Atan2(dir.Y,dir.X) * 180f / MathF.PI;
        playerSprite.Rotation = newRotation;
                hitBox.Update(xPos,yPos);


    }


    public override void CollisionResolve(Object o)
    {
        Console.WriteLine($"Player collided with{o}");

        if(o.name =="Obstacle")
        {
        
            Console.WriteLine($"{o.xPos}, {o.yPos}");
            xPos = prevXpos;
            yPos = prevYpos;
            Console.WriteLine($"Collision at {xPos}:{yPos} going back to {prevXpos}:{prevYpos}");
        }
    }
}