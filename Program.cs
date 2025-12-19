using System;
using SFML.Learning;
using SFML.Window;
using SFML.System;
using SFML.Graphics;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static SFML.Window.Keyboard;
using System.Runtime.InteropServices.Expando;

class Program : Game
{
    static int circleExpand = 0;
    static Color[] colors = new Color[] { Color.Blue, Color.Green, Color.Red, Color.Cyan };
    static int score = 0;
    int[] Array;
    static int innerCircleExpand = 0;
    static int tmp = 200;
    static int bestResult = 0;
    static int random = 0;
    static string cut = LoadSound("cut.wav");
    static string loose = LoadSound("loose.wav");
    static string expandSound = LoadSound("expand.wav");

    static void DrawOuterCircle(int radius)
    {
        SetFillColor(255, 255, 255);
        FillCircle(400, 300, radius);
    }

    static void DrawInnerCircle(int radius, int random)
    {

        SetFillColor(colors[random]);
        FillCircle(400, 300, radius);
    }

    static void textToShow()
    {
        SetFillColor(255, 255, 255);
        DrawText(0, 0, "Инструкция", 22);
        DrawText(10, 25, "Не выходите за пределы круга!", 22);
        DrawText(0, 50, "Клавиши:", 22);
        DrawText(0, 75, "Остановить:  ПРОБЕЛ", 22);
        DrawText(0, 568, "Максимальный результат : " + bestResult, 16);
        DrawText(0, 584, "Очки: " + score, 16);
    }

    static void Main()
    {
        InitWindow(800, 600, "Two circles");
        SetFont("comic.ttf");

        int[] Array = new int[200];
        while (true)
        {
            DispatchEvents();
            score++;
            ClearWindow();
            textToShow();
            DrawOuterCircle(tmp);
            DrawInnerCircle(innerCircleExpand++, random);
            PlaySound(expandSound);

            if (innerCircleExpand == tmp)
            {
                innerCircleExpand = 0;
                if (bestResult < score)
                {
                    bestResult = score;
                }
                score = 0;
                tmp = 200;
                PlaySound(loose);
            }

            if (GetKeyDown(Keyboard.Key.Space))
            {
                tmp = innerCircleExpand;
                Random rand = new Random();
                random = rand.Next(0, 4);
                PlaySound(cut);
            }
            if (innerCircleExpand > tmp) innerCircleExpand = 0;

            DisplayWindow();

            Delay(1);
        }
    }
}
