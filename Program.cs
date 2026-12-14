using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Test_abcde__MP__14th
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.CursorVisible = false;

                Random random = new Random();

                int random_color = random.Next(1, 16);

                int width = Console.WindowWidth - 1;
                int height = Console.WindowHeight - 1;

                int count = 300;

                int[] x = new int[count];
                int[] y = new int[count];

            for (int i = 0; i < count; i++)
            {
                x[i] = random.Next(width);
                y[i] = random.Next(height);
            }

            while (true)
            {
                Console.Clear();

                for (int i = 0; i < count; i++)
                {
                    x[i] = random.Next(width);
                    y[i] = random.Next(height);

                    Console.ForegroundColor = (ConsoleColor)random.Next(1, 16);
                    Console.SetCursorPosition(x[i], y[i]);
                    Console.Write("*");

                    if (y[i] >= height)
                    {
                        y[i] = 0;
                        x[i] = random.Next(width);
                    }
                    else
                    {
                        y[i]++;
                }
                    }
                    int windCount = 15;
                    int[] windX = new int[windCount];
                    int[] windY = new int[windCount];
                    {
                    for (int i = 0; i < windCount; i++)
                    {
                        windX[i] = random.Next(width - 2);
                        windY[i] = random.Next(height);
                    }

                    Console.ForegroundColor = ConsoleColor.White;
                    for (int i = 0; i < windCount; i++)
                    {
                        Console.SetCursorPosition(windX[i], windY[i]);
                        Console.Write("~~");

                        windX[i] += 2;
                        if (windX[i] >= width - 2)
                        {
                            windX[i] = 0;
                            windY[i] = random.Next(height);
                        }
                    }
                }
                    Thread.Sleep(50);
                }
            }
        }
    } // ветер, сугробы и снежинки
