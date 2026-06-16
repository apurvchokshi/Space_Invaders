//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using Azul;
using System;
using System.Diagnostics;

namespace SE456
{
    
    public class SpriteBatch : DLink
    {
        //------------------------------------
        // Enum
        //------------------------------------
        public enum Name
        {
            PacMan,
            AngryBirds,
            Misc,
            Boxes,
            Aliens,
            OctopusA,
            OctopusB,
            CrabA,
            CrabB,
            SquidA,
            SquidB,
            Texts,


            Uninitialized
        }

        //------------------------------------
        // Constructors
        //------------------------------------
        public SpriteBatch()
            : base()
        {
            this.mName = SpriteBatch.Name.Uninitialized;

            this.pSpriteNodeMan = new SpriteNodeMan();
            Debug.Assert(this.pSpriteNodeMan != null);
        }

        //------------------------------------
        // Methods
        //------------------------------------
        public void Set(SpriteBatch.Name _name, int _priority, int _reserveNum = 3, int _reserveGrow = 1)
        {
            Debug.Assert(_name != SpriteBatch.Name.Uninitialized);

            this.mName = _name;
            this.mPriority = _priority; // Add this line to store the priority
            this.pSpriteNodeMan.Set(_name, _reserveNum, _reserveGrow);
        }


        public void SetName(SpriteBatch.Name _name)
        {
            this.mName = _name;
        }

        public SpriteNodeMan GetSpriteNodeMan()
        {
            return this.pSpriteNodeMan;
        }

        public SpriteNode Attach(GameObject pGameObj)
        {
            Debug.Assert(pGameObj != null);
            SpriteNode pNode = this.pSpriteNodeMan.Attach(pGameObj.pSpriteProxy);
            return pNode;
        }

        public SpriteNode Attach(SpriteBox pSpriteBox)
        {
            Debug.Assert(pSpriteBox != null);
            SpriteNode pNode = this.pSpriteNodeMan.Attach(pSpriteBox);
            return pNode;
        }

        public SpriteNode Attach(SpriteGameProxy _pNode)
        {
            SpriteNode pNode = this.pSpriteNodeMan.Attach(_pNode);
            return pNode;
        }

        public SpriteNode Attach(SpriteBase _pNode)
        {
            Debug.Assert(_pNode != null);
            SpriteNode pNode = this.pSpriteNodeMan.Attach(_pNode);
            return pNode;
        }

        private void privWash()
        {

        }

        //------------------------------------
        // Override
        //------------------------------------
        override public Enum GetName()
        {
            return this.mName;
        }
        override public void Wash()
        {
            this.mName = Name.Uninitialized;
            base.baseWash();

        }
        override public void Dump()
        {
            // we are using HASH code as its unique identifier 
            Debug.WriteLine("   {0} ({1})", this.GetName(), this.GetHashCode());

            // Data:
            Debug.WriteLine("   Name: {0} ({1})", this.GetName(), this.GetHashCode());

            base.baseDump();


        }

        public void SetDrawEnable()
        {
            this.DrawEnable = true;
        }

        public void SetDrawDisable()
        {
            this.DrawEnable = false;
        }
        

        //------------------------------------
        // Data
        //------------------------------------
        public Name mName;
    
        private readonly SpriteNodeMan pSpriteNodeMan;
        public int mPriority;
        public bool DrawEnable;

    }
}

// --- End of File ---
