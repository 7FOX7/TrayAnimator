using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Versioning;
using System.Text;
using System.Windows.Forms; 
using Timer = System.Windows.Forms.Timer;

namespace TrayAnimator.App
{
    internal class TrayApplicationContext : ApplicationContext
    {
        private Timer animateTimer = new Timer(); 
        private NotifyIcon notifyIcon;
        private List<Icon> icons; 
        private int currentIconIndex = 0;

        public TrayApplicationContext()
        {
            notifyIcon = new NotifyIcon
            {
                Icon = new Icon("Resources/cat0.ico"),
                ContextMenuStrip = new ContextMenuStrip(),
                Visible = true
            };

            // add an exit item to the context menu strip
            notifyIcon.ContextMenuStrip.Items.Add(new ToolStripMenuItem("Exit", null, Exit));

            // create a list of icons to animate the tray icon
            icons = new List<Icon>
            {
                new Icon("Resources/cat0.ico"),
                new Icon("Resources/cat1.ico"),
                new Icon("Resources/cat2.ico"),
                new Icon("Resources/cat3.ico"), 
                new Icon("Resources/cat4.ico")
            };

            SetAnimation(); 
        }
        
        private void Exit(object sender, EventArgs e)
        {
            notifyIcon.Visible = false;
            // stop the timer when exiting the application
            animateTimer.Stop(); 
            Application.Exit();
        }

        private void SetAnimation()
        {
            animateTimer.Interval = 100;
            // add the AnimateIcon method to the Tick event of the timer (this will be called every time the timer ticks)
            animateTimer.Tick += AnimateIcon;
            animateTimer.Start(); 
        }

        private void AnimateIcon(object sender, EventArgs e)
        {
            notifyIcon.Icon = icons[currentIconIndex];
            currentIconIndex = (currentIconIndex + 1) % icons.Count; // loop back to the first icon after the last one
        }
    }
}