//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using SE456;
using System;
using System.Diagnostics;

namespace SE456
{
    class SceneSelectCommand : Command
    {

        public SceneSelectCommand()
        {

        }

        public override void Execute(float deltaTime)
        {
            SceneContext.SetState(SceneContext.Scene.Select);
        }

    }
}

// --- End of File ---
