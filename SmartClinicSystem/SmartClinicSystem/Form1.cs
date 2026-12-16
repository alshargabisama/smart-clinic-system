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

        // لوحة ألوان طبية متناسقة من عائلة واحدة
        private readonly Color PrimaryNavy = Color.FromArgb(15, 39, 68);
        private readonly Color SecondaryBlue = Color.FromArgb(29, 78, 118);
        private readonly Color TealPrimary = Color.FromArgb(13, 122, 117);
        private readonly Color TealDark = Color.FromArgb(17, 94, 89);
        private readonly Color SoftSlateBtn = Color.FromArgb(71, 95, 119);
        private readonly Color SoftBg = Color.FromArgb(241, 245, 249);
        private readonly Color CardBg = Color.White;

        public Form1()
        {
            InitializeClinicUI();
            LoadSampleData();
            RefreshPatientDisplay("سجل المرضى الحالي:");
        }

        private void InitializeClinicUI()
        {
            this.Text = "العيادة التخصصية — نظام إدارة المرضى والمواعيد";
            this.Size = new Size(1120, 760);
            this.MinimumSize = new Size(960, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SoftBg;
            this.Font = new Font("Segoe UI", 9.5F);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // الشريط العلوي
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = PrimaryNavy,
                Padding = new Padding(22, 10, 22, 10)
            };

            Label lblTitle = new Label
            {
                Text = "نظام إدارة العيادة الطبية",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 28,
                UseMnemonic = false
            };

            Label lblSubtitle = new Label
            {
                Text = "إدارة سجلات المرضى • فرز الملفات • فهرسة الأشجار • الطوارئ • جدولة الغرفة • ضغط التقارير والشبكة",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(186, 210, 228),
                Dock = DockStyle.Bottom,
                Height = 20,
                UseMnemonic = false
            };

            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);

            // شريط الحالة السفلي
            Panel pnlStatus = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(226, 234, 242),
                Padding = new Padding(20, 0, 20, 0)
            };

            lblStatus = new Label
            {
                Text = "النظام جاهز — يمكنك تسجيل مريض جديد أو إدارة السجلات والمواعيد.",
                ForeColor = PrimaryNavy,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };
            pnlStatus.Controls.Add(lblStatus);

            // الحاوية الرئيسية المتجاوبة
            TableLayoutPanel mainGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(18, 14, 18, 14),
                BackColor = SoftBg
            };
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
            mainGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // البطاقة اليمنى: لوحة العمليات
            Panel pnlRightCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CardBg,
                Padding = new Padding(14, 10, 14, 10),
                Margin = new Padding(0, 0, 10, 0),
                AutoScroll = true
            };

            // البطاقة اليسرى: شاشة العرض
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
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1
            };
            controlsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // 1. تسجيل مريض جديد
            controlsLayout.Controls.Add(CreateSectionLabel("1. تسجيل مريض جديد"));

            TableLayoutPanel addInputsRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 28, ColumnCount = 3, Margin = new Padding(0, 2, 0, 3) };
            addInputsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            addInputsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            addInputsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

            txtID = new TextBox { PlaceholderText = "رقم الملف (108)", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 0, 0) };
            txtName = new TextBox { PlaceholderText = "اسم المريض", Dock = DockStyle.Fill, Margin = new Padding(4, 0, 2, 0) };
            txtPriority = new TextBox { PlaceholderText = "الأولوية (1-5)", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 2, 0) };

            addInputsRow.Controls.Add(txtID, 0, 0);
            addInputsRow.Controls.Add(txtName, 1, 0);
            addInputsRow.Controls.Add(txtPriority, 2, 0);
            controlsLayout.Controls.Add(addInputsRow);

            Button btnAdd = CreateStyledButton("حفظ المريض في السجل", TealPrimary, 30);
            btnAdd.Click += BtnAdd_Click;
            controlsLayout.Controls.Add(btnAdd);

            // 2. ترتيب سجلات المرضى
            controlsLayout.Controls.Add(CreateSectionLabel("2. ترتيب سجلات المرضى"));

            TableLayoutPanel sortRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 32, ColumnCount = 2, Margin = new Padding(0, 2, 0, 3) };
            sortRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sortRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            Button btnMergeSort = CreateStyledButton("ترتيب أبجدي (Merge Sort)", PrimaryNavy, 30);
            btnMergeSort.Margin = new Padding(4, 0, 0, 0);
            btnMergeSort.Click += (s, e) =>
            {
                patients = ClinicAlgorithms.MergeSortByName(patients);
                RefreshPatientDisplay("سجل المرضى مرتب أبجدياً حسب الاسم:");
                UpdateStatus("تم ترتيب سجلات المرضى أبجدياً بنجاح.", TealDark);
            };

            Button btnQuickSort = CreateStyledButton("ترتيب بالملف (Quick Sort)", SecondaryBlue, 30);
            btnQuickSort.Margin = new Padding(0, 0, 4, 0);
            btnQuickSort.Click += (s, e) =>
            {
                ClinicAlgorithms.QuickSortByID(patients, 0, patients.Count - 1);
                RefreshPatientDisplay("سجل المرضى مرتب تصاعدياً حسب رقم الملف:");
                UpdateStatus("تم ترتيب سجلات المرضى حسب رقم الملف بنجاح.", PrimaryNavy);
            };

            sortRow.Controls.Add(btnMergeSort, 0, 0);
            sortRow.Controls.Add(btnQuickSort, 1, 0);
            controlsLayout.Controls.Add(sortRow);

            Button btnHeapSort = CreateStyledButton("ترتيب هرمي برقم الملف (Heap Sort)", TealDark, 30);
            btnHeapSort.Click += (s, e) =>
            {
                patients = ClinicAlgorithms.HeapSortByID(patients);
                RefreshPatientDisplay("سجل المرضى مرتب هرمياً حسب رقم الملف:");
                UpdateStatus("تم ترتيب الملفات عبر شجرة Max-Heap بنجاح.", TealDark);
            };
            controlsLayout.Controls.Add(btnHeapSort);

            // 3. البحث بالاسم
            controlsLayout.Controls.Add(CreateSectionLabel("3. البحث عن مريض بالاسم"));

            TableLayoutPanel searchRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 30, ColumnCount = 2, Margin = new Padding(0, 2, 0, 3) };
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));

            txtSearch = new TextBox { PlaceholderText = "اكتب اسم المريض...", Dock = DockStyle.Fill, Margin = new Padding(6, 2, 0, 0) };
            Button btnSearch = CreateStyledButton("بحث", TealPrimary, 26);
            btnSearch.Click += BtnSearch_Click;

            searchRow.Controls.Add(txtSearch, 0, 0);
            searchRow.Controls.Add(btnSearch, 1, 0);
            controlsLayout.Controls.Add(searchRow);

            // 4. فهرسة الملفات وعرض الشجرة
            controlsLayout.Controls.Add(CreateSectionLabel("4. فهرسة الملفات وعرض الشجرة"));

            TableLayoutPanel bstRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 30, ColumnCount = 2, Margin = new Padding(0, 2, 0, 3) };
            bstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            bstRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));

            txtSearchID = new TextBox { PlaceholderText = "رقم الملف للبحث في الفهرس...", Dock = DockStyle.Fill, Margin = new Padding(6, 2, 0, 0) };
            Button btnSearchBST = CreateStyledButton("استعلام ملف", SecondaryBlue, 26);
            btnSearchBST.Click += BtnSearchBST_Click;

            bstRow.Controls.Add(txtSearchID, 0, 0);
            bstRow.Controls.Add(btnSearchBST, 1, 0);
            controlsLayout.Controls.Add(bstRow);

            Button btnTraversals = CreateStyledButton("عرض مسارات شجرة الملفات (Inorder / Pre / Post)", PrimaryNavy, 30);
            btnTraversals.Click += BtnTraversals_Click;
            controlsLayout.Controls.Add(btnTraversals);

            // 5. الطوارئ وجدولة المواعيد
            controlsLayout.Controls.Add(CreateSectionLabel("5. الطوارئ وجدولة المواعيد"));

            Button btnNextEmergency = CreateStyledButton("استدعاء أخطر حالة طوارئ (Min-Heap)", TealPrimary, 30);
            btnNextEmergency.Click += BtnNextEmergency_Click;
            controlsLayout.Controls.Add(btnNextEmergency);

            Button btnGreedySchedule = CreateStyledButton("جدولة مواعيد غرفة الكشف المثلى", SecondaryBlue, 30);
            btnGreedySchedule.Click += BtnGreedySchedule_Click;
            controlsLayout.Controls.Add(btnGreedySchedule);

            // 6. أرشفة التقارير وشبكة أقسام العيادة
            controlsLayout.Controls.Add(CreateSectionLabel("6. أرشفة التقارير وشبكة الأقسام"));

            TableLayoutPanel advRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 32, ColumnCount = 2, Margin = new Padding(0, 2, 0, 3) };
            advRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            advRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            Button btnHuffman = CreateStyledButton("ضغط التقارير (Huffman)", TealDark, 30);
            btnHuffman.Margin = new Padding(4, 0, 0, 0);
            btnHuffman.Click += BtnHuffman_Click;

            Button btnMST = CreateStyledButton("شبكة الأقسام (Kruskal MST)", PrimaryNavy, 30);
            btnMST.Margin = new Padding(0, 0, 4, 0);
            btnMST.Click += BtnMST_Click;

            advRow.Controls.Add(btnHuffman, 0, 0);
            advRow.Controls.Add(btnMST, 1, 0);
            controlsLayout.Controls.Add(advRow);

            Button btnReset = CreateStyledButton("عرض سجل المرضى الرئيسي", SoftSlateBtn, 28);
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
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = PrimaryNavy,
            Dock = DockStyle.Top,
            Height = 22,
            Padding = new Padding(0, 3, 0, 0),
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
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 1, 0, 3),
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
            const string RLM = "\u200F"; // علامة تثبيت اتجاه العرض من اليمين إلى اليسار لمنع تداخل الأعمدة
            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(" " + header);
            lstDisplay.Items.Add(" ================================================================");
            lstDisplay.Items.Add($"  {"رقم الملف",-10} {RLM}|{RLM} {"اسم المريض",-22} {RLM}|{RLM} الأولوية (1 = طوارئ)");
            lstDisplay.Items.Add(" ----------------------------------------------------------------");
            foreach (var p in patients)
            {
                string tag = p.Priority == 1 ? " [حالة حرجة]" : "";
                lstDisplay.Items.Add($"  {p.ID,-10} {RLM}|{RLM} {p.Name,-22} {RLM}|{RLM} {p.Priority}{tag}");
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
                RefreshPatientDisplay("تم تحديث سجل المرضى بعد إضافة ملف جديد:");
                UpdateStatus($"تم تسجيل المريض ({newP.Name}) برقم ملف {newP.ID} بنجاح.", TealDark);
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
            RefreshPatientDisplay("السجل مرتب أبجدياً لإجراء البحث:");

            int index = ClinicAlgorithms.BinarySearchByName(patients, target, out int steps);
            if (index != -1)
            {
                lstDisplay.SelectedIndex = index + 4;
                UpdateStatus($"تم العثور على المريض ({patients[index].Name}) في {steps} خطوات بحث.", TealDark);
            }
            else
            {
                UpdateStatus($"لم يتم العثور على المريض ({target}) بعد {steps} خطوات.", PrimaryNavy);
            }
        }

        private void BtnSearchBST_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSearchID.Text.Trim(), out int targetID)) return;

            Patient found = patientTree.Search(targetID, out int steps);
            if (found != null)
            {
                UpdateStatus($"تم العثور على الملف رقم {found.ID} ({found.Name}) عبر {steps} مستويات في الشجرة.", SecondaryBlue);
                MessageBox.Show($"بيانات الملف الطبي:\n\nرقم الملف: {found.ID}\nاسم المريض: {found.Name}\nالأولوية: {found.Priority}\nعدد مستويات الفحص: {steps}", "نتيجة الاستعلام");
            }
            else
            {
                UpdateStatus($"الملف رقم {targetID} غير مسجل في العيادة.", PrimaryNavy);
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
            lstDisplay.Items.Add(" مسارات المرور على شجرة ملفات المرضى");
            lstDisplay.Items.Add(" قاعدة الشجرة: الفرع الأيسر أصغر من الجذر، والأيمن أكبر (الجذر = 105)");
            lstDisplay.Items.Add(" ================================================================");

            lstDisplay.Items.Add(" 1. المرور الوسطي INORDER (Left -> Root -> Right):");
            foreach (var item in inorder) lstDisplay.Items.Add("    -> " + item);

            lstDisplay.Items.Add("");
            lstDisplay.Items.Add(" 2. المرور القبلي PREORDER (Root -> Left -> Right):");
            foreach (var item in preorder) lstDisplay.Items.Add("    -> " + item);

            lstDisplay.Items.Add("");
            lstDisplay.Items.Add(" 3. المرور البعدي POSTORDER (Left -> Right -> Root):");
            foreach (var item in postorder) lstDisplay.Items.Add("    -> " + item);

            UpdateStatus("تم عرض مسارات الشجرة الثلاثة (Inorder, Preorder, Postorder).", PrimaryNavy);
        }

        private void BtnNextEmergency_Click(object sender, EventArgs e)
        {
            Patient urgent = emergencyHeap.ExtractMin();
            if (urgent != null)
            {
                UpdateStatus($"تم استدعاء حالة الطوارئ الأعلى أولوية: {urgent.Name} (الأولوية: {urgent.Priority})", TealDark);
                MessageBox.Show($"استدعاء مريض الطوارئ:\n\nالاسم: {urgent.Name}\nرقم الملف: {urgent.ID}\nدرجة الأولوية: {urgent.Priority}", "طوارئ العيادة");
            }
            else
            {
                UpdateStatus("لا توجد حالات طوارئ منتظرة حالياً.", PrimaryNavy);
            }
        }

        private void BtnGreedySchedule_Click(object sender, EventArgs e)
        {
            const string RLM = "\u200F";
            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(" جميع طلبات المواعيد المقدمة لغرفة الكشف:");
            lstDisplay.Items.Add(" ----------------------------------------------------------------");
            foreach (var app in appointments)
                lstDisplay.Items.Add($"  * {app.PatientName,-18} {RLM}|{RLM} الوقت: {app.StartTime:00}:00 - {app.FinishTime:00}:00");

            var optimalSchedule = ClinicAlgorithms.SelectMaxAppointments(new List<Appointment>(appointments));

            lstDisplay.Items.Add("");
            lstDisplay.Items.Add(" الجدول المثالي للمواعيد غير المتداخلة:");
            lstDisplay.Items.Add(" ================================================================");
            foreach (var app in optimalSchedule)
                lstDisplay.Items.Add($"  [مقبول] {app.PatientName,-16} {RLM}|{RLM} {app.StartTime:00}:00 -> {app.FinishTime:00}:00");

            UpdateStatus($"تم اعتماد {optimalSchedule.Count} مواعيد متوافقة من أصل {appointments.Count} طلبات.", SecondaryBlue);
        }

        private void BtnHuffman_Click(object sender, EventArgs e)
        {
            string medicalNote = "BCCABBDDAECCBBAEDDCC"; // نموذج ترميز وصفة طبية
            var codes = ClinicAlgorithms.BuildHuffmanCodes(medicalNote, out int origBits, out int compBits);

            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(" ضغط رموز الوصفات الطبية (Huffman Coding):");
            lstDisplay.Items.Add($" النص الطبي المشفر: {medicalNote}");
            lstDisplay.Items.Add(" ================================================================");
            foreach (var kv in codes)
            {
                lstDisplay.Items.Add($"  الرمز [{kv.Key}]  -->  الترميز المضغوط: {kv.Value}");
            }
            lstDisplay.Items.Add(" ----------------------------------------------------------------");
            lstDisplay.Items.Add($" الحجم الأصلي (ASCII): {origBits} bits");
            lstDisplay.Items.Add($" الحجم بعد الضغط (Huffman): {compBits} bits");

            UpdateStatus($"تم ضغط بيانات التقرير الطبي من {origBits} بت إلى {compBits} بت بنجاح.", TealDark);
        }

        private void BtnMST_Click(object sender, EventArgs e)
        {
            const string RLM = "\u200F";
            // 5 أقسام في العيادة: 0=الاستقبال, 1=غرفة الكشف, 2=المختبر, 3=الأشعة, 4=الصيدلية
            var edges = new List<ClinicAlgorithms.ClinicEdge>
            {
                new ClinicAlgorithms.ClinicEdge { From = 0, To = 1, ConnectionName = "الاستقبال <-> غرفة الكشف", Cost = 3 },
                new ClinicAlgorithms.ClinicEdge { From = 0, To = 4, ConnectionName = "الاستقبال <-> الصيدلية", Cost = 12 },
                new ClinicAlgorithms.ClinicEdge { From = 1, To = 2, ConnectionName = "غرفة الكشف <-> المختبر", Cost = 5 },
                new ClinicAlgorithms.ClinicEdge { From = 1, To = 3, ConnectionName = "غرفة الكشف <-> الأشعة", Cost = 3 },
                new ClinicAlgorithms.ClinicEdge { From = 2, To = 3, ConnectionName = "المختبر <-> الأشعة", Cost = 2 },
                new ClinicAlgorithms.ClinicEdge { From = 3, To = 4, ConnectionName = "الأشعة <-> الصيدلية", Cost = 7 }
            };

            var mst = ClinicAlgorithms.ComputeClinicMST(5, edges, out int totalCost);

            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(" تخطيط شبكة الربط الداخلية لأقسام العيادة بأقل تكلفة (Kruskal MST):");
            lstDisplay.Items.Add(" ================================================================");
            foreach (var edge in mst)
            {
                lstDisplay.Items.Add($"  [توصيل معتمد] {edge.ConnectionName,-26} {RLM}|{RLM} التكلفة: {edge.Cost} وحدات");
            }
            lstDisplay.Items.Add(" ----------------------------------------------------------------");
            lstDisplay.Items.Add($" إجمالي أقل تكلفة لربط جميع الأقسام الخمسة: {totalCost} وحدات فقط");

            UpdateStatus($"تم حساب أقل تكلفة لربط شبكة أقسام العيادة ({totalCost} وحدات).", PrimaryNavy);
        }
    }
}