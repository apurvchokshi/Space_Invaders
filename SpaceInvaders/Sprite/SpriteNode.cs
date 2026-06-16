using Azul;
using System;
using System.Diagnostics;

namespace SE456
{
   
    public class SpriteNode : DLink
    {
        //------------------------------------
        // Enum
        //------------------------------------
        public enum Name
        {
            RedBird,
            YellowBird,
            GreenBird,
            WhiteBird,

            RedGhost,
            PinkGhost,
            BlueGhost,
            OrangeGhost,
            MsPacMan,
            PowerUpGhost,
            Prezel,
            PeaShooter2,
            Skeleton2,
            Flying2,
            Running2,

            Uninitialized
        }

        //------------------------------------
        // Constructors
        //------------------------------------

        public SpriteNode()
        : base()
        {
            this.pSpriteBase = null;
        }

        //------------------------------------
        // Methods
        //------------------------------------

        public void Set(SpriteBase pNode)
        {
            // associate it
            Debug.Assert(pNode != null);
            this.pSpriteBase = pNode;
        }
        
        public void SetBox(SpriteBox.Name _name)
        {
            Debug.Assert(_name != SpriteBox.Name.Uninitialized);

            // Go find it
            this.pSpriteBase = SpriteBoxMan.Find(_name);
            Debug.Assert(this.pSpriteBase != null);
        }



        //------------------------------------
        // Override
        //------------------------------------
        override public Enum GetName()
        {
            Debug.Assert(false);
            return null;
        }

        override public void Wash()
        {
            this.pSpriteBase = null;
            base.baseWash();

        }
        override public void Dump()
        {
            // we are using HASH code as its unique identifier 
            Debug.WriteLine("   ({0}) node", this.GetHashCode());

            // Data:
            Debug.WriteLine("   pSprite: {0} ({1})", this.pSpriteBase.GetName(), this.pSpriteBase.GetHashCode());
            base.baseDump();


        }

        //------------------------------------
        // Data
        //------------------------------------

        public SpriteBase pSpriteBase;
    }
}

// --- End of File ---

