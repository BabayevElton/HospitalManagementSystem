using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class Form1
    {
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            picHospital = new PictureBox();
            lblLogo = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlStats = new Panel();
            cardPatients = new Panel();
            lblPatientsTitle = new Label();
            lblPatientsCount = new Label();
            cardDoctors = new Panel();
            lblDoctorsTitle = new Label();
            lblDoctorsCount = new Label();
            cardAppointments = new Panel();
            lblAppointmentsTitle = new Label();
            lblAppointmentsCount = new Label();
            cardPayments = new Panel();
            lblPaymentsTitle = new Label();
            lblPaymentsCount = new Label();
            pnlWorkspace = new Panel();
            pnlPatients = new Panel();
            pnlPatientsHeader = new Panel();
            lblPatientsHeader = new Label();
            txtPatientSearch = new TextBox();
            lblPatientFirst = new Label();
            txtPatientFirst = new TextBox();
            lblPatientLast = new Label();
            txtPatientLast = new TextBox();
            lblPatientAge = new Label();
            txtPatientAge = new TextBox();
            lblPatientGender = new Label();
            cmbPatientGender = new ComboBox();
            lblPatientPhone = new Label();
            txtPatientPhone = new TextBox();
            lblPatientAddress = new Label();
            txtPatientAddress = new TextBox();
            btnPatientAdd = new Button();
            btnPatientEdit = new Button();
            btnPatientDelete = new Button();
            gridPatients = new DataGridView();
            colPatientId = new DataGridViewTextBoxColumn();
            colPatientFirst = new DataGridViewTextBoxColumn();
            colPatientLast = new DataGridViewTextBoxColumn();
            colPatientAge = new DataGridViewTextBoxColumn();
            colPatientGender = new DataGridViewTextBoxColumn();
            colPatientPhone = new DataGridViewTextBoxColumn();
            colPatientAddress = new DataGridViewTextBoxColumn();
            pnlDoctors = new Panel();
            pnlDoctorsHeader = new Panel();
            lblDoctorsHeader = new Label();
            txtDoctorSearch = new TextBox();
            lblDoctorFirst = new Label();
            txtDoctorFirst = new TextBox();
            lblDoctorLast = new Label();
            txtDoctorLast = new TextBox();
            lblDoctorSpecialty = new Label();
            cmbDoctorSpecialty = new ComboBox();
            lblDoctorPhone = new Label();
            txtDoctorPhone = new TextBox();
            btnDoctorAdd = new Button();
            btnDoctorEdit = new Button();
            btnDoctorDelete = new Button();
            gridDoctors = new DataGridView();
            colDoctorId = new DataGridViewTextBoxColumn();
            colDoctorFirst = new DataGridViewTextBoxColumn();
            colDoctorLast = new DataGridViewTextBoxColumn();
            colDoctorSpecialty = new DataGridViewTextBoxColumn();
            colDoctorPhone = new DataGridViewTextBoxColumn();
            pnlAppointments = new Panel();
            pnlAppointmentsHeader = new Panel();
            lblAppointmentsHeader = new Label();
            txtAppointmentSearch = new TextBox();
            lblAppointmentPatient = new Label();
            cmbAppointmentPatient = new ComboBox();
            lblAppointmentDoctor = new Label();
            cmbAppointmentDoctor = new ComboBox();
            lblAppointmentDate = new Label();
            dtpAppointmentDate = new DateTimePicker();
            lblAppointmentTime = new Label();
            dtpAppointmentTime = new DateTimePicker();
            btnAppointmentAdd = new Button();
            btnAppointmentDelete = new Button();
            gridAppointments = new DataGridView();
            colAppointmentId = new DataGridViewTextBoxColumn();
            colAppointmentPatient = new DataGridViewTextBoxColumn();
            colAppointmentDoctor = new DataGridViewTextBoxColumn();
            colAppointmentDate = new DataGridViewTextBoxColumn();
            colAppointmentTime = new DataGridViewTextBoxColumn();
            pnlPayments = new Panel();
            pnlPaymentsHeader = new Panel();
            lblPaymentsHeader = new Label();
            txtPaymentSearch = new TextBox();
            lblPaymentPatient = new Label();
            cmbPaymentPatient = new ComboBox();
            lblPaymentAmount = new Label();
            txtPaymentAmount = new TextBox();
            lblPaymentDate = new Label();
            dtpPaymentDate = new DateTimePicker();
            btnPaymentAdd = new Button();
            btnPaymentDelete = new Button();
            gridPayments = new DataGridView();
            colPaymentId = new DataGridViewTextBoxColumn();
            colPaymentPatient = new DataGridViewTextBoxColumn();
            colPaymentAmount = new DataGridViewTextBoxColumn();
            colPaymentDate = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHospital).BeginInit();
            pnlStats.SuspendLayout();
            cardPatients.SuspendLayout();
            cardDoctors.SuspendLayout();
            cardAppointments.SuspendLayout();
            cardPayments.SuspendLayout();
            pnlWorkspace.SuspendLayout();
            pnlPatients.SuspendLayout();
            pnlPatientsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPatients).BeginInit();
            pnlDoctors.SuspendLayout();
            pnlDoctorsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDoctors).BeginInit();
            pnlAppointments.SuspendLayout();
            pnlAppointmentsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridAppointments).BeginInit();
            pnlPayments.SuspendLayout();
            pnlPaymentsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPayments).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 64, 120);
            pnlHeader.Controls.Add(picHospital);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1398, 148);
            pnlHeader.TabIndex = 2;
            // 
            // picHospital
            // 
            picHospital.BackColor = Color.FromArgb(30, 64, 120);
            picHospital.Location = new Point(920, 0);
            picHospital.Margin = new Padding(3, 4, 3, 4);
            picHospital.Name = "picHospital";
            picHospital.Size = new Size(478, 148);
            picHospital.SizeMode = PictureBoxSizeMode.StretchImage;
            picHospital.TabIndex = 0;
            picHospital.TabStop = false;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI Symbol", 43F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(28, 24);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(80, 98);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "✚";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(122, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(800, 56);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Hospital Management System";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
            lblSubtitle.Location = new Point(127, 84);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(600, 31);
            lblSubtitle.TabIndex = 3;
            lblSubtitle.Text = "BETTER CARE. HEALTHIER TOMORROW.";
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(241, 245, 249);
            pnlStats.Controls.Add(cardPatients);
            pnlStats.Controls.Add(cardDoctors);
            pnlStats.Controls.Add(cardAppointments);
            pnlStats.Controls.Add(cardPayments);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 148);
            pnlStats.Margin = new Padding(3, 4, 3, 4);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(1398, 140);
            pnlStats.TabIndex = 1;
            // 
            // cardPatients
            // 
            cardPatients.BackColor = Color.FromArgb(219, 234, 254);
            cardPatients.BorderStyle = BorderStyle.FixedSingle;
            cardPatients.Controls.Add(lblPatientsTitle);
            cardPatients.Controls.Add(lblPatientsCount);
            cardPatients.Location = new Point(18, 15);
            cardPatients.Margin = new Padding(3, 4, 3, 4);
            cardPatients.Name = "cardPatients";
            cardPatients.Size = new Size(340, 107);
            cardPatients.TabIndex = 0;
            // 
            // lblPatientsTitle
            // 
            lblPatientsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPatientsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPatientsTitle.Location = new Point(18, 10);
            lblPatientsTitle.Name = "lblPatientsTitle";
            lblPatientsTitle.Size = new Size(300, 28);
            lblPatientsTitle.TabIndex = 0;
            lblPatientsTitle.Text = "TOTAL PATIENTS";
            // 
            // lblPatientsCount
            // 
            lblPatientsCount.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblPatientsCount.ForeColor = Color.FromArgb(37, 99, 235);
            lblPatientsCount.Location = new Point(18, 39);
            lblPatientsCount.Name = "lblPatientsCount";
            lblPatientsCount.Size = new Size(300, 58);
            lblPatientsCount.TabIndex = 1;
            lblPatientsCount.Text = "0";
            lblPatientsCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardDoctors
            // 
            cardDoctors.BackColor = Color.FromArgb(192, 255, 192);
            cardDoctors.BorderStyle = BorderStyle.FixedSingle;
            cardDoctors.Controls.Add(lblDoctorsTitle);
            cardDoctors.Controls.Add(lblDoctorsCount);
            cardDoctors.Location = new Point(378, 15);
            cardDoctors.Margin = new Padding(3, 4, 3, 4);
            cardDoctors.Name = "cardDoctors";
            cardDoctors.Size = new Size(340, 107);
            cardDoctors.TabIndex = 1;
            // 
            // lblDoctorsTitle
            // 
            lblDoctorsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDoctorsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblDoctorsTitle.Location = new Point(18, 10);
            lblDoctorsTitle.Name = "lblDoctorsTitle";
            lblDoctorsTitle.Size = new Size(300, 28);
            lblDoctorsTitle.TabIndex = 0;
            lblDoctorsTitle.Text = "TOTAL DOCTORS";
            // 
            // lblDoctorsCount
            // 
            lblDoctorsCount.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblDoctorsCount.ForeColor = Color.FromArgb(5, 150, 105);
            lblDoctorsCount.Location = new Point(18, 39);
            lblDoctorsCount.Name = "lblDoctorsCount";
            lblDoctorsCount.Size = new Size(300, 58);
            lblDoctorsCount.TabIndex = 1;
            lblDoctorsCount.Text = "0";
            lblDoctorsCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardAppointments
            // 
            cardAppointments.BackColor = Color.FromArgb(237, 233, 254);
            cardAppointments.BorderStyle = BorderStyle.FixedSingle;
            cardAppointments.Controls.Add(lblAppointmentsTitle);
            cardAppointments.Controls.Add(lblAppointmentsCount);
            cardAppointments.Location = new Point(738, 15);
            cardAppointments.Margin = new Padding(3, 4, 3, 4);
            cardAppointments.Name = "cardAppointments";
            cardAppointments.Size = new Size(340, 107);
            cardAppointments.TabIndex = 2;
            // 
            // lblAppointmentsTitle
            // 
            lblAppointmentsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAppointmentsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblAppointmentsTitle.Location = new Point(18, 10);
            lblAppointmentsTitle.Name = "lblAppointmentsTitle";
            lblAppointmentsTitle.Size = new Size(300, 28);
            lblAppointmentsTitle.TabIndex = 0;
            lblAppointmentsTitle.Text = "TOTAL APPOINTMENTS";
            // 
            // lblAppointmentsCount
            // 
            lblAppointmentsCount.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblAppointmentsCount.ForeColor = Color.FromArgb(124, 58, 237);
            lblAppointmentsCount.Location = new Point(18, 39);
            lblAppointmentsCount.Name = "lblAppointmentsCount";
            lblAppointmentsCount.Size = new Size(300, 58);
            lblAppointmentsCount.TabIndex = 1;
            lblAppointmentsCount.Text = "0";
            lblAppointmentsCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardPayments
            // 
            cardPayments.BackColor = Color.FromArgb(255, 192, 192);
            cardPayments.BorderStyle = BorderStyle.FixedSingle;
            cardPayments.Controls.Add(lblPaymentsTitle);
            cardPayments.Controls.Add(lblPaymentsCount);
            cardPayments.Location = new Point(1098, 15);
            cardPayments.Margin = new Padding(3, 4, 3, 4);
            cardPayments.Name = "cardPayments";
            cardPayments.Size = new Size(340, 107);
            cardPayments.TabIndex = 3;
            // 
            // lblPaymentsTitle
            // 
            lblPaymentsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaymentsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPaymentsTitle.Location = new Point(18, 10);
            lblPaymentsTitle.Name = "lblPaymentsTitle";
            lblPaymentsTitle.Size = new Size(300, 28);
            lblPaymentsTitle.TabIndex = 0;
            lblPaymentsTitle.Text = "TOTAL PAYMENTS";
            // 
            // lblPaymentsCount
            // 
            lblPaymentsCount.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblPaymentsCount.ForeColor = Color.FromArgb(22, 163, 74);
            lblPaymentsCount.Location = new Point(18, 39);
            lblPaymentsCount.Name = "lblPaymentsCount";
            lblPaymentsCount.Size = new Size(300, 58);
            lblPaymentsCount.TabIndex = 1;
            lblPaymentsCount.Text = "0";
            lblPaymentsCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlWorkspace
            // 
            pnlWorkspace.AutoScroll = true;
            pnlWorkspace.AutoScrollMinSize = new Size(0, 940);
            pnlWorkspace.BackColor = Color.FromArgb(241, 245, 249);
            pnlWorkspace.Controls.Add(pnlPatients);
            pnlWorkspace.Controls.Add(pnlDoctors);
            pnlWorkspace.Controls.Add(pnlAppointments);
            pnlWorkspace.Controls.Add(pnlPayments);
            pnlWorkspace.Dock = DockStyle.Fill;
            pnlWorkspace.Location = new Point(0, 288);
            pnlWorkspace.Margin = new Padding(3, 4, 3, 4);
            pnlWorkspace.Name = "pnlWorkspace";
            pnlWorkspace.Size = new Size(1398, 887);
            pnlWorkspace.TabIndex = 0;
            // 
            // pnlPatients
            // 
            pnlPatients.BackColor = Color.White;
            pnlPatients.BorderStyle = BorderStyle.FixedSingle;
            pnlPatients.Controls.Add(pnlPatientsHeader);
            pnlPatients.Controls.Add(lblPatientFirst);
            pnlPatients.Controls.Add(txtPatientFirst);
            pnlPatients.Controls.Add(lblPatientLast);
            pnlPatients.Controls.Add(txtPatientLast);
            pnlPatients.Controls.Add(lblPatientAge);
            pnlPatients.Controls.Add(txtPatientAge);
            pnlPatients.Controls.Add(lblPatientGender);
            pnlPatients.Controls.Add(cmbPatientGender);
            pnlPatients.Controls.Add(lblPatientPhone);
            pnlPatients.Controls.Add(txtPatientPhone);
            pnlPatients.Controls.Add(lblPatientAddress);
            pnlPatients.Controls.Add(txtPatientAddress);
            pnlPatients.Controls.Add(btnPatientAdd);
            pnlPatients.Controls.Add(btnPatientEdit);
            pnlPatients.Controls.Add(btnPatientDelete);
            pnlPatients.Controls.Add(gridPatients);
            pnlPatients.Location = new Point(12, 15);
            pnlPatients.Margin = new Padding(3, 4, 3, 4);
            pnlPatients.Name = "pnlPatients";
            pnlPatients.Size = new Size(1400, 284);
            pnlPatients.TabIndex = 0;
            // 
            // pnlPatientsHeader
            // 
            pnlPatientsHeader.BackColor = Color.FromArgb(37, 99, 235);
            pnlPatientsHeader.Controls.Add(lblPatientsHeader);
            pnlPatientsHeader.Controls.Add(txtPatientSearch);
            pnlPatientsHeader.Location = new Point(0, 0);
            pnlPatientsHeader.Margin = new Padding(3, 4, 3, 4);
            pnlPatientsHeader.Name = "pnlPatientsHeader";
            pnlPatientsHeader.Size = new Size(1398, 45);
            pnlPatientsHeader.TabIndex = 0;
            // 
            // lblPatientsHeader
            // 
            lblPatientsHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPatientsHeader.ForeColor = Color.White;
            lblPatientsHeader.Location = new Point(14, 8);
            lblPatientsHeader.Name = "lblPatientsHeader";
            lblPatientsHeader.Size = new Size(260, 32);
            lblPatientsHeader.TabIndex = 0;
            lblPatientsHeader.Text = "PATIENTS";
            // 
            // txtPatientSearch
            // 
            txtPatientSearch.Location = new Point(1140, 6);
            txtPatientSearch.Margin = new Padding(3, 4, 3, 4);
            txtPatientSearch.Name = "txtPatientSearch";
            txtPatientSearch.PlaceholderText = "Search patients...";
            txtPatientSearch.Size = new Size(240, 27);
            txtPatientSearch.TabIndex = 1;
            // 
            // lblPatientFirst
            // 
            lblPatientFirst.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPatientFirst.ForeColor = Color.FromArgb(51, 65, 85);
            lblPatientFirst.Location = new Point(18, 65);
            lblPatientFirst.Name = "lblPatientFirst";
            lblPatientFirst.Size = new Size(85, 28);
            lblPatientFirst.TabIndex = 1;
            lblPatientFirst.Text = "First name";
            // 
            // txtPatientFirst
            // 
            txtPatientFirst.Font = new Font("Segoe UI", 9F);
            txtPatientFirst.Location = new Point(105, 62);
            txtPatientFirst.Margin = new Padding(3, 4, 3, 4);
            txtPatientFirst.Name = "txtPatientFirst";
            txtPatientFirst.Size = new Size(145, 27);
            txtPatientFirst.TabIndex = 2;
            // 
            // lblPatientLast
            // 
            lblPatientLast.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPatientLast.ForeColor = Color.FromArgb(51, 65, 85);
            lblPatientLast.Location = new Point(267, 65);
            lblPatientLast.Name = "lblPatientLast";
            lblPatientLast.Size = new Size(80, 28);
            lblPatientLast.TabIndex = 3;
            lblPatientLast.Text = "Last name";
            // 
            // txtPatientLast
            // 
            txtPatientLast.Font = new Font("Segoe UI", 9F);
            txtPatientLast.Location = new Point(350, 62);
            txtPatientLast.Margin = new Padding(3, 4, 3, 4);
            txtPatientLast.Name = "txtPatientLast";
            txtPatientLast.Size = new Size(140, 27);
            txtPatientLast.TabIndex = 4;
            // 
            // lblPatientAge
            // 
            lblPatientAge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPatientAge.ForeColor = Color.FromArgb(51, 65, 85);
            lblPatientAge.Location = new Point(18, 122);
            lblPatientAge.Name = "lblPatientAge";
            lblPatientAge.Size = new Size(85, 28);
            lblPatientAge.TabIndex = 5;
            lblPatientAge.Text = "Age";
            // 
            // txtPatientAge
            // 
            txtPatientAge.Font = new Font("Segoe UI", 9F);
            txtPatientAge.Location = new Point(105, 120);
            txtPatientAge.Margin = new Padding(3, 4, 3, 4);
            txtPatientAge.Name = "txtPatientAge";
            txtPatientAge.Size = new Size(90, 27);
            txtPatientAge.TabIndex = 6;
            // 
            // lblPatientGender
            // 
            lblPatientGender.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPatientGender.ForeColor = Color.FromArgb(51, 65, 85);
            lblPatientGender.Location = new Point(267, 122);
            lblPatientGender.Name = "lblPatientGender";
            lblPatientGender.Size = new Size(80, 28);
            lblPatientGender.TabIndex = 7;
            lblPatientGender.Text = "Gender";
            // 
            // cmbPatientGender
            // 
            cmbPatientGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatientGender.Font = new Font("Segoe UI", 9F);
            cmbPatientGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbPatientGender.Location = new Point(350, 120);
            cmbPatientGender.Margin = new Padding(3, 4, 3, 4);
            cmbPatientGender.Name = "cmbPatientGender";
            cmbPatientGender.Size = new Size(140, 28);
            cmbPatientGender.TabIndex = 8;
            // 
            // lblPatientPhone
            // 
            lblPatientPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPatientPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblPatientPhone.Location = new Point(18, 180);
            lblPatientPhone.Name = "lblPatientPhone";
            lblPatientPhone.Size = new Size(85, 28);
            lblPatientPhone.TabIndex = 9;
            lblPatientPhone.Text = "Phone";
            // 
            // txtPatientPhone
            // 
            txtPatientPhone.Font = new Font("Segoe UI", 9F);
            txtPatientPhone.Location = new Point(105, 178);
            txtPatientPhone.Margin = new Padding(3, 4, 3, 4);
            txtPatientPhone.Name = "txtPatientPhone";
            txtPatientPhone.Size = new Size(145, 27);
            txtPatientPhone.TabIndex = 10;
            // 
            // lblPatientAddress
            // 
            lblPatientAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPatientAddress.ForeColor = Color.FromArgb(51, 65, 85);
            lblPatientAddress.Location = new Point(267, 180);
            lblPatientAddress.Name = "lblPatientAddress";
            lblPatientAddress.Size = new Size(80, 28);
            lblPatientAddress.TabIndex = 11;
            lblPatientAddress.Text = "Address";
            // 
            // txtPatientAddress
            // 
            txtPatientAddress.Font = new Font("Segoe UI", 9F);
            txtPatientAddress.Location = new Point(350, 178);
            txtPatientAddress.Margin = new Padding(3, 4, 3, 4);
            txtPatientAddress.Name = "txtPatientAddress";
            txtPatientAddress.Size = new Size(155, 27);
            txtPatientAddress.TabIndex = 12;
            // 
            // btnPatientAdd
            // 
            btnPatientAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnPatientAdd.Cursor = Cursors.Hand;
            btnPatientAdd.FlatAppearance.BorderSize = 0;
            btnPatientAdd.FlatStyle = FlatStyle.Flat;
            btnPatientAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPatientAdd.ForeColor = Color.White;
            btnPatientAdd.Location = new Point(519, 62);
            btnPatientAdd.Margin = new Padding(3, 4, 3, 4);
            btnPatientAdd.Name = "btnPatientAdd";
            btnPatientAdd.Size = new Size(98, 42);
            btnPatientAdd.TabIndex = 13;
            btnPatientAdd.Text = "+ Add";
            btnPatientAdd.UseVisualStyleBackColor = false;
            // 
            // btnPatientEdit
            // 
            btnPatientEdit.BackColor = Color.FromArgb(96, 165, 250);
            btnPatientEdit.Cursor = Cursors.Hand;
            btnPatientEdit.FlatAppearance.BorderSize = 0;
            btnPatientEdit.FlatStyle = FlatStyle.Flat;
            btnPatientEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPatientEdit.ForeColor = Color.White;
            btnPatientEdit.Location = new Point(519, 112);
            btnPatientEdit.Margin = new Padding(3, 4, 3, 4);
            btnPatientEdit.Name = "btnPatientEdit";
            btnPatientEdit.Size = new Size(98, 43);
            btnPatientEdit.TabIndex = 14;
            btnPatientEdit.Text = "Edit";
            btnPatientEdit.UseVisualStyleBackColor = false;
            // 
            // btnPatientDelete
            // 
            btnPatientDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnPatientDelete.Cursor = Cursors.Hand;
            btnPatientDelete.FlatAppearance.BorderSize = 0;
            btnPatientDelete.FlatStyle = FlatStyle.Flat;
            btnPatientDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPatientDelete.ForeColor = Color.White;
            btnPatientDelete.Location = new Point(519, 169);
            btnPatientDelete.Margin = new Padding(3, 4, 3, 4);
            btnPatientDelete.Name = "btnPatientDelete";
            btnPatientDelete.Size = new Size(98, 42);
            btnPatientDelete.TabIndex = 15;
            btnPatientDelete.Text = "Delete";
            btnPatientDelete.UseVisualStyleBackColor = false;
            // 
            // gridPatients
            // 
            gridPatients.AllowUserToAddRows = false;
            gridPatients.AllowUserToDeleteRows = false;
            gridPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridPatients.BackgroundColor = Color.White;
            gridPatients.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            gridPatients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridPatients.ColumnHeadersHeight = 29;
            gridPatients.Columns.AddRange(new DataGridViewColumn[] { colPatientId, colPatientFirst, colPatientLast, colPatientAge, colPatientGender, colPatientPhone, colPatientAddress });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            gridPatients.DefaultCellStyle = dataGridViewCellStyle2;
            gridPatients.EnableHeadersVisualStyles = false;
            gridPatients.Location = new Point(635, 62);
            gridPatients.Margin = new Padding(3, 4, 3, 4);
            gridPatients.MultiSelect = false;
            gridPatients.Name = "gridPatients";
            gridPatients.ReadOnly = true;
            gridPatients.RowHeadersVisible = false;
            gridPatients.RowHeadersWidth = 51;
            gridPatients.RowTemplate.Height = 27;
            gridPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridPatients.Size = new Size(790, 210);
            gridPatients.TabIndex = 16;
            // 
            // colPatientId
            // 
            colPatientId.HeaderText = "ID";
            colPatientId.MinimumWidth = 6;
            colPatientId.Name = "colPatientId";
            colPatientId.ReadOnly = true;
            colPatientId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPatientFirst
            // 
            colPatientFirst.HeaderText = "First Name";
            colPatientFirst.MinimumWidth = 6;
            colPatientFirst.Name = "colPatientFirst";
            colPatientFirst.ReadOnly = true;
            colPatientFirst.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPatientLast
            // 
            colPatientLast.HeaderText = "Last Name";
            colPatientLast.MinimumWidth = 6;
            colPatientLast.Name = "colPatientLast";
            colPatientLast.ReadOnly = true;
            colPatientLast.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPatientAge
            // 
            colPatientAge.HeaderText = "Age";
            colPatientAge.MinimumWidth = 6;
            colPatientAge.Name = "colPatientAge";
            colPatientAge.ReadOnly = true;
            colPatientAge.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPatientGender
            // 
            colPatientGender.HeaderText = "Gender";
            colPatientGender.MinimumWidth = 6;
            colPatientGender.Name = "colPatientGender";
            colPatientGender.ReadOnly = true;
            colPatientGender.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPatientPhone
            // 
            colPatientPhone.HeaderText = "Phone";
            colPatientPhone.MinimumWidth = 6;
            colPatientPhone.Name = "colPatientPhone";
            colPatientPhone.ReadOnly = true;
            colPatientPhone.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPatientAddress
            // 
            colPatientAddress.HeaderText = "Address";
            colPatientAddress.MinimumWidth = 6;
            colPatientAddress.Name = "colPatientAddress";
            colPatientAddress.ReadOnly = true;
            colPatientAddress.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlDoctors
            // 
            pnlDoctors.BackColor = Color.White;
            pnlDoctors.BorderStyle = BorderStyle.FixedSingle;
            pnlDoctors.Controls.Add(pnlDoctorsHeader);
            pnlDoctors.Controls.Add(lblDoctorFirst);
            pnlDoctors.Controls.Add(txtDoctorFirst);
            pnlDoctors.Controls.Add(lblDoctorLast);
            pnlDoctors.Controls.Add(txtDoctorLast);
            pnlDoctors.Controls.Add(lblDoctorSpecialty);
            pnlDoctors.Controls.Add(cmbDoctorSpecialty);
            pnlDoctors.Controls.Add(lblDoctorPhone);
            pnlDoctors.Controls.Add(txtDoctorPhone);
            pnlDoctors.Controls.Add(btnDoctorAdd);
            pnlDoctors.Controls.Add(btnDoctorEdit);
            pnlDoctors.Controls.Add(btnDoctorDelete);
            pnlDoctors.Controls.Add(gridDoctors);
            pnlDoctors.Location = new Point(12, 312);
            pnlDoctors.Margin = new Padding(3, 4, 3, 4);
            pnlDoctors.Name = "pnlDoctors";
            pnlDoctors.Size = new Size(1400, 256);
            pnlDoctors.TabIndex = 1;
            // 
            // pnlDoctorsHeader
            // 
            pnlDoctorsHeader.BackColor = Color.FromArgb(37, 99, 235);
            pnlDoctorsHeader.Controls.Add(lblDoctorsHeader);
            pnlDoctorsHeader.Controls.Add(txtDoctorSearch);
            pnlDoctorsHeader.Location = new Point(0, 0);
            pnlDoctorsHeader.Margin = new Padding(3, 4, 3, 4);
            pnlDoctorsHeader.Name = "pnlDoctorsHeader";
            pnlDoctorsHeader.Size = new Size(1398, 45);
            pnlDoctorsHeader.TabIndex = 0;
            // 
            // lblDoctorsHeader
            // 
            lblDoctorsHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDoctorsHeader.ForeColor = Color.White;
            lblDoctorsHeader.Location = new Point(14, 8);
            lblDoctorsHeader.Name = "lblDoctorsHeader";
            lblDoctorsHeader.Size = new Size(260, 32);
            lblDoctorsHeader.TabIndex = 0;
            lblDoctorsHeader.Text = "DOCTORS";
            // 
            // txtDoctorSearch
            // 
            txtDoctorSearch.Location = new Point(1140, 6);
            txtDoctorSearch.Margin = new Padding(3, 4, 3, 4);
            txtDoctorSearch.Name = "txtDoctorSearch";
            txtDoctorSearch.PlaceholderText = "Search doctors...";
            txtDoctorSearch.Size = new Size(240, 27);
            txtDoctorSearch.TabIndex = 1;
            // 
            // lblDoctorFirst
            // 
            lblDoctorFirst.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDoctorFirst.ForeColor = Color.FromArgb(51, 65, 85);
            lblDoctorFirst.Location = new Point(18, 75);
            lblDoctorFirst.Name = "lblDoctorFirst";
            lblDoctorFirst.Size = new Size(85, 28);
            lblDoctorFirst.TabIndex = 1;
            lblDoctorFirst.Text = "First name";
            // 
            // txtDoctorFirst
            // 
            txtDoctorFirst.Font = new Font("Segoe UI", 9F);
            txtDoctorFirst.Location = new Point(105, 72);
            txtDoctorFirst.Margin = new Padding(3, 4, 3, 4);
            txtDoctorFirst.Name = "txtDoctorFirst";
            txtDoctorFirst.Size = new Size(145, 27);
            txtDoctorFirst.TabIndex = 2;
            // 
            // lblDoctorLast
            // 
            lblDoctorLast.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDoctorLast.ForeColor = Color.FromArgb(51, 65, 85);
            lblDoctorLast.Location = new Point(267, 75);
            lblDoctorLast.Name = "lblDoctorLast";
            lblDoctorLast.Size = new Size(80, 28);
            lblDoctorLast.TabIndex = 3;
            lblDoctorLast.Text = "Last name";
            // 
            // txtDoctorLast
            // 
            txtDoctorLast.Font = new Font("Segoe UI", 9F);
            txtDoctorLast.Location = new Point(350, 72);
            txtDoctorLast.Margin = new Padding(3, 4, 3, 4);
            txtDoctorLast.Name = "txtDoctorLast";
            txtDoctorLast.Size = new Size(140, 27);
            txtDoctorLast.TabIndex = 4;
            // 
            // lblDoctorSpecialty
            // 
            lblDoctorSpecialty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDoctorSpecialty.ForeColor = Color.FromArgb(51, 65, 85);
            lblDoctorSpecialty.Location = new Point(18, 140);
            lblDoctorSpecialty.Name = "lblDoctorSpecialty";
            lblDoctorSpecialty.Size = new Size(85, 28);
            lblDoctorSpecialty.TabIndex = 5;
            lblDoctorSpecialty.Text = "Specialization";
            // 
            // cmbDoctorSpecialty
            // 
            cmbDoctorSpecialty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoctorSpecialty.Font = new Font("Segoe UI", 9F);
            cmbDoctorSpecialty.Items.AddRange(new object[] { "Cardiologist", "Dentist", "Dermatologist", "Neurologist", "Pediatrician", "Surgeon", "General Physician" });
            cmbDoctorSpecialty.Location = new Point(105, 138);
            cmbDoctorSpecialty.Margin = new Padding(3, 4, 3, 4);
            cmbDoctorSpecialty.Name = "cmbDoctorSpecialty";
            cmbDoctorSpecialty.Size = new Size(150, 28);
            cmbDoctorSpecialty.TabIndex = 6;
            // 
            // lblDoctorPhone
            // 
            lblDoctorPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDoctorPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblDoctorPhone.Location = new Point(267, 141);
            lblDoctorPhone.Name = "lblDoctorPhone";
            lblDoctorPhone.Size = new Size(60, 30);
            lblDoctorPhone.TabIndex = 7;
            lblDoctorPhone.Text = "Phone";
            // 
            // txtDoctorPhone
            // 
            txtDoctorPhone.Font = new Font("Segoe UI", 9F);
            txtDoctorPhone.Location = new Point(350, 137);
            txtDoctorPhone.Margin = new Padding(3, 4, 3, 4);
            txtDoctorPhone.Name = "txtDoctorPhone";
            txtDoctorPhone.Size = new Size(133, 27);
            txtDoctorPhone.TabIndex = 8;
            // 
            // btnDoctorAdd
            // 
            btnDoctorAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnDoctorAdd.Cursor = Cursors.Hand;
            btnDoctorAdd.FlatAppearance.BorderSize = 0;
            btnDoctorAdd.FlatStyle = FlatStyle.Flat;
            btnDoctorAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDoctorAdd.ForeColor = Color.White;
            btnDoctorAdd.Location = new Point(519, 57);
            btnDoctorAdd.Margin = new Padding(3, 4, 3, 4);
            btnDoctorAdd.Name = "btnDoctorAdd";
            btnDoctorAdd.Size = new Size(98, 42);
            btnDoctorAdd.TabIndex = 9;
            btnDoctorAdd.Text = "+ Add";
            btnDoctorAdd.UseVisualStyleBackColor = false;
            // 
            // btnDoctorEdit
            // 
            btnDoctorEdit.BackColor = Color.FromArgb(96, 165, 250);
            btnDoctorEdit.Cursor = Cursors.Hand;
            btnDoctorEdit.FlatAppearance.BorderSize = 0;
            btnDoctorEdit.FlatStyle = FlatStyle.Flat;
            btnDoctorEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDoctorEdit.ForeColor = Color.White;
            btnDoctorEdit.Location = new Point(519, 114);
            btnDoctorEdit.Margin = new Padding(3, 4, 3, 4);
            btnDoctorEdit.Name = "btnDoctorEdit";
            btnDoctorEdit.Size = new Size(98, 42);
            btnDoctorEdit.TabIndex = 10;
            btnDoctorEdit.Text = "Edit";
            btnDoctorEdit.UseVisualStyleBackColor = false;
            // 
            // btnDoctorDelete
            // 
            btnDoctorDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDoctorDelete.Cursor = Cursors.Hand;
            btnDoctorDelete.FlatAppearance.BorderSize = 0;
            btnDoctorDelete.FlatStyle = FlatStyle.Flat;
            btnDoctorDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDoctorDelete.ForeColor = Color.White;
            btnDoctorDelete.Location = new Point(519, 164);
            btnDoctorDelete.Margin = new Padding(3, 4, 3, 4);
            btnDoctorDelete.Name = "btnDoctorDelete";
            btnDoctorDelete.Size = new Size(98, 42);
            btnDoctorDelete.TabIndex = 11;
            btnDoctorDelete.Text = "Delete";
            btnDoctorDelete.UseVisualStyleBackColor = false;
            btnDoctorDelete.Click += btnDoctorDelete_Click;
            // 
            // gridDoctors
            // 
            gridDoctors.AllowUserToAddRows = false;
            gridDoctors.AllowUserToDeleteRows = false;
            gridDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDoctors.BackgroundColor = Color.White;
            gridDoctors.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            gridDoctors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            gridDoctors.ColumnHeadersHeight = 29;
            gridDoctors.Columns.AddRange(new DataGridViewColumn[] { colDoctorId, colDoctorFirst, colDoctorLast, colDoctorSpecialty, colDoctorPhone });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            gridDoctors.DefaultCellStyle = dataGridViewCellStyle4;
            gridDoctors.EnableHeadersVisualStyles = false;
            gridDoctors.Location = new Point(624, 53);
            gridDoctors.Margin = new Padding(3, 4, 3, 4);
            gridDoctors.MultiSelect = false;
            gridDoctors.Name = "gridDoctors";
            gridDoctors.ReadOnly = true;
            gridDoctors.RowHeadersVisible = false;
            gridDoctors.RowHeadersWidth = 51;
            gridDoctors.RowTemplate.Height = 27;
            gridDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDoctors.Size = new Size(790, 181);
            gridDoctors.TabIndex = 12;
            // 
            // colDoctorId
            // 
            colDoctorId.HeaderText = "ID";
            colDoctorId.MinimumWidth = 6;
            colDoctorId.Name = "colDoctorId";
            colDoctorId.ReadOnly = true;
            colDoctorId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoctorFirst
            // 
            colDoctorFirst.HeaderText = "First Name";
            colDoctorFirst.MinimumWidth = 6;
            colDoctorFirst.Name = "colDoctorFirst";
            colDoctorFirst.ReadOnly = true;
            colDoctorFirst.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoctorLast
            // 
            colDoctorLast.HeaderText = "Last Name";
            colDoctorLast.MinimumWidth = 6;
            colDoctorLast.Name = "colDoctorLast";
            colDoctorLast.ReadOnly = true;
            colDoctorLast.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoctorSpecialty
            // 
            colDoctorSpecialty.HeaderText = "Specialization";
            colDoctorSpecialty.MinimumWidth = 6;
            colDoctorSpecialty.Name = "colDoctorSpecialty";
            colDoctorSpecialty.ReadOnly = true;
            colDoctorSpecialty.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoctorPhone
            // 
            colDoctorPhone.HeaderText = "Phone";
            colDoctorPhone.MinimumWidth = 6;
            colDoctorPhone.Name = "colDoctorPhone";
            colDoctorPhone.ReadOnly = true;
            colDoctorPhone.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlAppointments
            // 
            pnlAppointments.BackColor = Color.White;
            pnlAppointments.BorderStyle = BorderStyle.FixedSingle;
            pnlAppointments.Controls.Add(pnlAppointmentsHeader);
            pnlAppointments.Controls.Add(lblAppointmentPatient);
            pnlAppointments.Controls.Add(cmbAppointmentPatient);
            pnlAppointments.Controls.Add(lblAppointmentDoctor);
            pnlAppointments.Controls.Add(cmbAppointmentDoctor);
            pnlAppointments.Controls.Add(lblAppointmentDate);
            pnlAppointments.Controls.Add(dtpAppointmentDate);
            pnlAppointments.Controls.Add(lblAppointmentTime);
            pnlAppointments.Controls.Add(dtpAppointmentTime);
            pnlAppointments.Controls.Add(btnAppointmentAdd);
            pnlAppointments.Controls.Add(btnAppointmentDelete);
            pnlAppointments.Controls.Add(gridAppointments);
            pnlAppointments.Location = new Point(12, 579);
            pnlAppointments.Margin = new Padding(3, 4, 3, 4);
            pnlAppointments.Name = "pnlAppointments";
            pnlAppointments.Size = new Size(1400, 256);
            pnlAppointments.TabIndex = 2;
            // 
            // pnlAppointmentsHeader
            // 
            pnlAppointmentsHeader.BackColor = Color.FromArgb(37, 99, 235);
            pnlAppointmentsHeader.Controls.Add(lblAppointmentsHeader);
            pnlAppointmentsHeader.Controls.Add(txtAppointmentSearch);
            pnlAppointmentsHeader.Location = new Point(0, 0);
            pnlAppointmentsHeader.Margin = new Padding(3, 4, 3, 4);
            pnlAppointmentsHeader.Name = "pnlAppointmentsHeader";
            pnlAppointmentsHeader.Size = new Size(1398, 45);
            pnlAppointmentsHeader.TabIndex = 0;
            // 
            // lblAppointmentsHeader
            // 
            lblAppointmentsHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAppointmentsHeader.ForeColor = Color.White;
            lblAppointmentsHeader.Location = new Point(14, 8);
            lblAppointmentsHeader.Name = "lblAppointmentsHeader";
            lblAppointmentsHeader.Size = new Size(260, 32);
            lblAppointmentsHeader.TabIndex = 0;
            lblAppointmentsHeader.Text = "APPOINTMENTS";
            // 
            // txtAppointmentSearch
            // 
            txtAppointmentSearch.Location = new Point(1140, 6);
            txtAppointmentSearch.Margin = new Padding(3, 4, 3, 4);
            txtAppointmentSearch.Name = "txtAppointmentSearch";
            txtAppointmentSearch.PlaceholderText = "Search appointments...";
            txtAppointmentSearch.Size = new Size(240, 27);
            txtAppointmentSearch.TabIndex = 1;
            // 
            // lblAppointmentPatient
            // 
            lblAppointmentPatient.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAppointmentPatient.ForeColor = Color.FromArgb(51, 65, 85);
            lblAppointmentPatient.Location = new Point(18, 75);
            lblAppointmentPatient.Name = "lblAppointmentPatient";
            lblAppointmentPatient.Size = new Size(85, 28);
            lblAppointmentPatient.TabIndex = 1;
            lblAppointmentPatient.Text = "Patient";
            // 
            // cmbAppointmentPatient
            // 
            cmbAppointmentPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAppointmentPatient.Font = new Font("Segoe UI", 9F);
            cmbAppointmentPatient.Location = new Point(84, 72);
            cmbAppointmentPatient.Margin = new Padding(3, 4, 3, 4);
            cmbAppointmentPatient.Name = "cmbAppointmentPatient";
            cmbAppointmentPatient.Size = new Size(190, 28);
            cmbAppointmentPatient.TabIndex = 2;
            // 
            // lblAppointmentDoctor
            // 
            lblAppointmentDoctor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAppointmentDoctor.ForeColor = Color.FromArgb(51, 65, 85);
            lblAppointmentDoctor.Location = new Point(295, 72);
            lblAppointmentDoctor.Name = "lblAppointmentDoctor";
            lblAppointmentDoctor.Size = new Size(65, 28);
            lblAppointmentDoctor.TabIndex = 3;
            lblAppointmentDoctor.Text = "Doctor";
            lblAppointmentDoctor.Click += lblAppointmentDoctor_Click;
            // 
            // cmbAppointmentDoctor
            // 
            cmbAppointmentDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAppointmentDoctor.Font = new Font("Segoe UI", 9F);
            cmbAppointmentDoctor.Location = new Point(365, 69);
            cmbAppointmentDoctor.Margin = new Padding(3, 4, 3, 4);
            cmbAppointmentDoctor.Name = "cmbAppointmentDoctor";
            cmbAppointmentDoctor.Size = new Size(190, 28);
            cmbAppointmentDoctor.TabIndex = 4;
            // 
            // lblAppointmentDate
            // 
            lblAppointmentDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAppointmentDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblAppointmentDate.Location = new Point(18, 140);
            lblAppointmentDate.Name = "lblAppointmentDate";
            lblAppointmentDate.Size = new Size(85, 28);
            lblAppointmentDate.TabIndex = 5;
            lblAppointmentDate.Text = "Date";
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.Font = new Font("Segoe UI", 9F);
            dtpAppointmentDate.Format = DateTimePickerFormat.Short;
            dtpAppointmentDate.Location = new Point(100, 138);
            dtpAppointmentDate.Margin = new Padding(3, 4, 3, 4);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.Size = new Size(150, 27);
            dtpAppointmentDate.TabIndex = 6;
            // 
            // lblAppointmentTime
            // 
            lblAppointmentTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAppointmentTime.ForeColor = Color.FromArgb(51, 65, 85);
            lblAppointmentTime.Location = new Point(280, 137);
            lblAppointmentTime.Name = "lblAppointmentTime";
            lblAppointmentTime.Size = new Size(65, 28);
            lblAppointmentTime.TabIndex = 7;
            lblAppointmentTime.Text = "Time";
            // 
            // dtpAppointmentTime
            // 
            dtpAppointmentTime.Font = new Font("Segoe UI", 9F);
            dtpAppointmentTime.Format = DateTimePickerFormat.Time;
            dtpAppointmentTime.Location = new Point(334, 137);
            dtpAppointmentTime.Margin = new Padding(3, 4, 3, 4);
            dtpAppointmentTime.Name = "dtpAppointmentTime";
            dtpAppointmentTime.ShowUpDown = true;
            dtpAppointmentTime.Size = new Size(125, 27);
            dtpAppointmentTime.TabIndex = 8;
            // 
            // btnAppointmentAdd
            // 
            btnAppointmentAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAppointmentAdd.Cursor = Cursors.Hand;
            btnAppointmentAdd.FlatAppearance.BorderSize = 0;
            btnAppointmentAdd.FlatStyle = FlatStyle.Flat;
            btnAppointmentAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAppointmentAdd.ForeColor = Color.White;
            btnAppointmentAdd.Location = new Point(365, 190);
            btnAppointmentAdd.Margin = new Padding(3, 4, 3, 4);
            btnAppointmentAdd.Name = "btnAppointmentAdd";
            btnAppointmentAdd.Size = new Size(98, 44);
            btnAppointmentAdd.TabIndex = 9;
            btnAppointmentAdd.Text = "+ Add";
            btnAppointmentAdd.UseVisualStyleBackColor = false;
            btnAppointmentAdd.Click += btnAppointmentAdd_Click;
            // 
            // btnAppointmentDelete
            // 
            btnAppointmentDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnAppointmentDelete.Cursor = Cursors.Hand;
            btnAppointmentDelete.FlatAppearance.BorderSize = 0;
            btnAppointmentDelete.FlatStyle = FlatStyle.Flat;
            btnAppointmentDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAppointmentDelete.ForeColor = Color.White;
            btnAppointmentDelete.Location = new Point(478, 190);
            btnAppointmentDelete.Margin = new Padding(3, 4, 3, 4);
            btnAppointmentDelete.Name = "btnAppointmentDelete";
            btnAppointmentDelete.Size = new Size(98, 44);
            btnAppointmentDelete.TabIndex = 10;
            btnAppointmentDelete.Text = "Delete";
            btnAppointmentDelete.UseVisualStyleBackColor = false;
            // 
            // gridAppointments
            // 
            gridAppointments.AllowUserToAddRows = false;
            gridAppointments.AllowUserToDeleteRows = false;
            gridAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAppointments.BackgroundColor = Color.White;
            gridAppointments.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            gridAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            gridAppointments.ColumnHeadersHeight = 29;
            gridAppointments.Columns.AddRange(new DataGridViewColumn[] { colAppointmentId, colAppointmentPatient, colAppointmentDoctor, colAppointmentDate, colAppointmentTime });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            gridAppointments.DefaultCellStyle = dataGridViewCellStyle6;
            gridAppointments.EnableHeadersVisualStyles = false;
            gridAppointments.Location = new Point(609, 53);
            gridAppointments.Margin = new Padding(3, 4, 3, 4);
            gridAppointments.MultiSelect = false;
            gridAppointments.Name = "gridAppointments";
            gridAppointments.ReadOnly = true;
            gridAppointments.RowHeadersVisible = false;
            gridAppointments.RowHeadersWidth = 51;
            gridAppointments.RowTemplate.Height = 27;
            gridAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAppointments.Size = new Size(790, 181);
            gridAppointments.TabIndex = 11;
            // 
            // colAppointmentId
            // 
            colAppointmentId.HeaderText = "ID";
            colAppointmentId.MinimumWidth = 6;
            colAppointmentId.Name = "colAppointmentId";
            colAppointmentId.ReadOnly = true;
            colAppointmentId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentPatient
            // 
            colAppointmentPatient.HeaderText = "Patient";
            colAppointmentPatient.MinimumWidth = 6;
            colAppointmentPatient.Name = "colAppointmentPatient";
            colAppointmentPatient.ReadOnly = true;
            colAppointmentPatient.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentDoctor
            // 
            colAppointmentDoctor.HeaderText = "Doctor";
            colAppointmentDoctor.MinimumWidth = 6;
            colAppointmentDoctor.Name = "colAppointmentDoctor";
            colAppointmentDoctor.ReadOnly = true;
            colAppointmentDoctor.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentDate
            // 
            colAppointmentDate.HeaderText = "Date";
            colAppointmentDate.MinimumWidth = 6;
            colAppointmentDate.Name = "colAppointmentDate";
            colAppointmentDate.ReadOnly = true;
            colAppointmentDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentTime
            // 
            colAppointmentTime.HeaderText = "Time";
            colAppointmentTime.MinimumWidth = 6;
            colAppointmentTime.Name = "colAppointmentTime";
            colAppointmentTime.ReadOnly = true;
            colAppointmentTime.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlPayments
            // 
            pnlPayments.BackColor = Color.White;
            pnlPayments.BorderStyle = BorderStyle.FixedSingle;
            pnlPayments.Controls.Add(pnlPaymentsHeader);
            pnlPayments.Controls.Add(lblPaymentPatient);
            pnlPayments.Controls.Add(cmbPaymentPatient);
            pnlPayments.Controls.Add(lblPaymentAmount);
            pnlPayments.Controls.Add(txtPaymentAmount);
            pnlPayments.Controls.Add(lblPaymentDate);
            pnlPayments.Controls.Add(dtpPaymentDate);
            pnlPayments.Controls.Add(btnPaymentAdd);
            pnlPayments.Controls.Add(btnPaymentDelete);
            pnlPayments.Controls.Add(gridPayments);
            pnlPayments.Location = new Point(12, 845);
            pnlPayments.Margin = new Padding(3, 4, 3, 4);
            pnlPayments.Name = "pnlPayments";
            pnlPayments.Size = new Size(1400, 256);
            pnlPayments.TabIndex = 3;
            // 
            // pnlPaymentsHeader
            // 
            pnlPaymentsHeader.BackColor = Color.FromArgb(37, 99, 235);
            pnlPaymentsHeader.Controls.Add(lblPaymentsHeader);
            pnlPaymentsHeader.Controls.Add(txtPaymentSearch);
            pnlPaymentsHeader.Location = new Point(0, 0);
            pnlPaymentsHeader.Margin = new Padding(3, 4, 3, 4);
            pnlPaymentsHeader.Name = "pnlPaymentsHeader";
            pnlPaymentsHeader.Size = new Size(1398, 45);
            pnlPaymentsHeader.TabIndex = 0;
            // 
            // lblPaymentsHeader
            // 
            lblPaymentsHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPaymentsHeader.ForeColor = Color.White;
            lblPaymentsHeader.Location = new Point(14, 8);
            lblPaymentsHeader.Name = "lblPaymentsHeader";
            lblPaymentsHeader.Size = new Size(260, 32);
            lblPaymentsHeader.TabIndex = 0;
            lblPaymentsHeader.Text = "PAYMENTS";
            // 
            // txtPaymentSearch
            // 
            txtPaymentSearch.Location = new Point(1140, 6);
            txtPaymentSearch.Margin = new Padding(3, 4, 3, 4);
            txtPaymentSearch.Name = "txtPaymentSearch";
            txtPaymentSearch.PlaceholderText = "Search payments...";
            txtPaymentSearch.Size = new Size(240, 27);
            txtPaymentSearch.TabIndex = 1;
            // 
            // lblPaymentPatient
            // 
            lblPaymentPatient.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaymentPatient.ForeColor = Color.FromArgb(51, 65, 85);
            lblPaymentPatient.Location = new Point(18, 85);
            lblPaymentPatient.Name = "lblPaymentPatient";
            lblPaymentPatient.Size = new Size(85, 28);
            lblPaymentPatient.TabIndex = 1;
            lblPaymentPatient.Text = "Patient";
            // 
            // cmbPaymentPatient
            // 
            cmbPaymentPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentPatient.Font = new Font("Segoe UI", 9F);
            cmbPaymentPatient.Location = new Point(105, 82);
            cmbPaymentPatient.Margin = new Padding(3, 4, 3, 4);
            cmbPaymentPatient.Name = "cmbPaymentPatient";
            cmbPaymentPatient.Size = new Size(190, 28);
            cmbPaymentPatient.TabIndex = 2;
            // 
            // lblPaymentAmount
            // 
            lblPaymentAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaymentAmount.ForeColor = Color.FromArgb(51, 65, 85);
            lblPaymentAmount.Location = new Point(315, 85);
            lblPaymentAmount.Name = "lblPaymentAmount";
            lblPaymentAmount.Size = new Size(65, 28);
            lblPaymentAmount.TabIndex = 3;
            lblPaymentAmount.Text = "Amount";
            // 
            // txtPaymentAmount
            // 
            txtPaymentAmount.Font = new Font("Segoe UI", 9F);
            txtPaymentAmount.Location = new Point(385, 82);
            txtPaymentAmount.Margin = new Padding(3, 4, 3, 4);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(125, 27);
            txtPaymentAmount.TabIndex = 4;
            // 
            // lblPaymentDate
            // 
            lblPaymentDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaymentDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblPaymentDate.Location = new Point(18, 150);
            lblPaymentDate.Name = "lblPaymentDate";
            lblPaymentDate.Size = new Size(85, 28);
            lblPaymentDate.TabIndex = 5;
            lblPaymentDate.Text = "Payment date";
            // 
            // dtpPaymentDate
            // 
            dtpPaymentDate.Font = new Font("Segoe UI", 9F);
            dtpPaymentDate.Format = DateTimePickerFormat.Short;
            dtpPaymentDate.Location = new Point(105, 148);
            dtpPaymentDate.Margin = new Padding(3, 4, 3, 4);
            dtpPaymentDate.Name = "dtpPaymentDate";
            dtpPaymentDate.Size = new Size(150, 27);
            dtpPaymentDate.TabIndex = 6;
            // 
            // btnPaymentAdd
            // 
            btnPaymentAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnPaymentAdd.Cursor = Cursors.Hand;
            btnPaymentAdd.FlatAppearance.BorderSize = 0;
            btnPaymentAdd.FlatStyle = FlatStyle.Flat;
            btnPaymentAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPaymentAdd.ForeColor = Color.White;
            btnPaymentAdd.Location = new Point(350, 142);
            btnPaymentAdd.Margin = new Padding(3, 4, 3, 4);
            btnPaymentAdd.Name = "btnPaymentAdd";
            btnPaymentAdd.Size = new Size(98, 44);
            btnPaymentAdd.TabIndex = 7;
            btnPaymentAdd.Text = "+ Add";
            btnPaymentAdd.UseVisualStyleBackColor = false;
            // 
            // btnPaymentDelete
            // 
            btnPaymentDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnPaymentDelete.Cursor = Cursors.Hand;
            btnPaymentDelete.FlatAppearance.BorderSize = 0;
            btnPaymentDelete.FlatStyle = FlatStyle.Flat;
            btnPaymentDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPaymentDelete.ForeColor = Color.White;
            btnPaymentDelete.Location = new Point(465, 142);
            btnPaymentDelete.Margin = new Padding(3, 4, 3, 4);
            btnPaymentDelete.Name = "btnPaymentDelete";
            btnPaymentDelete.Size = new Size(98, 44);
            btnPaymentDelete.TabIndex = 8;
            btnPaymentDelete.Text = "Delete";
            btnPaymentDelete.UseVisualStyleBackColor = false;
            // 
            // gridPayments
            // 
            gridPayments.AllowUserToAddRows = false;
            gridPayments.AllowUserToDeleteRows = false;
            gridPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridPayments.BackgroundColor = Color.White;
            gridPayments.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            gridPayments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            gridPayments.ColumnHeadersHeight = 29;
            gridPayments.Columns.AddRange(new DataGridViewColumn[] { colPaymentId, colPaymentPatient, colPaymentAmount, colPaymentDate });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            gridPayments.DefaultCellStyle = dataGridViewCellStyle8;
            gridPayments.EnableHeadersVisualStyles = false;
            gridPayments.Location = new Point(585, 60);
            gridPayments.Margin = new Padding(3, 4, 3, 4);
            gridPayments.MultiSelect = false;
            gridPayments.Name = "gridPayments";
            gridPayments.ReadOnly = true;
            gridPayments.RowHeadersVisible = false;
            gridPayments.RowHeadersWidth = 51;
            gridPayments.RowTemplate.Height = 27;
            gridPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridPayments.Size = new Size(790, 181);
            gridPayments.TabIndex = 9;
            // 
            // colPaymentId
            // 
            colPaymentId.HeaderText = "ID";
            colPaymentId.MinimumWidth = 6;
            colPaymentId.Name = "colPaymentId";
            colPaymentId.ReadOnly = true;
            colPaymentId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentPatient
            // 
            colPaymentPatient.HeaderText = "Patient";
            colPaymentPatient.MinimumWidth = 6;
            colPaymentPatient.Name = "colPaymentPatient";
            colPaymentPatient.ReadOnly = true;
            colPaymentPatient.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentAmount
            // 
            colPaymentAmount.HeaderText = "Amount";
            colPaymentAmount.MinimumWidth = 6;
            colPaymentAmount.Name = "colPaymentAmount";
            colPaymentAmount.ReadOnly = true;
            colPaymentAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaymentDate
            // 
            colPaymentDate.HeaderText = "Payment Date";
            colPaymentDate.MinimumWidth = 6;
            colPaymentDate.Name = "colPaymentDate";
            colPaymentDate.ReadOnly = true;
            colPaymentDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1398, 1175);
            Controls.Add(pnlWorkspace);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1200, 963);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hospital Management System";
            pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picHospital).EndInit();
            pnlStats.ResumeLayout(false);
            cardPatients.ResumeLayout(false);
            cardDoctors.ResumeLayout(false);
            cardAppointments.ResumeLayout(false);
            cardPayments.ResumeLayout(false);
            pnlWorkspace.ResumeLayout(false);
            pnlPatients.ResumeLayout(false);
            pnlPatients.PerformLayout();
            pnlPatientsHeader.ResumeLayout(false);
            pnlPatientsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridPatients).EndInit();
            pnlDoctors.ResumeLayout(false);
            pnlDoctors.PerformLayout();
            pnlDoctorsHeader.ResumeLayout(false);
            pnlDoctorsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridDoctors).EndInit();
            pnlAppointments.ResumeLayout(false);
            pnlAppointmentsHeader.ResumeLayout(false);
            pnlAppointmentsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridAppointments).EndInit();
            pnlPayments.ResumeLayout(false);
            pnlPayments.PerformLayout();
            pnlPaymentsHeader.ResumeLayout(false);
            pnlPaymentsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridPayments).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private PictureBox picHospital;
        private Label lblPatientsTitle;
        private Label lblDoctorsTitle;
        private Label lblAppointmentsTitle;
        private Label lblPaymentsTitle;
        private Label lblLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlStats;
        private Panel pnlWorkspace;
        private Panel cardPatients;
        private Panel cardDoctors;
        private Panel cardAppointments;
        private Panel cardPayments;
        private Label lblPatientsCount;
        private Label lblDoctorsCount;
        private Label lblAppointmentsCount;
        private Label lblPaymentsCount;
        private Panel pnlPatients;
        private Panel pnlDoctors;
        private Panel pnlAppointments;
        private Panel pnlPayments;
        private Panel pnlPatientsHeader;
        private Panel pnlDoctorsHeader;
        private Panel pnlAppointmentsHeader;
        private Panel pnlPaymentsHeader;
        private Label lblPatientsHeader;
        private Label lblDoctorsHeader;
        private Label lblAppointmentsHeader;
        private Label lblPaymentsHeader;
        private Label lblPatientFirst;
        private TextBox txtPatientFirst;
        private Label lblPatientLast;
        private TextBox txtPatientLast;
        private Label lblPatientAge;
        private TextBox txtPatientAge;
        private Label lblPatientGender;
        private ComboBox cmbPatientGender;
        private Label lblPatientPhone;
        private TextBox txtPatientPhone;
        private Label lblPatientAddress;
        private TextBox txtPatientAddress;
        private TextBox txtPatientSearch;
        private Button btnPatientAdd;
        private Button btnPatientEdit;
        private Button btnPatientDelete;
        private DataGridView gridPatients;
        private Label lblDoctorFirst;
        private TextBox txtDoctorFirst;
        private Label lblDoctorLast;
        private TextBox txtDoctorLast;
        private Label lblDoctorSpecialty;
        private ComboBox cmbDoctorSpecialty;
        private Label lblDoctorPhone;
        private TextBox txtDoctorPhone;
        private TextBox txtDoctorSearch;
        private Button btnDoctorAdd;
        private Button btnDoctorEdit;
        private Button btnDoctorDelete;
        private DataGridView gridDoctors;
        private Label lblAppointmentPatient;
        private ComboBox cmbAppointmentPatient;
        private Label lblAppointmentDoctor;
        private ComboBox cmbAppointmentDoctor;
        private Label lblAppointmentDate;
        private DateTimePicker dtpAppointmentDate;
        private Label lblAppointmentTime;
        private DateTimePicker dtpAppointmentTime;
        private TextBox txtAppointmentSearch;
        private Button btnAppointmentAdd;
        private Button btnAppointmentDelete;
        private DataGridView gridAppointments;
        private Label lblPaymentPatient;
        private ComboBox cmbPaymentPatient;
        private Label lblPaymentAmount;
        private TextBox txtPaymentAmount;
        private Label lblPaymentDate;
        private DateTimePicker dtpPaymentDate;
        private TextBox txtPaymentSearch;
        private Button btnPaymentAdd;
        private Button btnPaymentDelete;
        private DataGridView gridPayments;
        private DataGridViewTextBoxColumn colPatientId;
        private DataGridViewTextBoxColumn colPatientFirst;
        private DataGridViewTextBoxColumn colPatientLast;
        private DataGridViewTextBoxColumn colPatientAge;
        private DataGridViewTextBoxColumn colPatientGender;
        private DataGridViewTextBoxColumn colPatientPhone;
        private DataGridViewTextBoxColumn colPatientAddress;
        private DataGridViewTextBoxColumn colDoctorId;
        private DataGridViewTextBoxColumn colDoctorFirst;
        private DataGridViewTextBoxColumn colDoctorLast;
        private DataGridViewTextBoxColumn colDoctorSpecialty;
        private DataGridViewTextBoxColumn colDoctorPhone;
        private DataGridViewTextBoxColumn colAppointmentId;
        private DataGridViewTextBoxColumn colAppointmentPatient;
        private DataGridViewTextBoxColumn colAppointmentDoctor;
        private DataGridViewTextBoxColumn colAppointmentDate;
        private DataGridViewTextBoxColumn colAppointmentTime;
        private DataGridViewTextBoxColumn colPaymentId;
        private DataGridViewTextBoxColumn colPaymentPatient;
        private DataGridViewTextBoxColumn colPaymentAmount;
        private DataGridViewTextBoxColumn colPaymentDate;
    }
}
