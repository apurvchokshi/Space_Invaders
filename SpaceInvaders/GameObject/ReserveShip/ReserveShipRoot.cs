//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using SE456;
using System;
using System.Diagnostics;

namespace SE456
{
    public class ReserveShipRoot : Composite
    {
        public ReserveShipRoot(GameObject.Name name, SpriteGame.Name spriteName, float posX, float posY)
            : base(name, spriteName)
        {
            this.x = posX;
            this.y = posY;

            this.poColObj.pColSprite.SetColor(0, 0, 1);

        }
        ~ReserveShipRoot()
        {

        }
        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an Alien
            // Call the appropriate collision reaction            
            //other.VisitBumperRoot(this);
        }
        public override void Update()
        {
            /* base.BaseUpdateBoundingBox(this);
             base.Update();*/
            base.BaseUpdateBoundingBox(this);
            base.Update();
        }


        // Data: ---------------


    }
}// --- End of File ---
