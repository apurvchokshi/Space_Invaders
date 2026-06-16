//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    class SpaceInvadersFactory
    {
        public SpaceInvadersFactory(SpriteBatch.Name spriteBatchName, SpriteBatch.Name boxBatchName)
        {
            this.pSpriteBatch = SpriteBatchMan.Find(spriteBatchName);
            Debug.Assert(this.pSpriteBatch != null);

            this.pBoxBatch = SpriteBatchMan.Find(boxBatchName);
            Debug.Assert(this.pBoxBatch != null);
        }


        public GameObject Create(GameObject.Name name, SpaceInvadersCategory.Type type, float posX = 0.0f, float posY = 0.0f)
        {
            GameObject pGameObj = null;

            switch (type)
            {
                //STN
                case SpaceInvadersCategory.Type.OctopusA:
                    pGameObj = new OctopusA(SpriteGame.Name.OctopusA, posX, posY);
                    break;

                //STN
                case SpaceInvadersCategory.Type.CrabA:
                    pGameObj = new CrabA(SpriteGame.Name.CrabA, posX, posY);
                    break;

                //STN
                case SpaceInvadersCategory.Type.SquidA:
                    pGameObj = new SquidA(SpriteGame.Name.SquidA, posX, posY);
                    break;

                //STN
                case SpaceInvadersCategory.Type.SpaceInvadersGrid:
                    pGameObj = new SpaceInvadersGrid();
                    break;

                //STN
                case SpaceInvadersCategory.Type.SpaceInvadersColumn:
                    pGameObj = new SpaceInvadersColumn();
                    break;

                default:
                    // something is wrong
                    Debug.Assert(false);
                    break;
            }

            // add it to the gameObjectManager
            //Debug.Assert(pGameObj != null);
            //GameObjectNodeMan.Attach(pGameObj);

            // Attached to Group
            pGameObj.ActivateSprite(this.pSpriteBatch);
            pGameObj.ActivateCollisionSprite(this.pBoxBatch);

            return pGameObj;

        }

        // Data: ---------------------

        SpriteBatch pSpriteBatch;
        SpriteBatch pBoxBatch;

    }
}

// --- End of File ---
