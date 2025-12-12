using SFML.Graphics;
using SFML.Window;
using SFML.System;

class Game
{
    View gameView;
    RenderWindow window;

    List<BoxCollider> gameColliders;
    public Game()
    {
        gameView = new View();
        gameView.Center = new Vector2f(600,400);
        gameView.Size = new Vector2f(1200,800);
        
        window = new RenderWindow(new VideoMode(1200, 800), "MH2D");
        window.SetFramerateLimit(60);
        window.SetView(gameView);
        
        gameColliders =  new List<BoxCollider>();
        

        
        
    }

    public void Run()
    {
        // Create window

        window.Closed += (_, _) => window.Close();

        Player player = new Player(window);
        

        gameColliders.Add(player.hitBox);


        Obstacle obstacle = new Obstacle(window,700,350,100,100);

        gameColliders.Add(obstacle.hitBox);
        

        while (window.IsOpen)
        {
            window.DispatchEvents();
            window.Clear(new Color(105,105,105,255));



            player.Move();
            checkCollisions();
            obstacle.Show();
            
            player.Show();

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


}