


class DonutProgram
{   
    const int SCREEN_WIDTH =  80;
    const int SCREEN_HEIGHT = 41;

    const float M_PI = 3.14159265358979323846F;
    const float thetaSpacing = 0.07F;
    const float phiSpacing = 0.02F;

    const float R1 = 3; //radius of the circle 
    const float R2 = 7; //distance between the axis of the revolution of the center
    const float K2 = 19; //distance between the viewer and the donut

    const float K1 = SCREEN_WIDTH *K2*3/(8*(R1+R2));
        
    
    
    static void Main(string[] args)
    {
        float A = 0, B = 0;
        Console.WriteLine("Hello World");
        for (;;)
        {
           float cosA = MathF.Cos(A), sinA = MathF.Sin(A);
           float cosB = MathF.Cos(B), sinB = MathF.Sin(B);
           char[,] output = new char[SCREEN_WIDTH, SCREEN_HEIGHT];
           float[,] zbuffer = new float[SCREEN_WIDTH, SCREEN_HEIGHT];

            for (int j = 0; j < SCREEN_HEIGHT; j++)
            {
                for (int i = 0; i < SCREEN_WIDTH; i++)
                {
                    output[i, j] = ' ';
                    zbuffer[i, j] = 0;
                }
                
            }

           for (float theta = 0; theta < 2 * M_PI; theta += thetaSpacing)
            {
                float cosTheta = MathF.Cos(theta), sinTheta = MathF.Sin(theta);
                for (float phi = 0; phi < 2 * M_PI; phi += phiSpacing)
                {
                    float cosPhi = MathF.Cos(phi), sinPhi = MathF.Sin(phi);

                    float circleX =  R2 + R1 * cosTheta, circleY = R1 * sinTheta;

                    float x = circleX * (cosB*cosPhi + sinA*sinB*sinPhi) - circleY * cosA * sinB;

                    float y = circleX *(sinB*cosPhi - sinA*cosB*sinPhi) + circleY * cosA * cosB;

                    float z = K2 + cosA *circleX * sinPhi + circleY * sinA;

                    if(z > 0)
                    {
                        float ooz = 1/z;
                        int xp = (int) (SCREEN_WIDTH / 2 + K1 * ooz * x);
                        int yp = (int) (SCREEN_HEIGHT /2 - K2 * ooz * y );

                        if (xp >= 0 && xp < SCREEN_WIDTH && yp >= 0 && yp < SCREEN_HEIGHT)
                        {
                            float lumen = cosPhi * cosTheta * sinB - cosA * cosTheta * sinPhi
                                          - sinA * sinTheta + cosB * (cosA * sinTheta - cosTheta*sinA*sinPhi);

                            if (lumen > 0)
                            {
                                if(ooz > zbuffer[xp, yp])
                                {
                                    zbuffer[xp,yp] = ooz;
                                    int lumiIndex = Math.Min((int)(lumen * 8), 11);
                                    output[xp, yp] = ".,-~:;=!*#$@"[lumiIndex];
                                }
                            }
                        }
                    }
                }

            }
            for (int j = 0; j < SCREEN_HEIGHT; j++)
            {
                for (int i = 0; i < SCREEN_WIDTH; i++)
                {
                    Console.Write(output[i, j]);
                }
                Console.WriteLine();
            }
            A += 0.04f;
            B += 0.08f;
        
            Thread.Sleep(30);
        }
    }
}