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
            this.poColObj.pColSprite.SetColor(0, 0, 1);

            //this.speed = 4.0f;
            this.delta = 1.0f;
            this.speed = 4.0f;
            this.moveDown = false;




        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an BirdGroup
            // Call the appropriate collision reaction            
            other.VisitGrid(this);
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

        public void UpdateDelta(bool rightWall)
        {
            if (rightWall)
            {
                this.delta = -1.0f;
            }
            else
            {
                this.delta = 1.0f;
            }
            this.moveDown = true;

            //this.speed += 0.05f;

            /* if(this.delta > 0)
             {
                 this.delta += 0.05f;
             }
             else
             {
                 this.delta -= 0.05f;
             }*/
        }

        public void MoveGrid()
        {

            IteratorForwardComposite pFor = new IteratorForwardComposite(this);

            Component pNode = pFor.First();
            while (!pFor.IsDone())
            {
                GameObject pGameObj = (GameObject)pNode;
                pGameObj.x += this.delta * this.speed;
                if (this.moveDown == true)
                {
                    pGameObj.y -= 20.0f;
                }

                pNode = pFor.Next();
            }
            if (this.moveDown == true)
            {
                this.moveDown = false;
            }

        }

        public void SetDelta(float inDelta)
        {
            this.delta = inDelta;
        }





        //data
        private float delta;
        private float speed;
        private bool moveDown;


    }



}

// --- End of File ---
