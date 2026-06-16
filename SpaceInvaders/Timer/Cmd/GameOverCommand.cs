//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using SE456;
using System;
using System.Diagnostics;

namespace SE456
{
    class GameOverCommand : Command
    {

        public GameOverCommand()
        {

        }

        public override void Execute(float deltaTime)
        {
            SceneContext.SetState(SceneContext.Scene.Over);
        }

    }
}

// --- End of File ---
