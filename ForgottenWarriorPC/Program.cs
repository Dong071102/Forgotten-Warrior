#nullable disable
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace ForgottenWarriorPC;

internal static class Program
{
    [DllImport("winmm.dll")]
    private static extern uint timeBeginPeriod(uint uPeriod);

    [DllImport("winmm.dll")]
    private static extern uint timeEndPeriod(uint uPeriod);

    [STAThread]
    private static void Main(string[] args)
    {
        timeBeginPeriod(1);
        try
        {
            if (args.Length >= 2 && args[0] == "--smoke-test")
            {
                RunSmokeTest(args[1]);
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
        finally
        {
            timeEndPeriod(1);
        }
    }

    private static void RunSmokeTest(string outDir)
    {
        Directory.CreateDirectory(outDir);
        JAudioClip.Muted = true;

        var midlet = new DefaultMidlet();
        var display = new JDisplay();
        var gs = new GameScreen();
        gs.UpdateFrontBufferOnRepaint = true;
        midlet.gs = gs;
        gs._init(midlet, display);
        display.setCurrent(gs);

        void SaveFrame(string name)
        {
            lock (gs.FrameLock)
            {
                gs.FrontBuffer.Save(Path.Combine(outDir, name));
            }
            Console.WriteLine($"Saved {name}: screen={gs.screen} state={gs.state} m_mode={gs.m_mode} p_mode={gs.p_mode} stage={gs.stage} hp={gs.h_hp}/{gs.h_max_hp} pos=({gs.h_x},{gs.h_y})");
        }

        void Press(int key, int holdMs = 150, int afterMs = 350)
        {
            gs.keyPressed(key);
            Thread.Sleep(holdMs);
            gs.keyReleased(key);
            Thread.Sleep(afterMs);
        }

        // Wait for splash/logo to settle
        Thread.Sleep(600);
        SaveFrame("01_splash.png");

        // Wait or press to reach main menu
        Thread.Sleep(2500);
        SaveFrame("02_menu.png");

        // Start new game (press fire / -5)
        Press(-5, 150, 800);
        SaveFrame("03_after_start.png");

        // Press fire/skip to advance through intro/slot selection into gameplay
        for (int i = 0; i < 6; i++)
        {
            if (gs.screen == 10 && gs.p_mode == 2) break;
            Press(-5, 100, 400);
            if (gs.screen != 10 || gs.p_mode != 2)
                Press(-7, 100, 400);
        }
        Thread.Sleep(500);
        SaveFrame("04_gameplay_start.png");

        // Move right and attack
        gs.keyPressed(-4);
        Thread.Sleep(600);
        gs.keyReleased(-4);
        Thread.Sleep(200);
        Press(-5, 120, 250);
        SaveFrame("05_gameplay_action.png");
    }
}
