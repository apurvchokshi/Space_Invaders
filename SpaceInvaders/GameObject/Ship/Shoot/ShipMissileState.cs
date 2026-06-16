//-----------------------------------------------------------------------------
// Copyright 2023, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using SE456;
using System;
using System.Diagnostics;

namespace SE456
{
    abstract public class ShipMissileState
    {
        // Transitions to correct state
        public abstract void ShootMissile(Ship pShip);
    }
}

// --- End of File ---
