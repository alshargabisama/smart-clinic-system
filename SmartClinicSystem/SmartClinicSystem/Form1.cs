using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClinicSystem
{
    public partial class Form1 : Form
    {
        private List<Patient> patients = new List<Patient>();
        private ClinicAlgorithms.PatientMinHeap emergencyHeap = new ClinicAlgorithms.PatientMinHeap();
        private List<Appointment> appointments = new List<Appointment>();

        private ListBox lstDisplay;
        private TextBox txtName, txtID, txtPriority, txtSearch;
        private Label lblStatus;

        // لوحة ألوان طبية أنيقة ومتناسقة
        private readonly Color PrimaryNavy = Color.FromArgb(26, 54, 93);      // كحلي داكن للهيدر
        private readonly Color TealAccent = Color.FromArgb(13, 148, 136);     // فيروزي طبي للأزرار الأساسية
        private readonly Color SoftBg = Color.FromArgb(241, 245, 249);        // خلفية رمادية فاتحة مريحة
        private readonly Color CardBg = Color.White;                          // خلفية البطاقات
        private readonly Color UrgentCoral = Color.FromArgb(225, 29, 72);     // أحمر مرجاني للطوارئ
        private readonly Color GoldAccent = Color.FromArgb(217, 119, 6);      // ذهبي للجدولة

        public Form1()
        {
            InitializeModernUI();
            LoadSampleData();
            RefreshPatientDisplay("INITIAL PATIENT RECORDS (UNSORTED)");
        }

        private void InitializeModernUI()
        {
            this.Text = "Smart Clinic System | Algorithm Design & Analysis";
            this.Size = new Size(980, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SoftBg;
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleMode = AutoScaleMode.None; // يمنع تشوه الأبعاد مع تكبير شاشة ويندوز

            // 1. الشريط العلوي (Header Banner)
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = PrimaryNavy
            };
            Label lblTitle = new Label
            {
                Text = "SMART CLINIC MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(25, 12),
                AutoSize = true
            };
            Label lblSubtitle = new Label
            {
                Text = "Powered by Divide & Conquer (Merge/Quick Sort), Binary Search, Min-Heap & Greedy Algorithms",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(27, 40),
                AutoSize = true
            };
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSubtitle });
            this.Controls.Add(pnlHeader);

            // 2. شاشة عرض البيانات على اليسار (Data Console Card)
            Panel pnlLeftCard = new Panel
            {
                Location = new Point(25, 88),
                Size = new Size(540, 460),
                BackColor = CardBg
            };

            lstDisplay = new ListBox
            {
                Location = new Point(12, 12),
                Size = new Size(516, 436),
                Font = new Font("Consolas", 10.5F),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            pnlLeftCard.Controls.Add(lstDisplay);
            this.Controls.Add(pnlLeftCard);

            // 3. لوحة التحكم على اليمين (Control Panel Card)
            Panel pnlRightCard = new Panel
            {
                Location = new Point(585, 88),
                Size = new Size(355, 460),
                BackColor = CardBg
            };
            this.Controls.Add(pnlRightCard);

            int padX = 18;
            int fullW = 318;

            // --- القسم 1: إضافة مريض ---
            Label lblAdd = CreateSectionLabel("1. ADD NEW PATIENT", padX, 15);
            txtID = new TextBox { PlaceholderText = "ID (e.g. 108)", Location = new Point(padX, 42), Width = 100 };
            txtName = new TextBox { PlaceholderText = "Full Name", Location = new Point(padX + 108, 42), Width = 210 };
            txtPriority = new TextBox { PlaceholderText = "Priority (1=Urgent, 5=Normal)", Location = new Point(padX, 76), Width = 205 };

            Button btnAdd = CreateStyledButton("Add", padX + 213, 74, 105, 30, TealAccent);
            btnAdd.Click += BtnAdd_Click;

            pnlRightCard.Controls.AddRange(new Control[] { lblAdd, txtID, txtName, txtPriority, btnAdd });

            // --- القسم 2: خوارزميات الفرز ---
            Label lblSort = CreateSectionLabel("2. SORTING (DIVIDE & CONQUER)", padX, 122);

            Button btnMergeSort = CreateStyledButton("Sort by Name (Merge Sort)", padX, 148, fullW, 34, PrimaryNavy);
            btnMergeSort.Click += (s, e) =>
            {
                patients = ClinicAlgorithms.MergeSortByName(patients);
                RefreshPatientDisplay("SORTED ALPHABETICALLY VIA MERGE SORT - O(n log n)");
                UpdateStatus("Merge Sort executed! Time Complexity: O(n log n)", TealAccent);
            };

            Button btnQuickSort = CreateStyledButton("Sort by ID (Quick Sort)", padX, 190, fullW, 34, Color.FromArgb(51, 65, 85));
            btnQuickSort.Click += (s, e) =>
            {
                ClinicAlgorithms.QuickSortByID(patients, 0, patients.Count - 1);
                RefreshPatientDisplay("SORTED BY ID VIA QUICK SORT - Avg O(n log n)");
                UpdateStatus("Quick Sort executed! Average: O(n log n) | Worst: O(n^2)", PrimaryNavy);
            };

            pnlRightCard.Controls.AddRange(new Control[] { lblSort, btnMergeSort, btnQuickSort });

            // --- القسم 3: البحث الثنائي ---
            Label lblSearch = CreateSectionLabel("3. FAST LOOKUP (BINARY SEARCH)", padX, 242);
            txtSearch = new TextBox { PlaceholderText = "Enter patient name...", Location = new Point(padX, 270), Width = 205 };
            Button btnSearch = CreateStyledButton("Search", padX + 213, 268, 105, 30, TealAccent);
            btnSearch.Click += BtnSearch_Click;

            pnlRightCard.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch });

            // --- القسم 4: الطوارئ والجدولة ---
            Label lblAdv = CreateSectionLabel("4. EMERGENCY & SCHEDULING", padX, 318);

            Button btnNextEmergency = CreateStyledButton("Call Next Emergency (Min-Heap)", padX, 345, fullW, 36, UrgentCoral);
            btnNextEmergency.Click += BtnNextEmergency_Click;

            Button btnGreedySchedule = CreateStyledButton("Optimize Room Schedule (Greedy)", padX, 390, fullW, 36, GoldAccent);
            btnGreedySchedule.Click += BtnGreedySchedule_Click;

            pnlRightCard.Controls.AddRange(new Control[] { lblAdv, btnNextEmergency, btnGreedySchedule });

            // 4. شريط الحالة السفلي (Status Bar)
            Panel pnlStatus = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                BackColor = Color.FromArgb(226, 232, 240)
            };
            lblStatus = new Label
            {
                Text = "  System Ready. Select an algorithm from the right panel to test.",
                ForeColor = PrimaryNavy,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlStatus.Controls.Add(lblStatus);
            this.Controls.Add(pnlStatus);
        }

        private Label CreateSectionLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TealAccent,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private Button CreateStyledButton(string text, int x, int y, int w, int h, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void UpdateStatus(string message, Color color)
        {
            lblStatus.Text = "  " + message;
            lblStatus.ForeColor = color;
        }

        private void LoadSampleData()
        {
            patients.Add(new Patient(105, "Zaid Ali", 3));
            patients.Add(new Patient(101, "Amal Omar", 1));
            patients.Add(new Patient(109, "Samaa Galal", 4));
            patients.Add(new Patient(102, "Fatima Mohammed", 2));
            patients.Add(new Patient(107, "Khaled Hassan", 5));

            foreach (var p in patients)
                emergencyHeap.Insert(p);

            appointments.Add(new Appointment("Amal Omar", 9, 11));
            appointments.Add(new Appointment("Zaid Ali", 10, 12));
            appointments.Add(new Appointment("Samaa Galal", 11, 13));
            appointments.Add(new Appointment("Khaled Hassan", 12, 14));
            appointments.Add(new Appointment("Fatima Mohammed", 13, 15));
        }

        private void RefreshPatientDisplay(string header)
        {
            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(" " + header);
            lstDisplay.Items.Add(" ===========================================================");
            lstDisplay.Items.Add("  ID    | Patient Name            | Priority (1 = Urgent)");
            lstDisplay.Items.Add(" -----------------------------------------------------------");
            foreach (var p in patients)
            {
                string tag = p.Priority == 1 ? " [CRITICAL]" : "";
                lstDisplay.Items.Add($"  {p.ID,-5} | {p.Name,-23} | {p.Priority}{tag}");
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtID.Text, out int id) && !string.IsNullOrWhiteSpace(txtName.Text) && int.TryParse(txtPriority.Text, out int prio))
            {
                Patient newP = new Patient(id, txtName.Text.Trim(), prio);
                patients.Add(newP);
                emergencyHeap.Insert(newP);
                RefreshPatientDisplay("UPDATED PATIENT LIST (NEW RECORD ADDED)");
                UpdateStatus($"Added {newP.Name} (ID: {newP.ID}) & inserted into Min-Heap!", TealAccent);
                txtID.Clear(); txtName.Clear(); txtPriority.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric ID, Patient Name, and Priority (1-5).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string target = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(target)) return;

            patients = ClinicAlgorithms.MergeSortByName(patients);
            RefreshPatientDisplay("AUTO-SORTED LIST FOR BINARY SEARCH");

            int index = ClinicAlgorithms.BinarySearchByName(patients, target, out int steps);
            if (index != -1)
            {
                lstDisplay.SelectedIndex = index + 4;
                UpdateStatus($"Found '{patients[index].Name}' in just {steps} steps! Complexity: O(log n)", TealAccent);
            }
            else
            {
                UpdateStatus($"Patient '{target}' not found after {steps} comparisons.", UrgentCoral);
            }
        }

        private void BtnNextEmergency_Click(object sender, EventArgs e)
        {
            Patient urgent = emergencyHeap.ExtractMin();
            if (urgent != null)
            {
                UpdateStatus($"[Min-Heap Extract] Dispatched Most Urgent Patient: {urgent.Name} (Priority {urgent.Priority})", UrgentCoral);
                MessageBox.Show($"Next Emergency Patient:\n\nName: {urgent.Name}\nID: {urgent.ID}\nPriority Level: {urgent.Priority}", "Emergency Dispatch (Min-Heap)", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                UpdateStatus("Emergency queue is empty!", PrimaryNavy);
            }
        }

        private void BtnGreedySchedule_Click(object sender, EventArgs e)
        {
            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(" ALL REQUESTED CLINIC APPOINTMENTS:");
            lstDisplay.Items.Add(" -----------------------------------------------------------");
            foreach (var app in appointments)
                lstDisplay.Items.Add($"  * {app.PatientName,-18} | Time: {app.StartTime:00}:00 - {app.FinishTime:00}:00");

            var optimalSchedule = ClinicAlgorithms.SelectMaxAppointments(new List<Appointment>(appointments));

            lstDisplay.Items.Add("");
            lstDisplay.Items.Add(" OPTIMAL SCHEDULE (GREEDY ACTIVITY SELECTION - O(n log n)):");
            lstDisplay.Items.Add(" ===========================================================");
            foreach (var app in optimalSchedule)
                lstDisplay.Items.Add($"  [SELECTED] {app.PatientName,-15} | {app.StartTime:00}:00 -> {app.FinishTime:00}:00");

            UpdateStatus($"Greedy selected {optimalSchedule.Count} non-overlapping appointments out of {appointments.Count}!", GoldAccent);
        }
    }
}