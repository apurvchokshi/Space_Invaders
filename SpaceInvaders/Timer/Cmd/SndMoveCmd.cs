using System;
using System.Diagnostics;

namespace SE456
{
    class SndMoveCmd : Command
    {
        public SndMoveCmd(IrrKlang.ISoundEngine pEng, IrrKlang.ISoundSource _pSnd0, IrrKlang.ISoundSource _pSnd1, IrrKlang.ISoundSource _pSnd2, IrrKlang.ISoundSource _pSnd3) {
            Debug.Assert(pEng != null);
            this.pSndEngine = pEng;
            this.pSnd0 = _pSnd0;
            this.pSnd1 = _pSnd1;
            this.pSnd2 = _pSnd2;
            this.pSnd3 = _pSnd3;
            this.count = 0;

        }

        public override void Execute(float deltaTime)
        {
            Debug.WriteLine("SmdCmd c:{0}", count);
            pSndEngine.SoundVolume = 0.2f;
            switch(count){
                case 0:
                    pSndEngine.Play2D(pSnd0, false, false, false);

                    Font pWaveMessage = FontMan.Find(Font.Name.WaveDisplay);
                    Debug.Assert(pWaveMessage != null);
                    pWaveMessage.UpdateMessage("WAV-" + count);

                    break;

                case 1:
                    pSndEngine.Play2D(pSnd1, false, false, false);

                    pWaveMessage = FontMan.Find(Font.Name.WaveDisplay);
                    Debug.Assert(pWaveMessage != null);
                    pWaveMessage.UpdateMessage("WAV-" + count);

                    break;

                case 2:
                    pSndEngine.Play2D(pSnd2, false, false, false);

                    pWaveMessage = FontMan.Find(Font.Name.WaveDisplay);
                    Debug.Assert(pWaveMessage != null);
                    pWaveMessage.UpdateMessage("WAV-" + count);

                    break;

                case 3:
                    pSndEngine.Play2D(pSnd3, false, false, false);

                    pWaveMessage = FontMan.Find(Font.Name.WaveDisplay);
                    Debug.Assert(pWaveMessage != null);
                    pWaveMessage.UpdateMessage("WAV-" + count);

                    break;
                default:
                    Debug.Assert(false);
                    break;

                }
                this.count++;
                if (count > 3)
                {
                    this.count = 0;
                }
                TimerEventMan.Add(TimerEvent.Name.SndMove, this, deltaTime);
            }

            
        
        IrrKlang.ISoundEngine pSndEngine;
        IrrKlang.ISoundSource pSnd0;
        IrrKlang.ISoundSource pSnd1;
        IrrKlang.ISoundSource pSnd2;
        IrrKlang.ISoundSource pSnd3;
        int count;
    }
}