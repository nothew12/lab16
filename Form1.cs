using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab16_Variant12
{
    public partial class Form1 : Form
    {
        // Поточний об'єкт TimeClass для демонстрації
        private TimeClass _current = new TimeClass();

        public Form1()
        {
            InitializeComponent();
            RefreshCounter();
        }

        // ════════════════════════════════════════════════════════
        // КОНСТРУКТОРИ — вкладка 1
        // ════════════════════════════════════════════════════════

        /// Конструктор 1: TimeClass()
        private void btnCtor1_Click(object sender, EventArgs e)
        {
            _current = new TimeClass();
            ShowResult(lblResCtor,
                $"Конструктор 1 (без параметрів)\nРезультат: {_current}",
                true);
            RefreshCounter();
        }

        /// Конструктор 2: TimeClass(h, m)
        private void btnCtor2_Click(object sender, EventArgs e)
        {
            try
            {
                int h = (int)nudH2.Value;
                int m = (int)nudM2.Value;
                _current = new TimeClass(h, m);
                ShowResult(lblResCtor,
                    $"Конструктор 2 (год, хв)\nРезультат: {_current}",
                    true);
                RefreshCounter();
            }
            catch (Exception ex)
            {
                ShowResult(lblResCtor, $"Помилка: {ex.Message}", false);
            }
        }

        /// Конструктор 3: TimeClass(h, m, s)
        private void btnCtor3_Click(object sender, EventArgs e)
        {
            try
            {
                int h = (int)nudH3.Value;
                int m = (int)nudM3.Value;
                int s = (int)nudS3.Value;
                _current = new TimeClass(h, m, s);
                ShowResult(lblResCtor,
                    $"Конструктор 3 (год, хв, с)\nРезультат: {_current}",
                    true);
                RefreshCounter();
            }
            catch (Exception ex)
            {
                ShowResult(lblResCtor, $"Помилка: {ex.Message}", false);
            }
        }

        // ════════════════════════════════════════════════════════
        // ВЛАСТИВОСТІ — вкладка 2
        // ════════════════════════════════════════════════════════

        /// Показати поточні властивості
        private void btnShowProps_Click(object sender, EventArgs e)
        {
            ShowResult(lblResProps,
                $"Поточний час: {_current}\n" +
                $"Hours   = {_current.Hours}\n" +
                $"Minutes = {_current.Minutes}\n" +
                $"Seconds = {_current.Seconds}\n" +
                $"TotalSeconds = {_current.TotalSeconds}\n" +
                $"ToLongString: {_current.ToLongString()}",
                true);
        }

        /// Змінити властивості вручну
        private void btnSetProps_Click(object sender, EventArgs e)
        {
            try
            {
                _current.Hours   = (int)nudPropH.Value;
                _current.Minutes = (int)nudPropM.Value;
                _current.Seconds = (int)nudPropS.Value;
                ShowResult(lblResProps,
                    $"Властивості змінено.\nНовий час: {_current}",
                    true);
            }
            catch (Exception ex)
            {
                ShowResult(lblResProps, $"Помилка: {ex.Message}", false);
            }
        }

        /// Поточний системний час (статичний метод Now)
        private void btnNow_Click(object sender, EventArgs e)
        {
            _current = TimeClass.Now();
            ShowResult(lblResProps,
                $"Системний час (статичний метод Now):\n{_current.ToLongString()}",
                true);
        }

        // ════════════════════════════════════════════════════════
        // МЕТОДИ / ПЕРЕВАНТАЖЕННЯ — вкладка 3
        // ════════════════════════════════════════════════════════

        /// Add(seconds) — перевантаження 1
        private void btnAddSec_Click(object sender, EventArgs e)
        {
            try
            {
                int sec = (int)nudAddSec.Value;
                TimeClass result = _current.Add(sec);
                ShowResult(lblResMethods,
                    $"Add({sec} с)\n" +
                    $"До:     {_current}\n" +
                    $"Після:  {result}",
                    true);
            }
            catch (Exception ex) { ShowResult(lblResMethods, ex.Message, false); }
        }

        /// Add(TimeClass) — перевантаження 2
        private void btnAddTime_Click(object sender, EventArgs e)
        {
            try
            {
                int h = (int)nudAddH.Value;
                int m = (int)nudAddM.Value;
                int s = (int)nudAddS.Value;
                TimeClass toAdd = new TimeClass(h, m, s);
                TimeClass result = _current.Add(toAdd);
                ShowResult(lblResMethods,
                    $"Add(TimeClass: {toAdd})\n" +
                    $"До:     {_current}\n" +
                    $"Після:  {result}",
                    true);
            }
            catch (Exception ex) { ShowResult(lblResMethods, ex.Message, false); }
        }

        /// Add(h, m, s) — перевантаження 3
        private void btnAddHMS_Click(object sender, EventArgs e)
        {
            try
            {
                int h = (int)nudAddH.Value;
                int m = (int)nudAddM.Value;
                int s = (int)nudAddS.Value;
                TimeClass result = _current.Add(h, m, s);
                ShowResult(lblResMethods,
                    $"Add({h}г, {m}хв, {s}с)\n" +
                    $"До:     {_current}\n" +
                    $"Після:  {result}",
                    true);
            }
            catch (Exception ex) { ShowResult(lblResMethods, ex.Message, false); }
        }

        // ════════════════════════════════════════════════════════
        // ПОРІВНЯННЯ — вкладка 4
        // ════════════════════════════════════════════════════════

        private void btnCompare_Click(object sender, EventArgs e)
        {
            try
            {
                int h1 = (int)nudCmp1H.Value, m1 = (int)nudCmp1M.Value, s1 = (int)nudCmp1S.Value;
                int h2 = (int)nudCmp2H.Value, m2 = (int)nudCmp2M.Value, s2 = (int)nudCmp2S.Value;

                TimeClass t1 = new TimeClass(h1, m1, s1);
                TimeClass t2 = new TimeClass(h2, m2, s2);

                int cmp  = t1.CompareTo(t2);
                bool eq  = t1.Equals(t2);
                int diff = t1.Subtract(t2);

                string relation = cmp == 0 ? "=" : (cmp > 0 ? ">" : "<");

                ShowResult(lblResCmp,
                    $"T1 = {t1}\nT2 = {t2}\n\n" +
                    $"T1 {relation} T2\n" +
                    $"Рівні: {(eq ? "так" : "ні")}\n" +
                    $"Різниця: {diff} с  ({TimeClass.FromSeconds(diff)})",
                    true);

                // Деконструктор
                var (dh, dm, ds) = t1;
                lblDeconstruct.Text = $"Деконструктор T1: год={dh}, хв={dm}, с={ds}";
            }
            catch (Exception ex) { ShowResult(lblResCmp, ex.Message, false); }
        }

        // ════════════════════════════════════════════════════════
        // СТАТИЧНІ ЧЛЕНИ — вкладка 5
        // ════════════════════════════════════════════════════════

        private void btnStaticNow_Click(object sender, EventArgs e)
        {
            TimeClass now = TimeClass.Now();
            ShowResult(lblResStatic,
                $"TimeClass.Now() = {now.ToLongString()}",
                true);
            RefreshCounter();
        }

        private void btnFromSec_Click(object sender, EventArgs e)
        {
            int sec = (int)nudFromSec.Value;
            TimeClass t = TimeClass.FromSeconds(sec);
            ShowResult(lblResStatic,
                $"TimeClass.FromSeconds({sec})\n= {t.ToLongString()}",
                true);
            RefreshCounter();
        }

        // ════════════════════════════════════════════════════════
        // ДОПОМІЖНІ МЕТОДИ
        // ════════════════════════════════════════════════════════

        private void ShowResult(Label lbl, string text, bool success)
        {
            lbl.Text      = text;
            lbl.ForeColor = success ? Color.DarkGreen : Color.Crimson;
        }

        private void RefreshCounter()
        {
            lblCounter.Text = $"Створено об'єктів TimeClass: {TimeClass.ObjectCount}";
        }
    }
}
