using SFML.System;
using SFML.Graphics;
class VisionCone
{
    float distance,angle;
    RenderWindow window;

    public Color coneColor = Color.Yellow;
    public VisionCone(RenderWindow _window,float _distance,float _angle)
    {
        distance =_distance;
        angle = _angle;
        window = _window;
    }


    public bool checkVision(float xPos,float yPos,float initialRot,List<Object> gameObjects)
    {

        RectangleShape lineShape = new RectangleShape();
        lineShape.Position = new Vector2f(xPos,yPos);
        lineShape.Size = new Vector2f(distance,2);
        lineShape.FillColor = coneColor;
        lineShape.Rotation = initialRot - angle;
        window.Draw(lineShape);
        lineShape.Rotation = initialRot + angle;
        window.Draw(lineShape);

        foreach(Object o in gameObjects)
        {
            if(o.isVisible)
            {
                float d = MathF.Sqrt(MathF.Pow(xPos - o.xPos,2) + MathF.Pow(yPos - o.yPos,2));
                if(d<distance)
                {
                Vector2f pointPos = new Vector2f(o.xPos,o.yPos);
                Vector2f dir = pointPos - new Vector2f(xPos,yPos);
                
                float newRotation = MathF.Atan2(dir.Y,dir.X) * 180f / MathF.PI;

                float diff = newRotation - initialRot;
                while (diff > 180f) diff -= 360f;
                while (diff < -180f) diff += 360f;
                
                
                
                if(diff < angle && diff > -angle)
                {
                    return true;
                }
                }

            }

        }

        return false;
    }
}