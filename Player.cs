using System.Numerics;
using System.Runtime.CompilerServices;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

class Player : Object
{
    Vector2f direction;
    float prevXpos;
    float prevYpos;
    public BoxCollider hitBox;
    private bool isSprinting = false;
    private int moveSpeed =1;
    private int walkSpeed =2;
    private int sprintSpeed =6;
    public float noiseRadius =0;
    public float sprintNoiseRadius = 200;
    public float hitNoiseRadius = 600;
    public bool makingNoise = false;

    private RenderWindow window;

    Texture playerTexture;
    public Sprite playerSprite;

    View gameView;
    float hitCoolDown =1;
    float currentTime;
    float timeWhenToReset;
    bool canHit = true;
    public bool isSeen = false;

    Clock clock;
    public Enemy enemyToExecute;


    bool mousePress= false;
    public Player(RenderWindow Window)
    {
        clock = new Clock();
        direction = new Vector2f(0,0);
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

        transformable = playerSprite;
        drawable = playerSprite;
    }
    public override void Show(RenderWindow w)
    {
        base.Show(w);
       // hitBox.Show(w);
    }

    public override void Update()
    {
        
        Move();
        Show(window);
        CameraFollow();

        
        if(Mouse.IsButtonPressed(Mouse.Button.Left) && mousePress == false)
        {
            
            mousePress = true;
            Hit();
            

            
        }
        else if (!Mouse.IsButtonPressed(Mouse.Button.Left))
        {
            
            mousePress = false;
        }
        if(enemyToExecute!=null)
        {
            
            if(mousePress && enemyToExecute.canExecute)
            {
                enemyToExecute.Execute();
            }
        }
    }


    
    public void CameraFollow()
    {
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
            if(direction.X !=0|| direction.Y !=0)
            {
            CircleShape shape = new CircleShape(sprintNoiseRadius);
            shape.Position = new Vector2f(xPos -200,yPos - 200);
            shape.FillColor = Color.Blue;
            window.Draw(shape);
            noiseRadius = sprintNoiseRadius;
            }
            else
            {
                
                noiseRadius = 0;
            }
        }
        else
        {
            isSprinting = false;
            moveSpeed = walkSpeed;
            noiseRadius = 0;
        }
        if(Keyboard.IsKeyPressed(Keyboard.Key.A))
        {
            direction.X = -1;
        }

        else if(Keyboard.IsKeyPressed(Keyboard.Key.D))
        {
            direction.X = 1;
                    
        }
        else
        {
            direction.X=0;
        }
        if(Keyboard.IsKeyPressed(Keyboard.Key.W))
        {
            direction.Y = -1;
        }

        else if(Keyboard.IsKeyPressed(Keyboard.Key.S))
        {
            direction.Y = 1;
        }
        else
        {
            direction.Y=0;
        }
        
        if(direction.X !=0|| direction.Y !=0){
        float magn = MathF.Sqrt(direction.X * direction.X + direction.Y * direction.Y);
        
        direction.X = direction.X/magn;
        direction.Y = direction.Y/magn;
        xPos += direction.X * moveSpeed;
        yPos += direction.Y * moveSpeed;

        }
        
        // Rotation to mouse

        Vector2f mousePosP = (Vector2f)Mouse.GetPosition(window);
        
        Vector2f mousePos = window.MapPixelToCoords((Vector2i)mousePosP);
        Vector2f dir = mousePos - new Vector2f(xPos,yPos);


        float newRotation = MathF.Atan2(dir.Y,dir.X) * 180f / MathF.PI;
        playerSprite.Rotation = newRotation;
        hitBox.Update(xPos,yPos);



    }


    public override void CollisionResolve(Object o)
    {

        if(o.name =="Obstacle")
        {
        
            xPos = prevXpos;
            yPos = prevYpos;
        }
    }

    void Hit()
    {
        if(canHit)
        {
            currentTime = clock.ElapsedTime.AsSeconds();
            timeWhenToReset = currentTime += hitCoolDown;
            canHit = false;
            noiseRadius = hitNoiseRadius;

            //
            CircleShape shape = new CircleShape(hitNoiseRadius);
            shape.Position = new Vector2f(xPos - 600,yPos - 600);
            shape.FillColor = Color.Blue;
            window.Draw(shape);
            
        }

        else
        {
            if(clock.ElapsedTime.AsSeconds() > timeWhenToReset)
            {
                canHit = true;
                noiseRadius =0;
            }
        }

    }
    // Make player darker in shadow
    public void setInShadow()
    {
        playerSprite.Color = new Color(255,255,255,50);
    }

    public void setOutShadow()
    {
        playerSprite.Color = new Color(255,255,255,255);
    }
}