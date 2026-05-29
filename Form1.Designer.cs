using System.Drawing;
using System.Windows.Forms;

namespace Lab16_Variant12
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl          = new TabControl();
            tabControl.Location = new Point(8, 44);
            tabControl.Size     = new Size(740, 480);
            tabControl.Font     = new Font("Tahoma", 9.5f);

            tab1 = new TabPage("1. Конструктори");
            tab2 = new TabPage("2. Властивості");
            tab3 = new TabPage("3. Перевантаження");
            tab4 = new TabPage("4. Порівняння");
            tab5 = new TabPage("5. Статичні члени");
            tabControl.TabPages.AddRange(new TabPage[] { tab1, tab2, tab3, tab4, tab5 });

            lblCounter = new Label
            {
                Location  = new Point(8, 14),
                Size      = new Size(740, 22),
                Font      = new Font("Tahoma", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                Text      = "Створено об'єктів TimeClass: 0"
            };

            // ════════════════════════════════════════════════════
            // ВКЛАДКА 1 — КОНСТРУКТОРИ
            // Макет рядка вводу:
            //  [год:] [NUD 80px] [   ] [хв:] [NUD 80px] [   ] [с:] [NUD 80px]
            //    16     52              160     192               300    326
            // ════════════════════════════════════════════════════
            tab1.Controls.Add(Hdr("Демонстрація трьох конструкторів класу TimeClass", 12));

            // Ctor 1
            tab1.Controls.Add(Lbl("Конструктор 1:  TimeClass()  —  час 00:00:00", 16, 50));
            btnCtor1 = Btn("Створити ▶", 16, 74);
            btnCtor1.Click += btnCtor1_Click;
            tab1.Controls.Add(btnCtor1);

            // Ctor 2
            tab1.Controls.Add(Lbl("Конструктор 2:  TimeClass( год, хв )", 16, 124));
            tab1.Controls.Add(Lbl("год:", 16, 152)); nudH2 = Nud(0, 23, 52, 150); tab1.Controls.Add(nudH2);
            tab1.Controls.Add(Lbl("хв:",  148, 152)); nudM2 = Nud(0, 59, 180, 150); tab1.Controls.Add(nudM2);
            btnCtor2 = Btn("Створити ▶", 16, 182);
            btnCtor2.Click += btnCtor2_Click;
            tab1.Controls.Add(btnCtor2);

            // Ctor 3
            tab1.Controls.Add(Lbl("Конструктор 3:  TimeClass( год, хв, с )", 16, 232));
            tab1.Controls.Add(Lbl("год:", 16,  260)); nudH3 = Nud(0, 23, 52,  258); tab1.Controls.Add(nudH3);
            tab1.Controls.Add(Lbl("хв:",  148, 260)); nudM3 = Nud(0, 59, 180, 258); tab1.Controls.Add(nudM3);
            tab1.Controls.Add(Lbl("с:",   280, 260)); nudS3 = Nud(0, 59, 300, 258); tab1.Controls.Add(nudS3);
            btnCtor3 = Btn("Створити ▶", 16, 290);
            btnCtor3.Click += btnCtor3_Click;
            tab1.Controls.Add(btnCtor3);

            lblResCtor = ResLbl(16, 338, 690, 100);
            tab1.Controls.Add(lblResCtor);

            // ════════════════════════════════════════════════════
            // ВКЛАДКА 2 — ВЛАСТИВОСТІ
            // ════════════════════════════════════════════════════
            tab2.Controls.Add(Hdr("Властивості: Hours, Minutes, Seconds, TotalSeconds", 12));

            btnShowProps = Btn("Показати властивості ▶", 16, 50);
            btnShowProps.Width = 215;
            btnShowProps.Click += btnShowProps_Click;
            tab2.Controls.Add(btnShowProps);

            btnNow = Btn("Системний час  Now() ▶", 245, 50);
            btnNow.Width = 210;
            btnNow.Click += btnNow_Click;
            tab2.Controls.Add(btnNow);

            tab2.Controls.Add(Lbl("Змінити властивості вручну:", 16, 102));
            tab2.Controls.Add(Lbl("год:", 16,  130)); nudPropH = Nud(0, 23, 52,  128); tab2.Controls.Add(nudPropH);
            tab2.Controls.Add(Lbl("хв:",  148, 130)); nudPropM = Nud(0, 59, 180, 128); tab2.Controls.Add(nudPropM);
            tab2.Controls.Add(Lbl("с:",   280, 130)); nudPropS = Nud(0, 59, 300, 128); tab2.Controls.Add(nudPropS);

            btnSetProps = Btn("Встановити ▶", 16, 162);
            btnSetProps.Click += btnSetProps_Click;
            tab2.Controls.Add(btnSetProps);

            lblResProps = ResLbl(16, 210, 690, 230);
            tab2.Controls.Add(lblResProps);

            // ════════════════════════════════════════════════════
            // ВКЛАДКА 3 — ПЕРЕВАНТАЖЕННЯ Add
            // ════════════════════════════════════════════════════
            tab3.Controls.Add(Hdr("Перевантаження методу Add  (3 версії)", 12));

            // Add(sec)
            tab3.Controls.Add(Lbl("Add( секунди ) — перевантаження 1:", 16, 50));
            tab3.Controls.Add(Lbl("сек:", 16, 78));
            nudAddSec = new NumericUpDown
            {
                Minimum = -86400, Maximum = 86400,
                Location = new System.Drawing.Point(56, 76),
                Size = new System.Drawing.Size(100, 24),
                Font = new Font("Tahoma", 10f)
            };
            tab3.Controls.Add(nudAddSec);
            btnAddSec = Btn("Add(сек) ▶", 172, 72);
            btnAddSec.Click += btnAddSec_Click;
            tab3.Controls.Add(btnAddSec);

            // Add(TimeClass) / Add(h,m,s)
            tab3.Controls.Add(Lbl("Add( TimeClass )  та  Add( год, хв, с ) — перевантаження 2 і 3:", 16, 122));
            tab3.Controls.Add(Lbl("год:", 16,  150)); nudAddH = Nud(0, 23, 52,  148); tab3.Controls.Add(nudAddH);
            tab3.Controls.Add(Lbl("хв:",  148, 150)); nudAddM = Nud(0, 59, 180, 148); tab3.Controls.Add(nudAddM);
            tab3.Controls.Add(Lbl("с:",   280, 150)); nudAddS = Nud(0, 59, 300, 148); tab3.Controls.Add(nudAddS);

            btnAddTime = Btn("Add(TimeClass) ▶", 16, 182);
            btnAddTime.Width = 175;
            btnAddTime.Click += btnAddTime_Click;
            tab3.Controls.Add(btnAddTime);

            btnAddHMS = Btn("Add(г,хв,с) ▶", 205, 182);
            btnAddHMS.Width = 145;
            btnAddHMS.Click += btnAddHMS_Click;
            tab3.Controls.Add(btnAddHMS);

            lblResMethods = ResLbl(16, 232, 690, 210);
            tab3.Controls.Add(lblResMethods);

            // ════════════════════════════════════════════════════
            // ВКЛАДКА 4 — ПОРІВНЯННЯ
            // ════════════════════════════════════════════════════
            tab4.Controls.Add(Hdr("Порівняння двох об'єктів  +  деконструктор", 12));

            tab4.Controls.Add(Lbl("Час  T1:", 16, 50));
            tab4.Controls.Add(Lbl("год:", 16,  78)); nudCmp1H = Nud(0, 23, 52,  76); tab4.Controls.Add(nudCmp1H);
            tab4.Controls.Add(Lbl("хв:",  148, 78)); nudCmp1M = Nud(0, 59, 180, 76); tab4.Controls.Add(nudCmp1M);
            tab4.Controls.Add(Lbl("с:",   280, 78)); nudCmp1S = Nud(0, 59, 300, 76); tab4.Controls.Add(nudCmp1S);

            tab4.Controls.Add(Lbl("Час  T2:", 16, 120));
            tab4.Controls.Add(Lbl("год:", 16,  148)); nudCmp2H = Nud(0, 23, 52,  146); tab4.Controls.Add(nudCmp2H);
            tab4.Controls.Add(Lbl("хв:",  148, 148)); nudCmp2M = Nud(0, 59, 180, 146); tab4.Controls.Add(nudCmp2M);
            tab4.Controls.Add(Lbl("с:",   280, 148)); nudCmp2S = Nud(0, 59, 300, 146); tab4.Controls.Add(nudCmp2S);

            btnCompare = Btn("Порівняти ▶", 16, 182);
            btnCompare.Click += btnCompare_Click;
            tab4.Controls.Add(btnCompare);

            lblResCmp = ResLbl(16, 228, 690, 170);
            tab4.Controls.Add(lblResCmp);

            lblDeconstruct = new Label
            {
                Location  = new Point(16, 406),
                Size      = new Size(690, 24),
                Font      = new Font("Consolas", 9.5f),
                ForeColor = Color.DarkSlateBlue,
                Text      = ""
            };
            tab4.Controls.Add(lblDeconstruct);

            // ════════════════════════════════════════════════════
            // ВКЛАДКА 5 — СТАТИЧНІ ЧЛЕНИ
            // ════════════════════════════════════════════════════
            tab5.Controls.Add(Hdr("Статичні члени:  ObjectCount,  Now(),  FromSeconds()", 12));

            tab5.Controls.Add(Lbl("ObjectCount — лічильник об'єктів (відображається у верхньому рядку форми)", 16, 50));

            btnStaticNow = Btn("Now()  — поточний час ▶", 16, 80);
            btnStaticNow.Width = 230;
            btnStaticNow.Click += btnStaticNow_Click;
            tab5.Controls.Add(btnStaticNow);

            tab5.Controls.Add(Lbl("FromSeconds( N ) — перетворити секунди в час:", 16, 132));
            tab5.Controls.Add(Lbl("сек:", 16, 160));
            nudFromSec = new NumericUpDown
            {
                Minimum = 0, Maximum = 86399,
                Location = new System.Drawing.Point(56, 158),
                Size = new System.Drawing.Size(110, 24),
                Font = new Font("Tahoma", 10f)
            };
            tab5.Controls.Add(nudFromSec);
            tab5.Controls.Add(Lbl("(0 – 86399)", 172, 161));

            btnFromSec = Btn("FromSeconds ▶", 16, 196);
            btnFromSec.Click += btnFromSec_Click;
            tab5.Controls.Add(btnFromSec);

            lblResStatic = ResLbl(16, 244, 690, 180);
            tab5.Controls.Add(lblResStatic);

            // ════════════════════════════════════════════════════
            // ФОРМА
            // ════════════════════════════════════════════════════
            this.Text            = "Лабораторна робота №16 — Варіант 12 — Клас Time";
            this.ClientSize      = new Size(758, 534);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Font            = new Font("Tahoma", 9f);
            this.BackColor       = Color.WhiteSmoke;
            this.Controls.Add(lblCounter);
            this.Controls.Add(tabControl);
        }

        // ── Фабричні методи ─────────────────────────────────────
        private Label Hdr(string text, int y) => new Label
        {
            Text      = text,
            Location  = new Point(16, y),
            Size      = new Size(700, 26),
            Font      = new Font("Tahoma", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 80, 160)
        };

        private Label Lbl(string text, int x, int y) => new Label
        {
            Text      = text,
            Location  = new Point(x, y),
            Size      = new Size(text.Length * 7 + 16, 22),
            Font      = new Font("Tahoma", 9f),
            TextAlign = ContentAlignment.MiddleLeft
        };

        private Button Btn(string text, int x, int y) => new Button
        {
            Text      = text,
            Location  = new Point(x, y),
            Size      = new Size(160, 32),
            Font      = new Font("Tahoma", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(30, 80, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        // Стандартний NUD 80px — достатньо для чисел 0–86399
        private NumericUpDown Nud(int min, int max, int x, int y) => new NumericUpDown
        {
            Minimum  = min,
            Maximum  = max,
            Location = new Point(x, y),
            Size     = new Size(80, 24),
            Font     = new Font("Tahoma", 10f)
        };

        private Label ResLbl(int x, int y, int w, int h) => new Label
        {
            Text        = "",
            Location    = new Point(x, y),
            Size        = new Size(w, h),
            Font        = new Font("Consolas", 9.5f),
            ForeColor   = Color.DarkGreen,
            AutoSize    = false,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor   = Color.White,
            Padding     = new Padding(6)
        };

        // ── Поля форми ───────────────────────────────────────────
        private TabControl    tabControl;
        private TabPage       tab1, tab2, tab3, tab4, tab5;
        private Label         lblCounter;

        private Button        btnCtor1, btnCtor2, btnCtor3;
        private NumericUpDown nudH2, nudM2, nudH3, nudM3, nudS3;
        private Label         lblResCtor;

        private Button        btnShowProps, btnNow, btnSetProps;
        private NumericUpDown nudPropH, nudPropM, nudPropS;
        private Label         lblResProps;

        private Button        btnAddSec, btnAddTime, btnAddHMS;
        private NumericUpDown nudAddSec, nudAddH, nudAddM, nudAddS;
        private Label         lblResMethods;

        private Button        btnCompare;
        private NumericUpDown nudCmp1H, nudCmp1M, nudCmp1S;
        private NumericUpDown nudCmp2H, nudCmp2M, nudCmp2S;
        private Label         lblResCmp, lblDeconstruct;

        private Button        btnStaticNow, btnFromSec;
        private NumericUpDown nudFromSec;
        private Label         lblResStatic;
    }
}
