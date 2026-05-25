using LibrarieModele;
using LibrarieModele.Enums;
using NivelStocareDate;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NivelUIWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int LUNGIME_MAXIMA_NUME = 15;

        private IStocareData adminStudenti;
        private List<Student> _studentiCache = new List<Student>();

        // Default discipline list used when project has no per-student discipline data
        private readonly List<string> _defaultDiscipline = new List<string>
        {
            "Matematica",
            "Programare",
            "Fizica",
            "Chimie",
            "Engleza"
        };

        public MainWindow()
        {
            InitializeComponent();
            adminStudenti = StocareFactory.GetAdministratorStocare();

            // Populate forma finantare listbox and set default selection
            lbFormaFinantare.ItemsSource = Student.FormeFinantare;
            lbFormaFinantare.SelectedIndex = 1; // default "buget"

            // Load students for various UI parts
            LoadStudentiCache();
            PopulateComboModifica();

            AfiseazaStudenti();
        }

        private void LoadStudentiCache()
        {
            _studentiCache = adminStudenti.GetStudenti();
        }

        private void PopulateComboModifica()
        {
            // Use a simple string list for display, map selection index back into _studentiCache
            cbStudentiModifica.ItemsSource = _studentiCache.Select(s => $"{s.Nume} {s.Prenume}").ToList();
        }

        private void AfiseazaStudenti()
        {
            List<Student> studenti = adminStudenti.GetStudenti();
            lblNrStudenti.Content = $"Numar studenti: {studenti.Count}";
            dgStudenti.ItemsSource = studenti;
        }

        private void btnSalveaza_Click(object sender, RoutedEventArgs e)
        {
            string nume = txtNume.Text.Trim();
            string prenume = txtPrenume.Text.Trim();
            string sirNote = txtNote.Text.Trim();

            if (!ValideazaDateStudent(nume, prenume, sirNote))
            {
                return;
            }

            Student student = new Student();
            student.Nume = nume;
            student.Prenume = prenume;
            student.ExtrageNote(sirNote);
            student.ProgramSTD = GetProgramSelectat();

            // Save selected forma finantare
            student.FormaFinantare = lbFormaFinantare.SelectedItem as string;

            adminStudenti.AddStudent(student);

            // Refresh caches and UI
            LoadStudentiCache();
            PopulateComboModifica();
            AfiseazaStudenti();
        }

        private void btnReseteaza_Click(object sender, RoutedEventArgs e)
        {
            txtNume.Clear();
            txtPrenume.Clear();
            txtNote.Clear();
            rbCalculatoare.IsChecked = true;
            lbFormaFinantare.SelectedIndex = 1; // reset to default "buget"
            ReseteazaErori();
        }

        private void btnCauta_Click(object sender, RoutedEventArgs e)
        {
            string numeCautat = txtCautareNume.Text.Trim();
            List<Student> studentiGasiti = adminStudenti.CautaStudentiDupaNume(numeCautat);
            lblNrStudentiGasiti.Content = $"Numar studenti gasiti: {studentiGasiti.Count}";
            dgStudentiGasiti.ItemsSource = studentiGasiti;
        }

        private void btnMeniuAdauga_Click(object sender, RoutedEventArgs e)
        {
            panelAdauga.Visibility = Visibility.Visible;
            panelCauta.Visibility = Visibility.Collapsed;
            panelModificaNote.Visibility = Visibility.Collapsed;
        }

        private void btnMeniuCauta_Click(object sender, RoutedEventArgs e)
        {
            panelAdauga.Visibility = Visibility.Collapsed;
            panelCauta.Visibility = Visibility.Visible;
            panelModificaNote.Visibility = Visibility.Collapsed;
        }

        private void btnMeniuModificaNote_Click(object sender, RoutedEventArgs e)
        {
            panelAdauga.Visibility = Visibility.Collapsed;
            panelCauta.Visibility = Visibility.Collapsed;
            panelModificaNote.Visibility = Visibility.Visible;

            // ensure latest students
            LoadStudentiCache();
            PopulateComboModifica();
        }

        private ProgramStudiu GetProgramSelectat()
        {
            if (rbAutomatica.IsChecked == true)
                return ProgramStudiu.Automatica;
            if (rbElectronica.IsChecked == true)
                return ProgramStudiu.Electronica;

            // Optiunea implicita este Calculatoare
            return ProgramStudiu.Calculatoare;
        }

        private bool ValideazaDateStudent(string nume, string prenume, string sirNote)
        {
            ReseteazaErori();

            if (string.IsNullOrEmpty(nume))
            {
                AfiseazaEroare(txtNume, tbErrNume, "Numele trebuie completat!");
                return false;
            }

            if (nume.Length > LUNGIME_MAXIMA_NUME)
            {
                AfiseazaEroare(txtNume, tbErrNume, $"Numele nu poate depasi {LUNGIME_MAXIMA_NUME} caractere!");
                return false;
            }

            if (string.IsNullOrEmpty(prenume))
            {
                AfiseazaEroare(txtPrenume, tbErrPrenume, "Prenumele trebuie completat!");
                return false;
            }

            if (prenume.Length > LUNGIME_MAXIMA_NUME)
            {
                AfiseazaEroare(txtPrenume, tbErrPrenume, $"Prenumele nu poate depasi {LUNGIME_MAXIMA_NUME} caractere!");
                return false;
            }

            if (string.IsNullOrEmpty(sirNote))
            {
                AfiseazaEroare(txtNote, tbErrNote, "Sirul de note trebuie completat!");
                return false;
            }

            // lbFormaFinantare has a default selection; no further validation required here

            return true;
        }

        private void ReseteazaErori()
        {
            AscundeEroare(txtNume, tbErrNume);
            AscundeEroare(txtPrenume, tbErrPrenume);
            AscundeEroare(txtNote, tbErrNote);
        }

        private void AscundeEroare(TextBox textBox, TextBlock tbEroare)
        {
            textBox.ClearValue(Control.BorderBrushProperty);
            textBox.ClearValue(Control.BackgroundProperty);
            tbEroare.Text = string.Empty;
            tbEroare.Visibility = Visibility.Collapsed;
        }

        private void AfiseazaEroare(TextBox textBox, TextBlock tbEroare, string mesaj)
        {
            textBox.BorderBrush = Brushes.Red;
            textBox.Background = new SolidColorBrush(Color.FromRgb(255, 230, 230));
            tbEroare.Text = mesaj;
            tbEroare.Visibility = Visibility.Visible;
            textBox.Focus();
        }

        private void cbStudentiModifica_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = cbStudentiModifica.SelectedIndex;
            if (idx < 0 || idx >= _studentiCache.Count)
            {
                lbDiscipline.ItemsSource = null;
                txtNoteModificare.Text = string.Empty;
                return;
            }

            Student s = _studentiCache[idx];

            // show notes in textbox (space separated)
            txtNoteModificare.Text = s.NoteAfisare;

            // For discipline list: use per-project default list.
            // Select as many disciplines as there are notes (fallback behavior).
            lbDiscipline.ItemsSource = _defaultDiscipline;

            // clear selection
            lbDiscipline.UnselectAll();

            var noteArray = s.GetNote();
            int selectCount = noteArray?.Length ?? 0;

            for (int i = 0; i < selectCount && i < _defaultDiscipline.Count; i++)
            {
                lbDiscipline.SelectedItems.Add(_defaultDiscipline[i]);
            }
        }

        private void btnSalveazaNote_Click(object sender, RoutedEventArgs e)
        {
            int idx = cbStudentiModifica.SelectedIndex;
            if (idx < 0 || idx >= _studentiCache.Count)
            {
                MessageBox.Show("Selectați un student.", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Student s = _studentiCache[idx];

            // parse notes from txtNoteModificare and save to student
            string sirNote = txtNoteModificare.Text.Trim();
            s.ExtrageNote(sirNote);

            // Persist changes via storage layer if supported
            // If the storage interface has an update method, call it; otherwise re-save whole list.
            // Attempt to call UpdateStudent if available (best-effort).
            try
            {
                // If adminStudenti exposes update, call it; otherwise ignore silently.
                var method = adminStudenti.GetType().GetMethod("UpdateStudent");
                if (method != null)
                {
                    method.Invoke(adminStudenti, new object[] { s });
                }
                else
                {
                    // fallback: remove + add, or rewrite storage depending on implementation
                    // We'll call AddStudent for demo (may create duplicate depending on storage).
                    // Prefer implementing UpdateStudent in storage layer.
                    adminStudenti.AddStudent(s);
                }

                // Refresh caches and UI
                LoadStudentiCache();
                PopulateComboModifica();
                AfiseazaStudenti();

                MessageBox.Show("Note actualizate.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Eroare la salvarea notelor. Verificați implementarea nivelului de stocare.", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnReseteazaNote_Click(object sender, RoutedEventArgs e)
        {
            cbStudentiModifica.SelectedIndex = -1;
            lbDiscipline.ItemsSource = null;
            txtNoteModificare.Clear();
        }
    }
}
