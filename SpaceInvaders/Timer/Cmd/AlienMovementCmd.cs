using SpaceInvaders;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace SE456
{
    class AlienMovementCmd : Command
    {

        public AlienMovementCmd() : base()
        {
            this.pGrid = GameObjectNodeMan.Find(GameObject.Name.SpaceInvadersGrid);
            this.count = 0;
        }

        public override void Execute(float deltaTime)
        {
            ((SpaceInvadersGrid)this.pGrid).MoveGrid();

            Font pWaveMessage = FontMan.Find(Font.Name.CountDisplay);
            Debug.Assert(pWaveMessage != null);
            pWaveMessage.UpdateMessage("" + count);

            this.count++;

            TimerEventMan.Add(TimerEvent.Name.AlienMovementCmd, this, deltaTime);



        }




        GameObject pGrid;
        private float sign = 1f;
        int count;






    }

}

// --- End of File ---