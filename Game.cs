using SFML.Graphics;
using SFML.Window;
using SFML.System;

class Game
{
    View gameView;
    View UIView;
    public RenderWindow window;

    public static RenderWindow windowSingleton;

    

    public static List<BoxCollider> gameColliders;

    List<Object> gameObjects;
     UI ui;
     float test =200;
    public Game()
    {
        gameView = new View();
        gameView.Center = new Vector2f(600,400);
        gameView.Size = new Vector2f(1200,800);
        UIView = new View();
        UIView.Center = new Vector2f(600,400);
        UIView.Size = new Vector2f(1200,800);


        window = new RenderWindow(new VideoMode(1200, 800), "MH2D");
        window.SetFramerateLimit(60);
        window.SetView(gameView);
        windowSingleton = window;
        
        gameColliders =  new List<BoxCollider>();
        gameObjects = new List<Object>();


        CreateGameObjects();

        ui= new UI(30,-200);
        ui.healthBarW = 30;
        ui.healthBarW = 200;

        
        

        
        
    }



    public void Run()
    {

        // Create window

        window.Closed += (_, _) => window.Close();
        //Game Loop
        while (window.IsOpen)
        {
            window.SetView(gameView);
            window.DispatchEvents();
            window.Clear(new Color(105,105,105,255));
            checkCollisions();
            foreach(Object o in gameObjects)
            {
                o.Update();
                if(o.name=="Player")
                {
                    // Camera follow player
                    gameView.Center = new Vector2f(o.xPos,o.yPos);
                    window.SetView(gameView);
                }
            }
            
            window.SetView(UIView);
            ui.Draw();
           

            window.Display();

            

        }
    }


    public void checkCollisions()
    {
        foreach(BoxCollider col in gameColliders)
        {
            foreach(BoxCollider col2 in gameColliders)
            {
                if(col != col2)
                {
                    col.checkCollisions(col2);
                }
            }
        }
    }

    void CreateGameObjects()
    {
        Player player = new Player();
      
        gameObjects.Add(player);
        player.isVisible = true;


        Obstacle obstacle = new Obstacle(700,350,100,1000);
       
        gameObjects.Add(obstacle);
        obstacle.isVisible = true;


        Enemy enemy = new Enemy(900,350,player);
        enemy.player = player;
        
        gameObjects.Add(enemy);

        PatrolPoint pp = new PatrolPoint(1100,350);
        gameObjects.Add(pp);
        pp.Visible = true;
        enemy.pp = pp;
        enemy.originalpp = pp;
        enemy.gameObjects = gameObjects;

        Enemy enemy2 = new Enemy(300,650,player);
        enemy2.player = player;
        gameColliders.Add(enemy2.hitBox);
        gameObjects.Add(enemy2);
        PatrolPoint pp2 = new PatrolPoint(1100,350);
        gameObjects.Add(pp);
        pp2.Visible = true;
        enemy2.pp = pp2;
        enemy2.originalpp = pp2;
        enemy2.gameObjects = gameObjects;
        
        





        Shadow shadow = new Shadow(500,500,100);
        
        gameObjects.Add(shadow);
        shadow.player = player;

       
        
        
    }



}