using SFML.System;
using SFML.Graphics;
class VisionCone : Object
{
    float distance,angle;
    RenderWindow window;

    public Color coneColor = Color.Yellow;

    bool seesPlayer = false;
    Object player;

    bool visionIsBlocked = false;
    

   

    public VisionCone(RenderWindow _window,float _distance,float _angle, Object _player)
    {
        distance =_distance;
        angle = _angle;
        window = _window;
        player = _player;


        
    }

    public override void CollisionResolve(Object o)
    {
        base.CollisionResolve(o);
    }
    public bool checkVision(float xPos,float yPos,float initialRot,List<Object> gameObjects)
    {
        // Draw vision cone
        RectangleShape lineShape = new RectangleShape();
        lineShape.Position = new Vector2f(xPos,yPos);
        lineShape.Size = new Vector2f(distance,2);
        lineShape.FillColor = coneColor;
        lineShape.Rotation = initialRot - angle;
        window.Draw(lineShape);
        lineShape.Rotation = initialRot + angle;
        window.Draw(lineShape);
        // Check if player is visible
        seesPlayer = false;
        if(player.isVisible)
        {
                float d = MathF.Sqrt(MathF.Pow(xPos - player.xPos,2) + MathF.Pow(yPos - player.yPos,2));
                

                if(d<distance)
                {
                    Vector2f pointPos = new Vector2f(player.xPos,player.yPos);
                    Vector2f dir = pointPos - new Vector2f(xPos,yPos);
                    
                    float newRotation = MathF.Atan2(dir.Y,dir.X) * 180f / MathF.PI;

                    float diff = newRotation - initialRot;
                    while (diff > 180f) diff -= 360f;
                    while (diff < -180f) diff += 360f;
                    
                    
                    
                    if(diff < angle && diff > -angle)
                    {

                        seesPlayer = true;
                        // Loop through each wall and check if it block vision to player
                        foreach(Object o in gameObjects)
                        {
                            if(o.name == "Obstacle")
                            {
                                Vector2f enemyPos = new Vector2f(xPos,yPos);
                                Vector2f playerPos = new Vector2f(player.xPos,player.yPos);
                                Vector2f tl = new Vector2f(o.xPos,o.yPos);
                                Vector2f  tr = new Vector2f(o.xPos + o.width,o.yPos);
                                Vector2f  bl = new Vector2f(o.xPos,o.yPos + o.height);
                                Vector2f  br = new Vector2f(o.xPos + o.width,o.yPos + o.height);    
                                if(VisionBlocked(enemyPos,playerPos,tl,tr) || VisionBlocked(enemyPos,playerPos,tr,br) ||VisionBlocked(enemyPos,playerPos,br,bl) || VisionBlocked(enemyPos,playerPos,bl,tl))
                                {
                                    Console.WriteLine("Vision is blocked");
                                    seesPlayer = false;
                                    return seesPlayer;
                                    
                                }                              
                            }
                        }    
                    }
                }

        }
        
        return seesPlayer;
        
    }

    // line intersection formula
    bool VisionBlocked(Vector2f A, Vector2f B, Vector2f C, Vector2f D)
    {
        float denominator = (D.Y - C.Y) * (B.X - A.X) - (D.X - C.X) * (B.Y - A.Y);

        if(denominator == 0)
        {
            return false;
        }

        float t = ((D.X - C.X) * (A.Y - C.Y) - (D.Y - C.Y) * (A.X - C.X)) / denominator;

        float u = ((B.X - A.X) * (A.Y - C.Y) - (B.Y - A.Y) * (A.X - C.X)) / denominator;

        return t>=0 && t <=1 && u>=0 && u<=1;
    }
}