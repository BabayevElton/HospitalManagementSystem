using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class Form1 : Form
    {
        private readonly List<Patient> patients = new List<Patient>();
        private readonly List<Doctor> doctors = new List<Doctor>();
        private readonly List<Appointment> appointments = new List<Appointment>();
        private readonly List<Payment> payments = new List<Payment>();

        private int nextPatientId = 1;
        private int nextDoctorId = 1;
        private int nextAppointmentId = 1;
        private int nextPaymentId = 1;

        public Form1()
        {
            InitializeComponent();
            LoadHeaderImage();
            ConnectEvents();
            RefreshAll();
        }


        private void LoadHeaderImage()
        {
            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "hospital-building.png");
            if (File.Exists(imagePath))
                picHospital.Image = Image.FromFile(imagePath);
        }

        private void ConnectEvents()
        {
            btnPatientAdd.Click += (s, e) => AddPatient();
            btnPatientEdit.Click += (s, e) => EditPatient();
            btnPatientDelete.Click += (s, e) => DeletePatient();
            txtPatientSearch.TextChanged += (s, e) => RefreshPatients();
            gridPatients.SelectionChanged += (s, e) => ShowPatient();

            btnDoctorAdd.Click += (s, e) => AddDoctor();
            btnDoctorEdit.Click += (s, e) => EditDoctor();
            btnDoctorDelete.Click += (s, e) => DeleteDoctor();
            txtDoctorSearch.TextChanged += (s, e) => RefreshDoctors();
            gridDoctors.SelectionChanged += (s, e) => ShowDoctor();

            btnAppointmentAdd.Click += (s, e) => AddAppointment();
            btnAppointmentDelete.Click += (s, e) => DeleteAppointment();
            txtAppointmentSearch.TextChanged += (s, e) => RefreshAppointments();

            btnPaymentAdd.Click += (s, e) => AddPayment();
            btnPaymentDelete.Click += (s, e) => DeletePayment();
            txtPaymentSearch.TextChanged += (s, e) => RefreshPayments();
        }

        private void AddPatient()
        {
            int age;
            if (txtPatientFirst.Text.Trim() == "" || txtPatientLast.Text.Trim() == "" ||
                txtPatientAge.Text.Trim() == "" || txtPatientPhone.Text.Trim() == "" ||
                txtPatientAddress.Text.Trim() == "" || !int.TryParse(txtPatientAge.Text, out age) || age < 0 || age > 120)
            {
                MessageBox.Show("Enter all patient details and a valid age.");
                return;
            }

            Patient patient = new Patient();
            patient.Id = nextPatientId++;
            patient.FirstName = txtPatientFirst.Text.Trim();
            patient.LastName = txtPatientLast.Text.Trim();
            patient.Age = age;
            patient.Gender = cmbPatientGender.Text;
            patient.Phone = txtPatientPhone.Text.Trim();
            patient.Address = txtPatientAddress.Text.Trim();
            patients.Add(patient);
            ClearPatientFields();
            RefreshAll();
        }

        private void EditPatient()
        {
            Patient patient = GetSelectedPatient();
            int age;
            if (patient == null)
            {
                MessageBox.Show("Select a patient from the table.");
                return;
            }
            if (txtPatientFirst.Text.Trim() == "" || txtPatientLast.Text.Trim() == "" ||
                !int.TryParse(txtPatientAge.Text, out age) || age < 0 || age > 120 ||
                txtPatientPhone.Text.Trim() == "" || txtPatientAddress.Text.Trim() == "")
            {
                MessageBox.Show("Enter valid patient details.");
                return;
            }
            patient.FirstName = txtPatientFirst.Text.Trim();
            patient.LastName = txtPatientLast.Text.Trim();
            patient.Age = age;
            patient.Gender = cmbPatientGender.Text;
            patient.Phone = txtPatientPhone.Text.Trim();
            patient.Address = txtPatientAddress.Text.Trim();
            ClearPatientFields();
            RefreshAll();
        }

        private void DeletePatient()
        {
            Patient patient = GetSelectedPatient();
            if (patient == null)
            {
                MessageBox.Show("Select a patient from the table.");
                return;
            }
            foreach (Appointment appointment in appointments)
            {
                if (appointment.Patient == patient)
                {
                    MessageBox.Show("Delete this patient's appointments before deleting the patient.");
                    return;
                }
            }
            foreach (Payment payment in payments)
            {
                if (payment.Patient == patient)
                {
                    MessageBox.Show("Delete this patient's payments before deleting the patient.");
                    return;
                }
            }
            if (MessageBox.Show("Delete the selected patient?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                patients.Remove(patient);
                ClearPatientFields();
                RefreshAll();
            }
        }

        private Patient GetSelectedPatient()
        {
            if (gridPatients.SelectedRows.Count == 0)
                return null;
            int id = Convert.ToInt32(gridPatients.SelectedRows[0].Cells[0].Value);
            foreach (Patient patient in patients)
                if (patient.Id == id)
                    return patient;
            return null;
        }

        private void ShowPatient()
        {
            Patient patient = GetSelectedPatient();
            if (patient == null)
                return;
            txtPatientFirst.Text = patient.FirstName;
            txtPatientLast.Text = patient.LastName;
            txtPatientAge.Text = patient.Age.ToString();
            cmbPatientGender.Text = patient.Gender;
            txtPatientPhone.Text = patient.Phone;
            txtPatientAddress.Text = patient.Address;
        }

        private void ClearPatientFields()
        {
            txtPatientFirst.Clear();
            txtPatientLast.Clear();
            txtPatientAge.Clear();
            txtPatientPhone.Clear();
            txtPatientAddress.Clear();
            cmbPatientGender.SelectedIndex = 0;
        }

        private void AddDoctor()
        {
            if (txtDoctorFirst.Text.Trim() == "" || txtDoctorLast.Text.Trim() == "" || txtDoctorPhone.Text.Trim() == "")
            {
                MessageBox.Show("Enter all doctor details.");
                return;
            }
            Doctor doctor = new Doctor();
            doctor.Id = nextDoctorId++;
            doctor.FirstName = txtDoctorFirst.Text.Trim();
            doctor.LastName = txtDoctorLast.Text.Trim();
            doctor.Specialty = cmbDoctorSpecialty.Text;
            doctor.Phone = txtDoctorPhone.Text.Trim();
            doctors.Add(doctor);
            ClearDoctorFields();
            RefreshAll();
        }

        private void EditDoctor()
        {
            Doctor doctor = GetSelectedDoctor();
            if (doctor == null)
            {
                MessageBox.Show("Select a doctor from the table.");
                return;
            }
            if (txtDoctorFirst.Text.Trim() == "" || txtDoctorLast.Text.Trim() == "" || txtDoctorPhone.Text.Trim() == "")
            {
                MessageBox.Show("Enter all doctor details.");
                return;
            }
            doctor.FirstName = txtDoctorFirst.Text.Trim();
            doctor.LastName = txtDoctorLast.Text.Trim();
            doctor.Specialty = cmbDoctorSpecialty.Text;
            doctor.Phone = txtDoctorPhone.Text.Trim();
            ClearDoctorFields();
            RefreshAll();
        }

        private void DeleteDoctor()
        {
            Doctor doctor = GetSelectedDoctor();
            if (doctor == null)
            {
                MessageBox.Show("Select a doctor from the table.");
                return;
            }
            foreach (Appointment appointment in appointments)
            {
                if (appointment.Doctor == doctor)
                {
                    MessageBox.Show("Delete this doctor's appointments before deleting the doctor.");
                    return;
                }
            }
            if (MessageBox.Show("Delete the selected doctor?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                doctors.Remove(doctor);
                ClearDoctorFields();
                RefreshAll();
            }
        }

        private Doctor GetSelectedDoctor()
        {
            if (gridDoctors.SelectedRows.Count == 0)
                return null;
            int id = Convert.ToInt32(gridDoctors.SelectedRows[0].Cells[0].Value);
            foreach (Doctor doctor in doctors)
                if (doctor.Id == id)
                    return doctor;
            return null;
        }

        private void ShowDoctor()
        {
            Doctor doctor = GetSelectedDoctor();
            if (doctor == null)
                return;
            txtDoctorFirst.Text = doctor.FirstName;
            txtDoctorLast.Text = doctor.LastName;
            cmbDoctorSpecialty.Text = doctor.Specialty;
            txtDoctorPhone.Text = doctor.Phone;
        }

        private void ClearDoctorFields()
        {
            txtDoctorFirst.Clear();
            txtDoctorLast.Clear();
            txtDoctorPhone.Clear();
            cmbDoctorSpecialty.SelectedIndex = 0;
        }

        private void AddAppointment()
        {
            Patient patient = cmbAppointmentPatient.SelectedItem as Patient;
            Doctor doctor = cmbAppointmentDoctor.SelectedItem as Doctor;
            if (patient == null || doctor == null)
            {
                MessageBox.Show("Add at least one patient and one doctor first.");
                return;
            }
            foreach (Appointment item in appointments)
            {
                if (item.Doctor == doctor && item.Date.Date == dtpAppointmentDate.Value.Date && item.Time == dtpAppointmentTime.Value.ToString("HH:mm"))
                {
                    MessageBox.Show("This doctor already has an appointment at the selected time.");
                    return;
                }
            }
            Appointment appointment = new Appointment();
            appointment.Id = nextAppointmentId++;
            appointment.Patient = patient;
            appointment.Doctor = doctor;
            appointment.Date = dtpAppointmentDate.Value.Date;
            appointment.Time = dtpAppointmentTime.Value.ToString("HH:mm");
            appointments.Add(appointment);
            RefreshAll();
        }

        private void DeleteAppointment()
        {
            if (gridAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an appointment from the table.");
                return;
            }
            int id = Convert.ToInt32(gridAppointments.SelectedRows[0].Cells[0].Value);
            Appointment selected = null;
            foreach (Appointment appointment in appointments)
                if (appointment.Id == id)
                    selected = appointment;
            if (selected != null && MessageBox.Show("Delete the selected appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                appointments.Remove(selected);
                RefreshAll();
            }
        }

        private void AddPayment()
        {
            Patient patient = cmbPaymentPatient.SelectedItem as Patient;
            decimal amount;
            if (patient == null || !decimal.TryParse(txtPaymentAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Select a patient and enter a valid payment amount.");
                return;
            }
            Payment payment = new Payment();
            payment.Id = nextPaymentId++;
            payment.Patient = patient;
            payment.Amount = amount;
            payment.Date = dtpPaymentDate.Value.Date;
            payments.Add(payment);
            txtPaymentAmount.Clear();
            RefreshAll();
        }

        private void DeletePayment()
        {
            if (gridPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a payment from the table.");
                return;
            }
            int id = Convert.ToInt32(gridPayments.SelectedRows[0].Cells[0].Value);
            Payment selected = null;
            foreach (Payment payment in payments)
                if (payment.Id == id)
                    selected = payment;
            if (selected != null && MessageBox.Show("Delete the selected payment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                payments.Remove(selected);
                RefreshAll();
            }
        }

        private void RefreshAll()
        {
            RefreshPatients();
            RefreshDoctors();
            RefreshAppointments();
            RefreshPayments();
            RefreshComboBoxes();
            lblPatientsCount.Text = patients.Count.ToString();
            lblDoctorsCount.Text = doctors.Count.ToString();
            lblAppointmentsCount.Text = appointments.Count.ToString();
            lblPaymentsCount.Text = payments.Count.ToString();
        }

        private void RefreshPatients()
        {
            gridPatients.Rows.Clear();
            string search = txtPatientSearch.Text.Trim().ToLower();
            foreach (Patient patient in patients)
            {
                string value = (patient.FirstName + " " + patient.LastName + " " + patient.Phone + " " + patient.Address).ToLower();
                if (value.Contains(search))
                    gridPatients.Rows.Add(patient.Id, patient.FirstName, patient.LastName, patient.Age, patient.Gender, patient.Phone, patient.Address);
            }
        }

        private void RefreshDoctors()
        {
            gridDoctors.Rows.Clear();
            string search = txtDoctorSearch.Text.Trim().ToLower();
            foreach (Doctor doctor in doctors)
            {
                string value = (doctor.FirstName + " " + doctor.LastName + " " + doctor.Specialty + " " + doctor.Phone).ToLower();
                if (value.Contains(search))
                    gridDoctors.Rows.Add(doctor.Id, doctor.FirstName, doctor.LastName, doctor.Specialty, doctor.Phone);
            }
        }

        private void RefreshAppointments()
        {
            gridAppointments.Rows.Clear();
            string search = txtAppointmentSearch.Text.Trim().ToLower();
            foreach (Appointment appointment in appointments)
            {
                string patientName = appointment.Patient.FirstName + " " + appointment.Patient.LastName;
                string doctorName = appointment.Doctor.FirstName + " " + appointment.Doctor.LastName;
                string value = (patientName + " " + doctorName + " " + appointment.Date.ToShortDateString() + " " + appointment.Time).ToLower();
                if (value.Contains(search))
                    gridAppointments.Rows.Add(appointment.Id, patientName, doctorName, appointment.Date.ToShortDateString(), appointment.Time);
            }
        }

        private void RefreshPayments()
        {
            gridPayments.Rows.Clear();
            string search = txtPaymentSearch.Text.Trim().ToLower();
            foreach (Payment payment in payments)
            {
                string patientName = payment.Patient.FirstName + " " + payment.Patient.LastName;
                string value = (patientName + " " + payment.Amount.ToString() + " " + payment.Date.ToShortDateString()).ToLower();
                if (value.Contains(search))
                    gridPayments.Rows.Add(payment.Id, patientName, payment.Amount.ToString("0.00") + " AZN", payment.Date.ToShortDateString());
            }
        }

        private void RefreshComboBoxes()
        {
            object selectedAppointmentPatient = cmbAppointmentPatient.SelectedItem;
            object selectedAppointmentDoctor = cmbAppointmentDoctor.SelectedItem;
            object selectedPaymentPatient = cmbPaymentPatient.SelectedItem;

            cmbAppointmentPatient.Items.Clear();
            cmbAppointmentDoctor.Items.Clear();
            cmbPaymentPatient.Items.Clear();

            foreach (Patient patient in patients)
            {
                cmbAppointmentPatient.Items.Add(patient);
                cmbPaymentPatient.Items.Add(patient);
            }
            foreach (Doctor doctor in doctors)
                cmbAppointmentDoctor.Items.Add(doctor);

            if (selectedAppointmentPatient != null && cmbAppointmentPatient.Items.Contains(selectedAppointmentPatient))
                cmbAppointmentPatient.SelectedItem = selectedAppointmentPatient;
            else if (cmbAppointmentPatient.Items.Count > 0)
                cmbAppointmentPatient.SelectedIndex = 0;

            if (selectedAppointmentDoctor != null && cmbAppointmentDoctor.Items.Contains(selectedAppointmentDoctor))
                cmbAppointmentDoctor.SelectedItem = selectedAppointmentDoctor;
            else if (cmbAppointmentDoctor.Items.Count > 0)
                cmbAppointmentDoctor.SelectedIndex = 0;

            if (selectedPaymentPatient != null && cmbPaymentPatient.Items.Contains(selectedPaymentPatient))
                cmbPaymentPatient.SelectedItem = selectedPaymentPatient;
            else if (cmbPaymentPatient.Items.Count > 0)
                cmbPaymentPatient.SelectedIndex = 0;
        }

        private class Patient
        {
            public int Id;
            public string FirstName;
            public string LastName;
            public int Age;
            public string Gender;
            public string Phone;
            public string Address;
            public override string ToString() { return FirstName + " " + LastName; }
        }

        private class Doctor
        {
            public int Id;
            public string FirstName;
            public string LastName;
            public string Specialty;
            public string Phone;
            public override string ToString() { return FirstName + " " + LastName; }
        }

        private class Appointment
        {
            public int Id;
            public Patient Patient;
            public Doctor Doctor;
            public DateTime Date;
            public string Time;
        }

        private class Payment
        {
            public int Id;
            public Patient Patient;
            public decimal Amount;
            public DateTime Date;
        }

        private void btnDoctorDelete_Click(object sender, EventArgs e)
        {

        }

        private void lblAppointmentDoctor_Click(object sender, EventArgs e)
        {

        }

        private void btnAppointmentAdd_Click(object sender, EventArgs e)
        {

        }
    }
}
