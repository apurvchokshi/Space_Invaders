//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    abstract public class SpaceInvadersCategory : Leaf
    {
        public enum Type
        {
            Red,
            Yellow,
            Green,
            White,
            OctopusA,
            CrabA,
            SquidA,
            SpaceInvadersGrid,
            SpaceInvadersColumn,

            Column,
            Grid,

            Unitialized
        }

        protected SpaceInvadersCategory(GameObject.Name gameName, SpriteGame.Name spriteName, float _x, float _y)
            : base(gameName, spriteName, _x, _y)
        {

        }
    }
}

// --- End of File ---
