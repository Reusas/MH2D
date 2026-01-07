using SFML.Graphics;
using SFML.Window;
using SFML.System;

class Game
{
    View gameView;
    RenderWindow window;

    List<BoxCollider> gameColliders;
    List<Object> gameObjects;
    public Game()
    {
        gameView = new View();
        gameView.Center = new Vector2f(600,400);
        gameView.Size = new Vector2f(1200,800);
        
        window = new RenderWindow(new VideoMode(1200, 800), "MH2D");
        window.SetFramerateLimit(60);
        window.SetView(gameView);
        
        gameColliders =  new List<BoxCollider>();
        gameObjects = new List<Object>();

        CreateGameObjects();
        

        
        
    }



    public void Run()
    {
        // Create window

        window.Closed += (_, _) => window.Close();
        //Game Loop
        while (window.IsOpen)
        {
            window.DispatchEvents();
            window.Clear(new Color(105,105,105,255));
            checkCollisions();
            foreach(Object o in gameObjects)
            {
                o.Update();
            }

            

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
        Player player = new Player(window);
        gameColliders.Add(player.hitBox);
        gameObjects.Add(player);
        player.isVisible = true;


        //Obstacle obstacle = new Obstacle(window,700,350,100,1000);
       // gameColliders.Add(obstacle.hitBox);
        //gameObjects.Add(obstacle);
       // obstacle.isVisible = true;

        Enemy enemy = new Enemy(window,900,350);
        enemy.player = player;
        gameColliders.Add(enemy.hitBox);
        gameObjects.Add(enemy);

                Enemy enemy2 = new Enemy(window,300,650);
        enemy2.player = player;
        gameColliders.Add(enemy2.hitBox);
        gameObjects.Add(enemy2);
        

        PatrolPoint pp = new PatrolPoint(window,1100,350);
        gameObjects.Add(pp);
        pp.Visible = true;
        enemy.pp = pp;
        enemy.originalpp = pp;
        enemy.gameObjects = gameObjects;

        PatrolPoint pp2 = new PatrolPoint(window,1100,350);
        gameObjects.Add(pp);
        pp2.Visible = true;
        enemy2.pp = pp2;
        enemy2.originalpp = pp2;
        enemy2.gameObjects = gameObjects;

        Shadow shadow = new Shadow(window,500,500,100);
        gameColliders.Add(shadow.hitBox);
        gameObjects.Add(shadow);
        shadow.player = player;
        
    }
}