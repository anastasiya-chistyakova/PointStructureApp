using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace PointStructureApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Демонстрация работы со структурой Point
            DemonstratePointStructure();
        }

        private void DemonstratePointStructure()
        {
            // Способ 1: Создание объекта структуры с использованием оператора new
            Point p1 = new Point();
            p1.X = 10;
            p1.Y = 20;

            // Способ 2: Создание объекта структуры без использования new
            Point p2; 
            p2.X = 30; 
            p2.Y = 40;

            // Вывод координат обеих точек
            AppendToLog("=== Начальные координаты ===");
            AppendToLog(p1.PrintCoordinates());
            AppendToLog(p2.PrintCoordinates());

            // Демонстрация работы метода Move для p1
            AppendToLog("\n=== После перемещения точки p1 на (5, -3) ===");
            p1.Move(5, -3);
            AppendToLog(p1.PrintCoordinates());

            // Демонстрация работы метода Move для p2
            AppendToLog("\n=== После перемещения точки p2 на (-2, 7) ===");
            p2.Move(-2, 7);
            AppendToLog(p2.PrintCoordinates());

            // Демонстрация копирования структуры (по значению)
            AppendToLog("\n=== Демонстрация копирования структуры ===");
            Point p3 = p1; // Копирование по значению
            AppendToLog($"Исходная точка p1: {p1.PrintCoordinates()}");
            AppendToLog($"Копия p3: {p3.PrintCoordinates()}");

            p3.Move(100, 100);
            AppendToLog($"После изменения p3: {p3.PrintCoordinates()}");
            AppendToLog($"Исходная p1 осталась неизменной: {p1.PrintCoordinates()}");
            AppendToLog("(Структуры копируются по значению, поэтому p1 не изменилась)");
        }

        private void AppendToLog(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => AppendToLog(message)));
                return;
            }

            txtLog.AppendText(message + Environment.NewLine);
        }

        private void btnShowDemo_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
            DemonstratePointStructure();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }
    }

    public struct Point
    {

        public int X;
        public int Y;


        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
        public void Move(int deltaX, int deltaY)
        {
            X += deltaX;
            Y += deltaY;
        }
        public string PrintCoordinates()
        {
            return $"Точка: ({X}, {Y})";
        }
        public override string ToString()
        {
            return PrintCoordinates();
        }
    }
}