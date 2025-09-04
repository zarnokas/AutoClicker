//Simple AutoClicker, to ease the pain of clicking
//Tutorial from http://www.codeproject.com/Articles/15406/Creating-a-Simple-Autoclicker

using System;
using System.Security.Permissions;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics; //needed for mouse clicking

namespace AutoClicker
{
    public partial class Form1 : Form
    {
        Point clickLocation = new Point(0, 0); //create a point to store mouse coordinates
        [DllImport("User32.dll", SetLastError = true)]
        public static extern int SendInput(int nInputs, ref INPUT pInputs, int cbSize);
        //mouse event constants
        const int MOUSEEVENTF_LEFTDOWN = 2;
        const int MOUSEEVENTF_LEFTUP = 4;
        //input type constant
        const int INPUT_MOUSE = 0;
        int timeInterval = 1;
        int intDuration = 0;
        int clickCap = 0;
        bool durationSet = false;
        bool capSet = false;
        bool keepClicking = true;
        int failSafe = 0;
        
        //Initialise form
        public Form1()
        {
            InitializeComponent();
            this.KeyDown += new KeyEventHandler(keyListener);
        }

        //Create mouseinput object
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public int mouseData;
            public int dwFlags;
            public int time;
            public IntPtr dwExtraInfo;
        }

        //Create input object
        public struct INPUT
        {
            public uint type;
            public MOUSEINPUT mi;
        };

        //Get mouse cursor location
        private void getMousePoint()
        {
            clickLocation = Cursor.Position; //get mouse location
            Cursor.Position = clickLocation; //Set mouse position
        }

        //Set interva at which to click
        private void setInterval()
        {
            timeInterval = Convert.ToInt32(numInterval.Value);//get value from user input and store it
            timerClick.Interval = timeInterval;//set timer interval
            lblInterval.Text = "Interval: " + timeInterval.ToString();//update label to reflect changes
        }

        //actual mouse click
        private void clickMouse()
        {
            Cursor.Position = clickLocation; //Set mouse position(in case it wasnt set before)
            //Set up input structure
            INPUT i = new INPUT();
            i.type = INPUT_MOUSE;
            i.mi.dx = 0;
            i.mi.dy = 0;
            i.mi.dwFlags = MOUSEEVENTF_LEFTDOWN;
            i.mi.dwExtraInfo = IntPtr.Zero;
            i.mi.mouseData = 0;
            i.mi.time = 0;
            SendInput(1, ref i, Marshal.SizeOf(i)); //Send input (as mouseDown)
            i.mi.dwFlags = MOUSEEVENTF_LEFTUP;
            SendInput(1, ref i, Marshal.SizeOf(i)); //Send input again (as mousUp)
            //check click cap 
            if(capSet==true)
            {
                if(clickCap >=1)//if cap is set and more than 0 click
                {
                    clickCap = clickCap - 1;
                }
                else //else stop clicking
                {
                    capSet = false;
                    keepClicking = false;
                    lblClick.Text = "Click cap: not set";
                }
            }
            
        }//end of mouse click

        //Key listener for shortcut buttons
        private void keyListener(object sender, KeyEventArgs e)
        {
            switch (e.KeyData)
            {
                case Keys.F9:
                    getMousePoint();//get mouse coordinates
                    lblPos.Text = "Position :" + clickLocation.ToString();//update label
                    break;

                case Keys.F10:
                    keepClicking = true;
                    if (durationSet == true)
                    {
                        timerDuration.Start();
                    }
                    timerFailsafe.Start();//start failsafe
                    timerClick.Start(); //Start timer and start clicking
                    break;

                case Keys.F11:
                    keepClicking = false;
                    timerDuration.Stop();
                    timerClick.Stop(); //Stop clicking
                    failsafeDone();
                    intDuration = 0;
                    break;
            }
            e.Handled = false;
        }//end of keylistener

        private void timerDuration_Tick(object sender, EventArgs e)
        {
            if (durationSet == true)
            {
                if (intDuration >= 1)
                {
                    intDuration = intDuration - 1;
                }
                else if (intDuration <= 0)
                {
                    timerClick.Stop();
                    timerDuration.Stop();
                    durationSet = false;
                    lblDuration.Text = "Duration: not set";
                }
            }
        }//end of duration timer

        private void timerClick_Tick(object sender, EventArgs e)
        {
            if (keepClicking == true)
            {
                clickMouse(); //click
            }
            else
            {
                timerClick.Stop();
            }
        }//end of click timer

        private void timerFailsafe_Tick(object sender, EventArgs e)
        {
            if (failSafe >= 121)
            {
                failsafeDone();
            }
            else
            {
                failSafe = failSafe + 1;
            }
        }//end of failsafe timer

        //failsafe reset
        public void failsafeDone()
        {
            timerFailsafe.Stop();
            failSafe = 0;
            timerClick.Stop();
            timerDuration.Stop();
            capSet = false;
            keepClicking = false;
            durationSet = false;
            lblClick.Text = "Click cap: not set";
            lblDuration.Text = "Duration: not set";

        }//end of failsafe 

        private void btnGet_Click(object sender, EventArgs e)
        {
            getMousePoint();
            lblPos.Text = "Position :" + clickLocation.ToString();
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            setInterval();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            keepClicking = true;
            if (durationSet == true)//check if duration is set
            {
                timerDuration.Start();
            }
            timerFailsafe.Start();
            timerClick.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            //set clicking as false and stop all the timers
            keepClicking = false;
            timerDuration.Stop();
            timerClick.Stop();
            failsafeDone();
            intDuration = 0;//reset duration
        }

        private void btnDuration_Click(object sender, EventArgs e)
        {
            intDuration = Convert.ToInt32(numDuration.Value);
            if(intDuration == 0)//check if duration was se to 0
            {
                durationSet = false;
            }
            else //id duration is more than 0 set it and update label
            {
                durationSet = true;
                lblDuration.Text = "Duration set to: " + intDuration.ToString() + "s";
                capSet = false;
            }
        }

        private void btnSetClickCap_Click(object sender, EventArgs e)
        {
            capSet = true;
            durationSet = false;
            clickCap = Convert.ToInt32(numClickTimes.Value);
            lblClick.Text ="Click cap: "+clickCap.ToString();
        }

        private void btnRemoveDuration_Click(object sender, EventArgs e)
        {
            durationSet = false;
            lblDuration.Text = "Duration: not set";
        }

        private void btnRemoveCap_Click(object sender, EventArgs e)
        {
            capSet = false;
            lblClick.Text = "Click cap: not set";
        }


    }
}
