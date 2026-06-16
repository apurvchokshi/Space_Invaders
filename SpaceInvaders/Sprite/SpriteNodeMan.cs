using Azul;
using System;
using System.Diagnostics;

namespace SE456
{
    
    public class SpriteNodeMan : ManBase
    {
        //----------------------------------------------------------------------
        // Constructor
        //----------------------------------------------------------------------
        public SpriteNodeMan(int _reserveNum = 3, int _reserveGrow = 1)
                : base(new DLinkMan(), new DLinkMan(), _reserveNum, _reserveGrow)   // <--- Kick the can (delegate)
        {
            // initialize derived data here
            SpriteNodeMan.psSpriteNodeCompare = new SpriteNode();
            Debug.Assert(SpriteNodeMan.psSpriteNodeCompare != null);

            SpriteNodeMan.pbSpriteNodeCompare = new SpriteNode();
            Debug.Assert(SpriteNodeMan.pbSpriteNodeCompare != null);
        }

        //----------------------------------------------------------------------
        //  Methods
        //----------------------------------------------------------------------
        public void Set(SpriteBatch.Name _name, int _reserveNum, int _reserveGrow)
        {
            this.mName = _name;

            Debug.Assert(_reserveNum > 0);
            Debug.Assert(_reserveGrow > 0);

            this.baseSetReserve(_reserveNum, _reserveGrow);
        }

        public SpriteNode Attach(SpriteBase pNode)
        {
            SpriteNode pSpriteNode = (SpriteNode)this.baseAdd();
            Debug.Assert(pSpriteNode != null);

            // Initialize the data
            pSpriteNode.Set(pNode);
            return pSpriteNode;
        }
        public SpriteNode AttachSpriteBox(SpriteBox.Name _SpriteName)
        {
            Debug.Assert(_SpriteName != SpriteBox.Name.Uninitialized);

            SpriteNode pSpriteNode = (SpriteNode)this.baseAdd();
            Debug.Assert(pSpriteNode != null);

            // Initialize the data
            pSpriteNode.SetBox(_SpriteName);
            return pSpriteNode;
        }


        public void Draw()
        {
            // walk through the list and render
            Iterator pIt = this.baseGetIterator();
            Debug.Assert(pIt != null);

            // iterate through the nodes
            for (pIt.First(); !pIt.IsDone(); pIt.Next())
            {
                // Downcast (its OK - homogeneous list)
                // Assumes someone before here called update() on each sprite
                SpriteNode pNode = (SpriteNode)pIt.Current();
                pNode.pSpriteBase.Render();
            }
        }
        public void Remove(SpriteNode _pSpriteNode)
        {
            Debug.Assert(_pSpriteNode != null);

            this.baseRemove(_pSpriteNode);
        }
        public void Dump()
        {
            Debug.WriteLine("\n   ------ SpriteNode Man: ------");

            this.baseDump();
        }
        public void DumpStats()
        {
            Debug.WriteLine("\n   ------ SpriteNode Man: ------");

            this.baseDumpStats();

            Debug.WriteLine("   ------------\n");
        }


        //------------------------------------
        // Override Abstract methods
        //------------------------------------
        override protected NodeBase derivedCreateNode()
        {
            NodeBase pNodeBase = new SpriteNode();
            Debug.Assert(pNodeBase != null);

            return pNodeBase;
        }
        /*override protected bool derivedCompare(NodeBase _pNodeBaseA,
                                                NodeBase _pNodeBaseB)
        {
            // This is used in baseFind() 
            Debug.Assert(_pNodeBaseA != null);
            Debug.Assert(_pNodeBaseB != null);

            SpriteNode pDataA = (SpriteNode)_pNodeBaseA;
            SpriteNode pDataB = (SpriteNode)_pNodeBaseB;

            bool status = false;

            if (pDataA.pSprite.GetName() == pDataB.pSprite.GetName())
            {
                status = true;
            }

            return status;
        }
        override protected void derivedWash(NodeBase _pNodeBase)
        {
            Debug.Assert(_pNodeBase != null);
            SpriteNode pSprite = (SpriteNode)_pNodeBase;
            pSprite.Wash();
        }
        override protected void derivedDumpNode(NodeBase _pNodeBase)
        {
            Debug.Assert(_pNodeBase != null);
            SpriteNode pData = (SpriteNode)_pNodeBase;
            pData.Dump();
        }*/

        //------------------------------------
        // Private methods
        //------------------------------------
        

        //------------------------------------
        // Data: unique data for this manager 
        //------------------------------------
        private static SpriteNode psSpriteNodeCompare;
        private static SpriteNode pbSpriteNodeCompare;

        private SpriteBatch.Name mName;
    }
}

// --- End of File ---
