/*using System;
using System.Diagnostics;

namespace SE456
{
    public class GridMoveAnimationSpeedObserver : ColObserver
    {
        private AlienGrid pGrid;
        private float deltaDecrement;

        public GridMoveAnimationSpeedObserver(AlienGrid grid, float decrement)
        {
            this.pGrid = grid;
            this.deltaDecrement = decrement;
        }

        public override void Notify()
        {
            Debug.Assert(pGrid != null);
            pGrid.AlienDestroyed();  // Reduce alien count

            // Update animation speed dynamically
            Debug.WriteLine($"Alien Destroyed! Delta time reduced to: {pGrid.GetDelta()}");
        }

        public override void Dump()
        {
            throw new System.NotImplementedException();
        }

        public override Enum GetName()
        {
            throw new NotImplementedException();
        }
    }
}
*/