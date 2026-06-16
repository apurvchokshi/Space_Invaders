//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    public class DLinkMan : ListBase
    {
        public DLinkMan()
            : base()
        {
            this.poIterator = new DLinkIterator();
            Debug.Assert(this.poIterator != null);

            this.poHead = null;
        }
        override public void AddToFront(NodeBase _pNode)
        {
            // add to front
            Debug.Assert(_pNode != null);

            DLink pNode = (DLink)_pNode;
            // add node
            if (poHead == null)
            {
                // push to the front
                poHead = pNode;
                pNode.pNext = null;
                pNode.pPrev = null;
            }
            else
            {
                // push to front
                pNode.pPrev = null;
                pNode.pNext = poHead;

                // update head
                poHead.pPrev = pNode;
                poHead = pNode;
            }

            // worst case, pHead was null initially,
            // now we added a node so... this is true
            Debug.Assert(poHead != null);
        }

        override public void AddByPriority(NodeBase _pNode, int _priority)
        {
            Debug.Assert(_pNode != null);
            DLink pNode = (DLink)_pNode;


            DLink pPrevNode = null;
            DLink pCurrentNode = this.poHead;

            // Traverse through the list and find the correct position based on priority
            while (pCurrentNode != null && ((SpriteBatch)pCurrentNode).mPriority < _priority)
            {
                pPrevNode = pCurrentNode;
                pCurrentNode = (DLink)pCurrentNode.pNext;
            }

            // Insert the node
            if (pPrevNode == null)
            {
                // Add to the front
                this.AddToFront(pNode);
            }
            else
            {
                // Add in the middle or end
                pPrevNode.pNext = (DLink)_pNode;
                pNode.pNext = pCurrentNode;
                if (pCurrentNode != null)
                {
                    pCurrentNode.pPrev = (DLink)_pNode;
                }
                ((DLink)_pNode).pPrev = pPrevNode;
            }

        }

        override public void AddBydeltaTimeToTrigger(NodeBase _pNode, float deltaTimeToTrigger)
        {
            Debug.Assert(_pNode != null);
            DLink pNode = (DLink)_pNode;


            DLink pPrevNode = null;
            DLink pCurrentNode = this.poHead;

            // Traverse through the list and find the correct position based on priority
            while (pCurrentNode != null && ((TimerEvent)pCurrentNode).deltaTime < deltaTimeToTrigger)
            {
                pPrevNode = pCurrentNode;
                pCurrentNode = (DLink)pCurrentNode.pNext;
            }

            // Insert the node
            if (pPrevNode == null)
            {
                // Add to the front
                this.AddToFront(pNode);
            }
            else
            {
                // Add in the middle or end
                pPrevNode.pNext = (DLink)_pNode;
                pNode.pNext = pCurrentNode;
                if (pCurrentNode != null)
                {
                    pCurrentNode.pPrev = (DLink)_pNode;
                }
                ((DLink)_pNode).pPrev = pPrevNode;
            }
        }



        public void AddToEnd(NodeBase _pNode)
        {
            // add to front
            Debug.Assert(_pNode != null);
            DLink pNode = (DLink)_pNode;

            // add node
            if (poHead == null)
            {
                // none on list... so add it
                poHead = pNode;
                pNode.pNext = null;
                pNode.pPrev = null;
            }
            else
            {
                // spin until end
                DLink pTmp = poHead;
                DLink pLast = pTmp;
                while (pTmp != null)
                {
                    pLast = pTmp;
                    pTmp = pTmp.pNext;
                }

                // push to front
                pLast.pNext = pNode;
                pNode.pPrev = pLast;
                pNode.pNext = null;

            }

            // worst case, pHead was null initially,
            // now we added a node so... this is true
            Debug.Assert(poHead != null);
        }

        override public void Remove(NodeBase _pNode)
        {
            // There should always be something on list
            Debug.Assert(this.poHead != null);
            Debug.Assert(_pNode != null);

            DLink pNode = (DLink)_pNode;

            // four cases
            if (pNode.pPrev == null && pNode.pNext == null)
            {   // Only node
                poHead = null;
            }
            else if (pNode.pPrev == null && pNode.pNext != null)
            {   // First node
                poHead = pNode.pNext;
                pNode.pNext.pPrev = pNode.pPrev;
            }
            else if (pNode.pPrev != null && pNode.pNext == null)
            {   // Last node
                pNode.pPrev.pNext = pNode.pNext;
            }
            else // (pNode.pPrev != null && pNode.pNext != null)
            {   // Middle node
                pNode.pNext.pPrev = pNode.pPrev;
                pNode.pPrev.pNext = pNode.pNext;
            }

            // remove any lingering links
            // HUGELY important - otherwise its crossed linked 
            pNode.Detach();
        }
        override public NodeBase RemoveFromFront()
        {
            // There should always be something on list
            Debug.Assert(poHead != null);

            // return node
            DLink pNode = poHead;

            // Update head (OK if it points to NULL)
            poHead = poHead.pNext;
            if (poHead != null)
            {
                poHead.pPrev = null;
                // do not change pEnd
            }
            else
            {
                // only one on the list
                // pHead == null
            }

            // remove any lingering links
            // HUGELY important - otherwise its crossed linked 
            pNode.Detach();

            return pNode;
        }

        override public Iterator GetIterator()
        {
            Debug.Assert(this.poIterator != null);
            this.poIterator.Reset(this.poHead);

            return this.poIterator;
        }

        // ---------------------------------------
        // DO not add/modify variables
        // ---------------------------------------
        // Data:
        public DLink poHead;
        public DLinkIterator poIterator;
    }
}

// --- End of File ---
