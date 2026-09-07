using System;
using System.Collections.Generic;
using System.Text;

namespace 贪食蛇
{
    internal class EndScene : BeginOrEndBaseScene
    {
        public EndScene()
        {
            title = "游戏结束";
            choiceOne = "回到开始界面";
            score = "得分：" + GameScene.score;

        }

        public override void OnConfirm()
        {
            if (nowSelIndex == 0)
            {
                Game.ChangeScene(E_SceneType.Start);
            }
            else
            {
                Environment.Exit(0);
            }
        }
    }
}
