using System;
using System.Diagnostics;

namespace SE456
{
    class FontChangeCmd : Command
    {
        public FontChangeCmd(Font.Name _FontName)
        {
            Debug.Assert(_FontName!=null);
            this.pFont = FontMan.Find(_FontName);


        }

        public override void Execute(float deltaTime)
        {
            if (pFont != null)
            {
                pFont.UpdateMessage("hi");
                TimerEventMan.Add(TimerEvent.Name.FontChange, this, 3.7f);
            }
            else
            {
                Debug.WriteLine("Font not found!");
            }

        }


        private Font pFont;
        
    }
}