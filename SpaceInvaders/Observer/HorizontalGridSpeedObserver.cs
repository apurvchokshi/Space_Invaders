/*using System;
using System.Diagnostics;

namespace SE456
{
    public class HorizontalGridSpeedObserver : ColObserver
    {
        private AlienGrid pGrid;
        private float speedIncrement;

        public HorizontalGridSpeedObserver(AlienGrid grid, float increment)
        {
            this.pGrid = grid;
            this.speedIncrement = increment;
        }

        public override void Dump()
        {
            throw new NotImplementedException();
        }

        public override Enum GetName()
        {
            throw new NotImplementedException();
        }

        public override void Notify()
        {
            Debug.Assert(pGrid != null);
            pGrid.AlienDestroyed();  // Reduce alien count

            // Update speed dynamically
            Debug.WriteLine($"Alien Destroyed! Speed increased to: {pGrid.GetSpeed()}");
        }
    }
}
*/