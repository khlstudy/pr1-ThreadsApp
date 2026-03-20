using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThreadsApp
{
    public partial class Form1 : Form
    {
        private int maxThreads;
        private int currentThreads = 0;
        private readonly object lockObj = new object();
        private int customThreadCounter = 0; // для нумерації власних потоків

        public Form1()
        {
            InitializeComponent();
            maxThreads = (int)numericUpDown1.Value;

            this.MouseDown += Form1_MouseDown;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            maxThreads = (int)numericUpDown1.Value;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            bool canStart = false;
            int myCustomId = 0;

            lock (lockObj)
            {
                if (currentThreads < maxThreads)
                {
                    currentThreads++;
                    customThreadCounter++;
                    myCustomId = customThreadCounter;
                    canStart = true;
                    UpdateStatus();
                }
            }

            if (!canStart) return;

            bool ascending = e.Button == MouseButtons.Right;

            // Створення потоку з власним CustomId і Name
            Thread t = new Thread(() => DrawRow(e.Location, ascending, myCustomId));
            t.IsBackground = true;
            t.Name = ascending ? $"Ascending Thread {myCustomId}" : $"Descending Thread {myCustomId}";
            t.Start();
        }
        private void DrawRow(Point location, bool ascending, int customId)
        {
            Label lbl = CreateLabel(location);

            int start = ascending ? 1 : 20;
            int step = ascending ? 1 : -1;
            int end = ascending ? 20 : 1;

            string threadName = Thread.CurrentThread.Name;

            // Вивід старту в ListBox
            this.Invoke(new Action(() =>
            {
                listBoxThreads.Items.Add($"{threadName} started (CustomId {customId})");
            }));

            string text = "";
            for (int i = start; ascending ? i <= end : i >= end; i += step)
            {
                text += i + " ";
                this.Invoke(new Action(() =>
                {
                    lbl.Text = text;
                }));
                Thread.Sleep(200);
            }

            // Вивід завершення в ListBox
            this.Invoke(new Action(() =>
            {
                listBoxThreads.Items.Add($"{threadName} finished (CustomId {customId})");
            }));

            lock (lockObj)
            {
                currentThreads--;
                UpdateStatus();
            }
        }

        private Label CreateLabel(Point location)
        {
            Label lbl = new Label();
            lbl.AutoSize = true;

            int offsetY;
            lock (lockObj)
            {
                offsetY = currentThreads * 20;
            }

            lbl.Location = new Point(location.X, location.Y + offsetY);
            lbl.Font = new Font("Arial", 10, FontStyle.Bold);

            this.Invoke(new Action(() =>
            {
                this.Controls.Add(lbl);
            }));

            return lbl;
        }

        private void UpdateStatus()
        {
            if (labelStatus.InvokeRequired)
            {
                labelStatus.Invoke(new Action(UpdateStatus));
            }
            else
            {
                labelStatus.Text = $"Active threads: {currentThreads}/{maxThreads}";
            }
        }
    }
}
