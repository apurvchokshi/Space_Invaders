//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;
using System.Windows.Controls;

namespace SE456
{
    public class SpaceInvadersGrid : Composite
    {
        public SpaceInvadersGrid()
            : base()
        {
            this.name = Name.SpaceInvadersGrid;
            this.poColObj.pColSprite.SetColor(0, 1, 0);

            //this.speed = 4.0f;
            //this.delta = 1.0f;
 

        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an BirdGroup
            // Call the appropriate collision reaction            
            other.VisitGroup(this);
        }

        public override void VisitMissileGroup(MissileGroup m)
        {
            // BirdGroup vs MissileGroup
            Debug.WriteLine("         collide:  {0} <-> {1}", m.name, this.name);

            // MissileGroup vs Columns
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
            ColPair.Collide(m, pGameObj);
        }

        public override void Update()
        {
            base.BaseUpdateBoundingBox(this);

            base.Update();
        }

        

        


        //data
        //private float delta;
        //private float speed;


    }
    
    

}

// --- End of File ---
