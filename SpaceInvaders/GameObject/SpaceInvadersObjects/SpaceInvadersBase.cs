//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    abstract public class SpaceInvadersBase : Leaf
    {
        public enum Type
        {
            OctopusA,
            OctopusB,
            CrabA,
            CrabB,
            SquidA,
            SquidB,
            SpaceInvadersGrid,
            SpaceInvadersColumn

        }

        protected SpaceInvadersBase(GameObject.Name gameName, SpriteGame.Name spriteName, float _x, float _y)
            : base(gameName, spriteName, _x, _y)
        {

        }
    }
}

// --- End of File ---
