//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using SE456;
using System;
using System.Diagnostics;

namespace SE456
{
    class RevivePlayer : Command
    {


        public RevivePlayer()
        {
        }

        public override void Execute(float deltaTime)
        {
            ShipMan.ReActivateShip();
            ShipMan.GetShip().SetState(ShipMan.MissileState.Ready);
            /* TimerEventMan.Pause(false);*/
        }
    }
}

// --- End of File ---
