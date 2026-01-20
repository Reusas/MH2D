using System.Drawing;

using SFML.Graphics;
using SFML.System;
class Enemy : Object
{   
    Clock clock;
    public enum States
    {
        Patrol,
        Turn,
        PatrolWait,
        Chase
    }

    float executableRange = 20000;
    float patrolWaitTimer =5;
    float currentTime;
    float timeWhenToReset;
    States state;
     float prevXpos;
    float prevYpos;
    RenderWindow window;
    Texture playerTexture;
    Sprite playerSprite;
    public BoxCollider hitBox;

    float originalX,originalY;
    public PatrolPoint originalpp;

    Vector2f lastKnownPosition;
    bool goingBack = false;
    bool isTurning = false;
    bool isSuspicious = false;
    float susTimer;
    float t =0;
    float finalRotation;
    float currentRotation;

    float executionAngle =30;

    public Object pp;
    float moveSpeed;

    VisionCone vision;
    public List<Object> gameObjects;
    public Player player;
    public bool canExecute = false;
    CircleShape executableCircle;

    float executableCircleRadius = 50;
    bool isDead = false;
    int damage = 20;

    

    public Enemy(float _xPos,float _yPos,Player _player)
    {
        player = _player;
        clock = new Clock();
        state = States.Patrol;
        name = "Enemy";
        xPos = _xPos;
        yPos = _yPos;
        moveSpeed = 2;
        originalX = xPos;
        originalY = yPos;
        window = Game.windowSingleton;
        vision = new VisionCone(window,600,45,player);

        playerTexture = new Texture("Sprites/Player.png");
        playerSprite = new Sprite(playerTexture);
        playerSprite.Color = new SFML.Graphics.Color(202,0,0,255);
        playerSprite.Scale= new Vector2f(.5f,.5f);
        playerSprite.Origin = new Vector2f(playerSprite.TextureRect.Width/2,playerSprite.TextureRect.Height/2);
        hitBox = new BoxCollider(this,100,100,50,50);
        hitBox.Update(xPos,yPos);
        transformable = playerSprite;
        drawable = playerSprite;

        executableCircle = new CircleShape();
        executableCircle.OutlineColor = SFML.Graphics.Color.Red;
        executableCircle.OutlineThickness = 10;
        executableCircle.FillColor = new SFML.Graphics.Color(0,0,0,0);

        executableCircle.Radius = executableCircleRadius;

        Game.gameColliders.Add(hitBox);
    }

    public override void Update()
    {
        if(!isDead)
        {
            canExecute = isExecutable();

        if(canExecute)
        {
            showExecutable();
        }
        Show();
        Patrol();
        }


    }

    void Move(Object target)
    {
        Vector2f pointPos = new Vector2f(target.xPos,target.yPos);
        Vector2f dir = pointPos - new Vector2f(xPos,yPos);
        float newRotation = MathF.Atan2(dir.Y,dir.X) * 180f / MathF.PI;
        playerSprite.Rotation = newRotation;
        float magn = MathF.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
        dir.X = dir.X / magn;
        dir.Y = dir.Y / magn;
        xPos +=dir.X * moveSpeed;
        yPos += dir.Y * moveSpeed;

    }

    bool reachedDestination(Object target)
    {

            float distance = MathF.Pow(xPos - target.xPos,2) + MathF.Pow(yPos - target.yPos,2);
            

            if(distance <=10)
            {
                return true;
             
            }


        return false;
    }
    void Patrol()
    {
       
        prevXpos = xPos;
        prevYpos = yPos;

        bool seesPlayer = vision.checkVision(xPos,yPos,playerSprite.Rotation,gameObjects);
        

        if(seesPlayer)
        {
            state = States.Chase;
            
        }

        if(!seesPlayer && state!=States.Chase)
        {
            float distance = MathF.Sqrt(MathF.Pow(xPos - player.xPos,2) + MathF.Pow(yPos - player.yPos,2));
            if(distance < player.noiseRadius)
            {
                if(!isSuspicious)
                {
                    increaseSuspicion();

                    state = States.PatrolWait;

                    currentTime = clock.ElapsedTime.AsSeconds();
                    // turn around quicker if u hear noise

                    timeWhenToReset = currentTime + patrolWaitTimer /2;
                    susTimer = currentTime +.5f;
                    pp = new PatrolPoint(player.xPos,player.yPos);
                }
                else
                {
                    if(currentTime> susTimer)
                    {
                        if(distance < 300)
                        {
                         seesPlayer = true;
                        state =States.Chase;
                        }

                    }

                }

            }


        }
        


        if(state == States.Patrol)
        {

            Move(pp);            

           

            if(reachedDestination(pp))
            {
                if(!goingBack)
                {
                    pp = new PatrolPoint(originalX,originalY);
                    goingBack = true;
                    decreaseSuspicion();
                }
                else
                {
                    pp = originalpp;
                    goingBack = false;
                }
                state = States.PatrolWait;

                currentTime = clock.ElapsedTime.AsSeconds();
                timeWhenToReset = currentTime + patrolWaitTimer;
                
                
            }
        }

        if(state == States.PatrolWait)
        {
            currentTime = clock.ElapsedTime.AsSeconds();
            if(currentTime>= timeWhenToReset)
            {
                state = States.Turn;
                isTurning = false;
            }
        }

        if(state == States.Turn)
        {
            if(!isTurning)
            {
                Vector2f pointPos = new Vector2f(pp.xPos,pp.yPos);
                Vector2f dir = pointPos - new Vector2f(xPos,yPos);
                finalRotation = MathF.Atan2(dir.Y,dir.X) * 180f / MathF.PI;
                currentRotation = playerSprite.Rotation;
                t = 0;
                isTurning = true;
            }


            if(isTurning)
            {
            if(t<1)
            {
                
                t+=0.01f;
                
                playerSprite.Rotation = currentRotation + (finalRotation - currentRotation) * t;
                
                
                
            }
            else
            {
                state = States.Patrol;
                isTurning = false;
            }
            }

            
            
        }

        if(state == States.Chase)
        {
            player.isSeen = true;
            if(seesPlayer)
            {
                vision.coneColor = SFML.Graphics.Color.Red;
                Move(player);
                lastKnownPosition = new Vector2f(player.xPos,player.yPos);
            }
            else
            {
                player.isSeen = false;
                
                increaseSuspicion();
                Object lastPos = new Object();
                lastPos.xPos = lastKnownPosition.X;
                lastPos.yPos = lastKnownPosition.Y;
                Move(lastPos);
                if(reachedDestination(lastPos))
                {
                    state = States.PatrolWait;
                    currentTime = clock.ElapsedTime.AsSeconds();
                    timeWhenToReset = currentTime + patrolWaitTimer;
                }

            }
            
        }

        hitBox.Update(xPos,yPos);
        
    }

    void increaseSuspicion()
    {
        vision.coneColor = SFML.Graphics.Color.Magenta;
        isSuspicious = true;
    }
    void decreaseSuspicion()
    {
        vision.coneColor = SFML.Graphics.Color.Yellow;
        isSuspicious = false;
    }
    public override void Show()
    {
        base.Show();
        hitBox.Show();
    }

    public override void CollisionResolve(Object o)
    {

        if(o.name =="Obstacle" || o.name == "Player")
        {
        
            xPos = prevXpos;
            yPos = prevYpos;
        }
        if(o.name=="Player")
        {
            player.getHit(damage);
        }
    }

    public bool isExecutable()
    {
        float distance = MathF.Pow(xPos - player.xPos,2) + MathF.Pow(yPos - player.yPos,2);
        if(distance<executableRange)
        {
            // Is Close enough for execution

                Vector2f pointPos = new Vector2f(player.xPos,player.yPos);
                Vector2f dir = pointPos - new Vector2f(xPos,yPos);
                
                float newRotation = MathF.Atan2(dir.Y,dir.X) * 180f / MathF.PI;

                float diff = newRotation - playerSprite.Rotation;
                
                while (diff > 180f) diff -= 360f;
                while (diff < -180f) diff += 360f;
                float behindDiff = MathF.Abs(MathF.Abs(diff) - 180f);

                if (behindDiff < executionAngle)
                {
                    diff = player.playerSprite.Rotation - playerSprite.Rotation;
                    while (diff > 180f) diff -= 360f;
                    while (diff < -180f) diff += 360f;
                    diff = MathF.Abs(diff);

                    
                    if(diff < executionAngle)
                    {
                        player.enemyToExecute = this;
                        return true;
                    }

                }
                

                

                
                
                
        }
        return false;
        
    }


    void showExecutable()
    {
        executableCircle.Position = new Vector2f(xPos - executableCircleRadius,yPos - executableCircleRadius);
        window.Draw(executableCircle);
        
    }

    public void Execute()
    {
        isDead = true;
        playerSprite.Color = SFML.Graphics.Color.Transparent;
    }
}