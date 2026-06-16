//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    
    public class SpriteBatchMan : ManBase

    {
        //----------------------------------------------------------------------
        // Constructor
        //----------------------------------------------------------------------
        private SpriteBatchMan(int _reserveNum, int _reserveGrow)
                : base(new DLinkMan(), new DLinkMan(), _reserveNum, _reserveGrow)   // <--- Kick the can (delegate)
        {
            // initialize derived data here
            SpriteBatchMan.psSpriteBatchCompare = new SpriteBatch();
            Debug.Assert(SpriteBatchMan.psSpriteBatchCompare != null);
        }

        //----------------------------------------------------------------------
        // Static Methods
        //----------------------------------------------------------------------
        public static void Create(int _reserveNum = 2, int _reserveGrow = 1)
        {
            // make sure values are ressonable 
            Debug.Assert(_reserveNum >= 0);
            Debug.Assert(_reserveGrow > 0);

            // initialize the singleton here
            Debug.Assert(SpriteBatchMan.psInstance == null);

            // Do the initialization
            if (SpriteBatchMan.psInstance == null)
            {
                //Ltn
                SpriteBatchMan.psInstance = new SpriteBatchMan(_reserveNum, _reserveGrow);
            }
        }
        public static void Destroy(bool bPrintEnable = false)
        {
            SpriteBatchMan pMan = SpriteBatchMan.privGetInstance();
            Debug.Assert(pMan != null);

            // Do something clever here
            // track peak number of active nodes
            // print stats on destroy
            // invalidate the singleton
            if (bPrintEnable)
            {
                SpriteBatchMan.DumpStats();
            }
        }

        public static SpriteBatch Add(SpriteBatch.Name _name, int _priority, int _reserveNum = 3, int _reserveGrow = 1)
        {
            Debug.Assert(_name != SpriteBatch.Name.Uninitialized);

            SpriteBatchMan pMan = SpriteBatchMan.privGetInstance();
            Debug.Assert(pMan != null);

            SpriteBatch pSpriteBatch = (SpriteBatch)pMan.baseAdd(_priority);
            Debug.Assert(pSpriteBatch != null);

            // Initialize the data
            pSpriteBatch.Set(_name, _priority, _reserveNum, _reserveGrow);
            return pSpriteBatch;
        }


        public static void Draw()
        {
            SpriteBatchMan pMan = SpriteBatchMan.privGetInstance();
            Debug.Assert(pMan != null);

            // walk through the list and render
            Iterator pIt = pMan.baseGetIterator();
            Debug.Assert(pIt != null);

            // iterate through the nodes
            for (pIt.First(); !pIt.IsDone(); pIt.Next())
            {
                // Downcast (its OK - homogeneous list)
                // Assumes someone before here called update() on each sprite
                SpriteBatch pSpriteBatch = (SpriteBatch)pIt.Current();

                if (pSpriteBatch.DrawEnable)
                {
                    pSpriteBatch.GetSpriteNodeMan().Draw();
                }


                
            }
        }
        public static SpriteBatch Find(SpriteBatch.Name _name)
        {
            Debug.Assert(_name != SpriteBatch.Name.Uninitialized);

            SpriteBatchMan pMan = SpriteBatchMan.privGetInstance();
            Debug.Assert(pMan != null);

            // Compare functions only compares two SpriteBatchs

            // So:  Use the Compare SpriteBatch - as a reference
            //      use in the Compare() function
            SpriteBatchMan.psSpriteBatchCompare.mName = _name;

            SpriteBatch pData = (SpriteBatch)pMan.baseFind(SpriteBatchMan.psSpriteBatchCompare);
            return pData;
        }
        public static void Remove(SpriteBatch _pSpriteBatch)
        {
            Debug.Assert(_pSpriteBatch != null);

            SpriteBatchMan pMan = SpriteBatchMan.privGetInstance();
            Debug.Assert(pMan != null);

            pMan.baseRemove(_pSpriteBatch);
        }
        public static void Dump()
        {
            Debug.WriteLine("\n   ------ SpriteBatch Man: ------");

            SpriteBatchMan pMan = SpriteBatchMan.privGetInstance();
            Debug.Assert(pMan != null);

            pMan.baseDump();

        }
        public static void DumpStats()
        {
            Debug.WriteLine("\n   ------ SpriteBatch Man: ------");

            SpriteBatchMan pMan = SpriteBatchMan.privGetInstance();
            Debug.Assert(pMan != null);

            pMan.baseDumpStats();

            Debug.WriteLine("   ------------\n");
        }


        //------------------------------------
        // Override Abstract methods
        //------------------------------------
        override protected NodeBase derivedCreateNode()
        {
            NodeBase pNodeBase = new SpriteBatch();
            Debug.Assert(pNodeBase != null);

            return pNodeBase;
        }
        /*override protected bool derivedCompare(NodeBase _pNodeBaseA,
                                               NodeBase _pNodeBaseB)
        {
            // This is used in baseFind() 
            Debug.Assert(_pNodeBaseA != null);
            Debug.Assert(_pNodeBaseB != null);

            SpriteBatch pDataA = (SpriteBatch)_pNodeBaseA;
            SpriteBatch pDataB = (SpriteBatch)_pNodeBaseB;

            bool status = false;

            if ((SpriteBatch.Name)pDataA.GetName() == (SpriteBatch.Name)pDataB.GetName())
            {
                status = true;
            }

            return status;
        }
        override protected void derivedWash(NodeBase _pNodeBase)
        {
            Debug.Assert(_pNodeBase != null);
            SpriteBatch pSprite = (SpriteBatch)_pNodeBase;
            pSprite.Wash();
        }
        override protected void derivedDumpNode(NodeBase _pNodeBase)
        {
            Debug.Assert(_pNodeBase != null);
            SpriteBatch pData = (SpriteBatch)_pNodeBase;
            pData.Dump();
        }*/

        //------------------------------------
        // Private methods
        //------------------------------------
        private static SpriteBatchMan privGetInstance()
        {
            // Safety - this forces users to call Create() first before using class
            Debug.Assert(psInstance != null);

            return psInstance;
        }

        //------------------------------------
        // Data: unique data for this manager 
        //------------------------------------
        private static SpriteBatch psSpriteBatchCompare;
        private static SpriteBatchMan psInstance = null;
    }
}

// --- End of File ---
