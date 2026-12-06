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
        private ClinicAlgorithms.PatientBST patientTree = new ClinicAlgorithms.PatientBST();
        private List<Appointment> appointments = new List<Appointment>();

        private ListBox lstDisplay;
        private TextBox txtName, txtID, txtPriority, txtSearch, txtSearchID;
        private Label lblStatus;

        // لوحة ألوان متناسقة من عائلة واحدة (تدرجات الكحلي والفيروزي الهادئ)
        private readonly Color PrimaryNavy = Color.FromArgb(15, 39, 68);      // كحلي عميق للهيدر والأزرار الرئيسية
        private readonly Color SecondaryBlue = Color.FromArgb(29, 78, 118);   // أزرق متوسط متناغم
        private readonly Color TealPrimary = Color.FromArgb(13, 122, 117);    // فيروزي طبي هادئ
        private readonly Color TealDark = Color.FromArgb(17, 94, 89);         // فيروزي داكن
        private readonly Color SoftSlateBtn = Color.FromArgb(71, 95, 119);    // أزرق رمادي ناعم
        private readonly Color SoftBg = Color.FromArgb(241, 245, 249);        // خلفية فاتحة مريحة للعين
        private readonly Color CardBg = Color.White;                          // خلفية البطاقات

        public Form1()
        {
            InitializeArabicResponsiveUI();
            LoadSampleData();
            RefreshPatientDisplay("سجل المرضى الأولي (غير مرتب):");
        }

        private void InitializeArabicResponsiveUI()
        {
            this.Text = "نظام إدارة العيادة الذكي | مشروع تحليل وتصميم الخوارزميات";
            this.Size = new Size(1100, 730);
            this.MinimumSize = new Size(940, 670);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SoftBg;
            this.Font = new Font("Segoe UI", 9.5F);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // 1. الشريط العلوي (Header)
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = PrimaryNavy,
                Padding = new Padding(22, 10, 22, 10)
            };

            Label lblTitle = new Label
            {
                Text = "نظام إدارة العيادة الذكي (Smart Clinic System)",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 30,
                UseMnemonic = false
            };

            Label lblSubtitle = new Label
            {
                Text = "تطبيق عملي لخوارزميات: Merge Sort • Quick Sort • Binary Search • Min/Max Heap • BST • Greedy",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(186, 210, 228),
                Dock = DockStyle.Bottom,
                Height = 20,
                UseMnemonic = false
            };

            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);

            // 2. شريط الحالة السفلي (Status Bar)
            Panel pnlStatus = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                BackColor = Color.FromArgb(226, 234, 242),
                Padding = new Padding(20, 0, 20, 0)
            };

            lblStatus = new Label
            {
                Text = "النظام جاهز للعمل. اختر أي خوارزمية من لوحة التحكم لتنفيذها وعرض التعقيد الزمني.",
                ForeColor = PrimaryNavy,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };
            pnlStatus.Controls.Add(lblStatus);

            // 3. الحاوية الرئيسية المتجاوبة
            TableLayoutPanel mainGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(18, 16, 18, 16),
                BackColor = SoftBg
            };
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F)); // لوحة التحكم على اليمين
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F)); // شاشة العرض على اليسار
            mainGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // البطاقة اليمنى: لوحة التحكم
            Panel pnlRightCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CardBg,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(0, 0, 10, 0),
                AutoScroll = true
            };

            // البطاقة اليسرى: شاشة عرض النتائج
            Panel pnlLeftCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CardBg,
                Padding = new Padding(14),
                Margin = new Padding(10, 0, 0, 0)
            };

            lstDisplay = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10.5F),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(25, 42, 62),
                RightToLeft = RightToLeft.Yes
            };
            pnlLeftCard.Controls.Add(lstDisplay);

            TableLayoutPanel controlsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 16
            };
            controlsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // --- القسم 1: إضافة مريض جديد ---
            controlsLayout.Controls.Add(CreateSectionLabel("1. إضافة مريض جديد للنظام"));

            TableLayoutPanel addInputsRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 30, ColumnCount = 3, Margin = new Padding(0, 2, 0, 4) };
            addInputsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            addInputsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            addInputsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

            txtID = new TextBox { PlaceholderText = "الرقم (108)", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 0, 0) };
            txtName = new TextBox { PlaceholderText = "اسم المريض", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 2, 0) };
            txtPriority = new TextBox { PlaceholderText = "الأولوية (1-5)", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 2, 0) };

            addInputsRow.Controls.Add(txtID, 0, 0);
            addInputsRow.Controls.Add(txtName, 1, 0);
            addInputsRow.Controls.Add(txtPriority, 2, 0);
            controlsLayout.Controls.Add(addInputsRow);

            Button btnAdd = CreateStyledButton("إضافة المريض إلى (القائمة + Heap + BST)", TealPrimary, 32);
            btnAdd.Click += BtnAdd_Click;
            controlsLayout.Controls.Add(btnAdd);

            // --- القسم 2: خوارزميات الترتيب ---
            controlsLayout.Controls.Add(CreateSectionLabel("2. خوارزميات الفرز والترتيب (Sorting)"));

            TableLayoutPanel sortRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 34, ColumnCount = 2, Margin = new Padding(0, 2, 0, 4) };
            sortRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sortRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            Button btnMergeSort = CreateStyledButton("ترتيب بالاسم (Merge Sort)", PrimaryNavy, 32);
            btnMergeSort.Margin = new Padding(4, 0, 0, 0);
            btnMergeSort.Click += (s, e) =>
            {
                patients = ClinicAlgorithms.MergeSortByName(patients);
                RefreshPatientDisplay("تم الترتيب أبجدياً باستخدام Merge Sort - O(n log n):");
                UpdateStatus("تم تنفيذ Merge Sort بنجاح! التعقيد الزمني: O(n log n)", TealDark);
            };

            Button btnQuickSort = CreateStyledButton("ترتيب بالرقم (Quick Sort)", SecondaryBlue, 32);
            btnQuickSort.Margin = new Padding(0, 0, 4, 0);
            btnQuickSort.Click += (s, e) =>
            {
                ClinicAlgorithms.QuickSortByID(patients, 0, patients.Count - 1);
                RefreshPatientDisplay("تم الترتيب بالرقم باستخدام Quick Sort - Avg O(n log n):");
                UpdateStatus("تم تنفيذ Quick Sort بنجاح! المتوسط O(n log n) والأسوأ O(n^2)", PrimaryNavy);
            };

            sortRow.Controls.Add(btnMergeSort, 0, 0);
            sortRow.Controls.Add(btnQuickSort, 1, 0);
            controlsLayout.Controls.Add(sortRow);

            Button btnHeapSort = CreateStyledButton("ترتيب بالرقم عبر Max-Heap (Heap Sort) - O(n log n)", TealDark, 32);
            btnHeapSort.Click += (s, e) =>
            {
                patients = ClinicAlgorithms.HeapSortByID(patients);
                RefreshPatientDisplay("تم الترتيب بالرقم باستخدام Max-Heap Sort - O(n log n):");
                UpdateStatus("تم تنفيذ Heap Sort بنجاح! التعقيد الزمني المضمون: O(n log n)", TealDark);
            };
            controlsLayout.Controls.Add(btnHeapSort);

            // --- القسم 3: البحث الثنائي في المصفوفة ---
            controlsLayout.Controls.Add(CreateSectionLabel("3. البحث الثنائي في المصفوفة (Binary Search)"));

            TableLayoutPanel searchRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 32, ColumnCount = 2, Margin = new Padding(0, 2, 0, 4) };
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));

            txtSearch = new TextBox { PlaceholderText = "اكتب اسم المريض للبحث...", Dock = DockStyle.Fill, Margin = new Padding(6, 2, 0, 0) };
            Button btnSearch = CreateStyledButton("بحث سريع", TealPrimary, 28);
            btnSearch.Click += BtnSearch_Click;

            searchRow.Controls.Add(txtSearch, 0, 0);
            searchRow.Controls.Add(btnSearch, 1, 0);
            controlsLayout.Controls.Add(searchRow);

            // --- القسم 4: شجرة البحث الثنائية وطرق المرور ---
            controlsLayout.Controls.Add(CreateSectionLabel("4. شجرة البحث الثنائية وطرق المرور (BST - Lec 4)"));

            TableLayoutPanel bstRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 32, ColumnCount = 2, Margin = new Padding(0, 2, 0, 4) };
            bstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            bstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));

            txtSearchID = new TextBox { PlaceholderText = "ابحث برقم الملف في الشجرة...", Dock = DockStyle.Fill, Margin = new Padding(6, 2, 0, 0) };
            Button btnSearchBST = CreateStyledButton("بحث BST", SecondaryBlue, 28);
            btnSearchBST.Click += BtnSearchBST_Click;

            bstRow.Controls.Add(txtSearchID, 0, 0);
            bstRow.Controls.Add(btnSearchBST, 1, 0);
            controlsLayout.Controls.Add(bstRow);

            Button btnTraversals = CreateStyledButton("عرض طرق المرور (Inorder / Preorder / Postorder)", PrimaryNavy, 32);
            btnTraversals.Click += BtnTraversals_Click;
            controlsLayout.Controls.Add(btnTraversals);

            // --- القسم 5: الطوارئ والجدولة الجشعة ---
            controlsLayout.Controls.Add(CreateSectionLabel("5. طابور الطوارئ والجدولة (Min-Heap & Greedy)"));

            Button btnNextEmergency = CreateStyledButton("استدعاء أخطر حالة طوارئ (Min-Heap Extract)", TealPrimary, 34);
            btnNextEmergency.Click += BtnNextEmergency_Click;
            controlsLayout.Controls.Add(btnNextEmergency);

            Button btnGreedySchedule = CreateStyledButton("جدولة مواعيد الغرفة المثلى (Greedy Activity)", SecondaryBlue, 34);
            btnGreedySchedule.Click += BtnGreedySchedule_Click;
            controlsLayout.Controls.Add(btnGreedySchedule);

            Button btnReset = CreateStyledButton("إعادة عرض جدول المرضى الرئيسي", SoftSlateBtn, 30);
            btnReset.Click += (s, e) => RefreshPatientDisplay("سجل المرضى الحالي:");
            controlsLayout.Controls.Add(btnReset);

            pnlRightCard.Controls.Add(controlsLayout);

            mainGrid.Controls.Add(pnlRightCard, 0, 0);
            mainGrid.Controls.Add(pnlLeftCard, 1, 0);

            this.Controls.Add(mainGrid);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlStatus);
        }

        private Label CreateSectionLabel(string text) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = PrimaryNavy,
            Dock = DockStyle.Top,
            Height = 24,
            Padding = new Padding(0, 4, 0, 0),
            UseMnemonic = false
        };

        private Button CreateStyledButton(string text, Color bgColor, int height)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = height,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 0, 4),
                UseMnemonic = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void UpdateStatus(string message, Color color)
        {
            lblStatus.Text = message;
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
            {
                emergencyHeap.Insert(p);
                patientTree.Insert(p);
            }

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
            lstDisplay.Items.Add("  الرقم (ID) | اسم المريض (Name)       | الأولوية (1 = طوارئ)");
            lstDisplay.Items.Add(" -----------------------------------------------------------");
            foreach (var p in patients)
            {
                string tag = p.Priority == 1 ? " [حالة حرجة]" : "";
                lstDisplay.Items.Add($"  {p.ID,-10} | {p.Name,-23} | {p.Priority}{tag}");
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtID.Text, out int id) && !string.IsNullOrWhiteSpace(txtName.Text) && int.TryParse(txtPriority.Text, out int prio))
            {
                Patient newP = new Patient(id, txtName.Text.Trim(), prio);
                patients.Add(newP);
                emergencyHeap.Insert(newP);
                patientTree.Insert(newP);
                RefreshPatientDisplay("تم تحديث القائمة (أُضيف المريض إلى القائمة + Heap + BST):");
                UpdateStatus($"تمت إضافة ({newP.Name}) برقم {newP.ID} بنجاح!", TealDark);
                txtID.Clear(); txtName.Clear(); txtPriority.Clear();
            }
            else
            {
                MessageBox.Show("يرجى إدخال رقم ملف صحيح، واسم المريض، ودرجة الأولوية من 1 إلى 5.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string target = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(target)) return;

            patients = ClinicAlgorithms.MergeSortByName(patients);
            RefreshPatientDisplay("القائمة مرتبة أبجدياً لتنفيذ البحث الثنائي (Binary Search):");

            int index = ClinicAlgorithms.BinarySearchByName(patients, target, out int steps);
            if (index != -1)
            {
                lstDisplay.SelectedIndex = index + 4;
                UpdateStatus($"نجح البحث الثنائي! تم العثور على ({patients[index].Name}) خلال {steps} خطوات فقط — O(log n)", TealDark);
            }
            else
            {
                UpdateStatus($"المريض ({target}) غير موجود في السجل (عدد الخطوات: {steps}).", PrimaryNavy);
            }
        }

        private void BtnSearchBST_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSearchID.Text.Trim(), out int targetID)) return;

            Patient found = patientTree.Search(targetID, out int steps);
            if (found != null)
            {
                UpdateStatus($"بحث شجرة BST: تم العثور على الرقم {found.ID} ({found.Name}) خلال {steps} مستويات!", SecondaryBlue);
                MessageBox.Show($"تم العثور على المريض داخل شجرة BST:\n\nرقم الملف: {found.ID}\nالاسم: {found.Name}\nالأولوية: {found.Priority}\nعدد العقد التي تم فحصها: {steps}", "نتيجة البحث في الشجرة");
            }
            else
            {
                UpdateStatus($"رقم الملف {targetID} غير موجود في شجرة BST.", PrimaryNavy);
            }
        }

        private void BtnTraversals_Click(object sender, EventArgs e)
        {
            var inorder = new List<string>();
            var preorder = new List<string>();
            var postorder = new List<string>();

            patientTree.Inorder(patientTree.Root, inorder);
            patientTree.Preorder(patientTree.Root, preorder);
            patientTree.Postorder(patientTree.Root, postorder);

            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(" طرق المرور على شجرة البحث الثنائية (BST Traversals - Lec 4)");
            lstDisplay.Items.Add(" القاعدة: الفرع الأيسر أصغر من الجذر، والأيمن أكبر (الجذر = 105)");
            lstDisplay.Items.Add(" ===========================================================");

            lstDisplay.Items.Add(" 1. المرور الوسطي INORDER (Left -> Root -> Right) [مرتب تصاعدياً]:");
            foreach (var item in inorder) lstDisplay.Items.Add("    -> " + item);

            lstDisplay.Items.Add("");
            lstDisplay.Items.Add(" 2. المرور القبلي PREORDER (Root -> Left -> Right):");
            foreach (var item in preorder) lstDisplay.Items.Add("    -> " + item);

            lstDisplay.Items.Add("");
            lstDisplay.Items.Add(" 3. المرور البعدي POSTORDER (Left -> Right -> Root):");
            foreach (var item in postorder) lstDisplay.Items.Add("    -> " + item);

            UpdateStatus("تم عرض نواتج المرور الثلاثة (Inorder, Preorder, Postorder) لشجرة BST!", PrimaryNavy);
        }

        private void BtnNextEmergency_Click(object sender, EventArgs e)
        {
            Patient urgent = emergencyHeap.ExtractMin();
            if (urgent != null)
            {
                UpdateStatus($"[Min-Heap Extract] استدعاء الحالة الأخطر أولاً: {urgent.Name} (الأولوية: {urgent.Priority})", TealDark);
                MessageBox.Show($"استدعاء مريض الطوارئ التالي:\n\nالاسم: {urgent.Name}\nرقم الملف: {urgent.ID}\nدرجة الخطورة: {urgent.Priority}", "طابور الطوارئ (Min-Heap)");
            }
            else
            {
                UpdateStatus("لا يوجد مرضى في طابور الطوارئ حالياً!", PrimaryNavy);
            }
        }

        private void BtnGreedySchedule_Click(object sender, EventArgs e)
        {
            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(" جميع طلبات المواعيد المقدمة لغرفة الطبيب:");
            lstDisplay.Items.Add(" -----------------------------------------------------------");
            foreach (var app in appointments)
                lstDisplay.Items.Add($"  * {app.PatientName,-18} | الوقت: {app.StartTime:00}:00 - {app.FinishTime:00}:00");

            var optimalSchedule = ClinicAlgorithms.SelectMaxAppointments(new List<Appointment>(appointments));

            lstDisplay.Items.Add("");
            lstDisplay.Items.Add(" الجدول المثالي المختار (Greedy Activity Selection - O(n log n)):");
            lstDisplay.Items.Add(" ===========================================================");
            foreach (var app in optimalSchedule)
                lstDisplay.Items.Add($"  [مقبول] {app.PatientName,-15} | {app.StartTime:00}:00 -> {app.FinishTime:00}:00");

            UpdateStatus($"اختارت خوارزمية Greedy عدد {optimalSchedule.Count} مواعيد غير متداخلة من أصل {appointments.Count}!", SecondaryBlue);
        }
    }
}