using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace 贪食蛇
{
    class GameScene :ISceneUpdate
    {
        Map map;
        Snake snake;
        Food food;

        // 本局得分
        // static：结束场景（EndScene）也需要读取这个分数
        public static int score = 0;

        int updateIndex = 0;

        public GameScene() 
        { 
            // 每次进入游戏场景（新开一局）都从 0 分开始
            score = 0;
            map = new Map();
            snake = new Snake(40, 10);
            food = new Food(snake);
        }
        public void Update()
        {

            if (updateIndex % 4444 == 0) 
            {
                map.Draw();
                food.Draw();

                snake.Move();
                snake.Draw();

                //先检测是否撞墙/撞自己：死了直接切结束场景
                if (snake.CheckEnd(map))
                {
                    Game.ChangeScene(E_SceneType.End);
                }
                else
                {
                    //没死才检测吃食物 → 加一分 → 刷新得分显示
                    if (snake.CheckEatFood(food))
                    {
                        ++score;
                    }

                    DrawScore();
                }

                updateIndex = 0;

            }
            ++updateIndex;

            //判断键盘输入
            if (Console.KeyAvailable) 
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.W:
                        snake.ChangeDir(E_MoveDir.Up);
                        break;
                    case ConsoleKey.A:
                        snake.ChangeDir(E_MoveDir.Left);
                        break;
                    case ConsoleKey.S:
                        snake.ChangeDir(E_MoveDir.Down);
                        break;
                    case ConsoleKey.D:
                        snake.ChangeDir(E_MoveDir.Right);
                        break;

                }
            } 

            

        }

        // 在屏幕最底行（第 h-1 行）绘制得分
        // 最底行没有墙也没有食物/蛇，专门留给信息显示
        void DrawScore()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(0, Game.h - 1);
            Console.Write("得分：" + score);
        }
    }
}
