using System.Text.RegularExpressions;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PhoneDirectoryAssignment4._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            panelAddContact.Hide();
            SearchPanel.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ContactsGrid.DataSource = PhoneDirectory.Contacts.Values.ToList();

        }

        private void toolStripAdd_Click(object sender, EventArgs e)
        {
            panelAddContact.Show();
        }

        private void btnDisregardAdd_Click(object sender, EventArgs e)
        {
            txtFirstAdd.Clear();
            txtLastAdd.Clear();
            txtMobileAdd.Clear();
            txtHomeAdd.Clear();
            txtEmailAdd.Clear();
            panelAddContact.Hide();
            ContactsGrid.DataSource = null;
            ContactsGrid.DataSource = PhoneDirectory.Contacts.Values.ToList();

        }

        private void txtMobileAdd_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtMobileAdd.Text))
                e.Cancel = false;
            else if (!IsValidPhoneNumber(txtMobileAdd.Text.ToString()))
            {
                DialogResult result = MessageBox.Show($"{txtHomeAdd.Text} is invalid format. Would you like to try again?", "Warning", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    txtHomeAdd.Clear();
                    e.Cancel = true;
                }
                else
                {
                    txtHomeAdd.Clear();
                    e.Cancel = false;
                }
            }

        }

        //regex format
        public static Regex emailRegex = new Regex(@"^[^@\s]+@[^@\s]+.[^@\s]+$");
        public static Regex phoneRegex = new Regex(@"^(\$$[0-9]{3}\$$|[0-9]{3})[\\s\\-]?[0-9]{3}[\\s\\-]?[0-9]{4}$");
        public static bool IsValidPhoneNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                return false;
            }
            return phoneRegex.IsMatch(number.Trim());
        }

        //validating input into fields
        private void txtHomeAdd_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtHomeAdd.Text))
                e.Cancel = false;
            else if (!IsValidPhoneNumber(txtHomeAdd.Text.ToString()))
            {
                DialogResult result = MessageBox.Show($"{txtHomeAdd.Text} is invalid format. Would you like to try again?", "Warning", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    txtHomeAdd.Clear();
                    e.Cancel = true;
                }
                else
                {
                    txtHomeAdd.Clear();
                    e.Cancel = false;
                }
            }

        }


        //pattern for email
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }
            return emailRegex.IsMatch(email.Trim());

        }

        private void txtEmailAdd_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!IsValidEmail(txtEmailAdd.Text))
            {
                DialogResult result = MessageBox.Show($"{txtHomeAdd.Text} is invalid format. Would you like to try again?", "Warning", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    txtHomeAdd.Clear();
                    e.Cancel = true;
                }
                else
                {
                    txtHomeAdd.Clear();
                }
            }
        }

        private void btnSubmitAdd_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtFirstAdd.Text))
                MessageBox.Show("Missing first name ", "Missing name!", MessageBoxButtons.OK);
            else if (string.IsNullOrEmpty(txtHomeAdd.Text.ToString()) && (string.IsNullOrEmpty(txtMobileAdd.Text.ToString())))
                MessageBox.Show("Missing either home or mobile number ", "Missing nmber!", MessageBoxButtons.OK);
            else
            {
                //only adding information to filled data
                Person obj = new Person();
                obj.FirstName = txtFirstAdd.Text;
                if (!string.IsNullOrEmpty(txtLastAdd.Text.ToString()))
                    obj.LastName = txtLastAdd.Text;
                if (!string.IsNullOrEmpty(txtEmailAdd.Text.ToString()))
                    obj.EmailAddress = txtEmailAdd.Text;
                if (!string.IsNullOrEmpty(txtMobileAdd.Text.ToString()))
                    obj.MobileNumber = txtMobileAdd.Text;
                if (!string.IsNullOrEmpty(txtHomeAdd.Text.ToString()))
                    obj.HomeNumber = txtHomeAdd.Text;

                try
                {
                    //add to data for grid
                    PhoneDirectory.Contacts.Add(obj.FirstName, obj);
                    ContactsGrid.DataSource = null;
                    ContactsGrid.DataSource = PhoneDirectory.Contacts.Values.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Errror: {ex.Message}", "ERROR");
                }
                finally
                {
                    btnDisregardAdd.PerformClick();
                }
            }

        }

        private void toolRemove_Click(object sender, EventArgs e)
        {
            //double check it they want to delete
            var result = MessageBox.Show("Are you sure you would like to delete employee?", "Warning", MessageBoxButtons.YesNo);

            //user changed their mind
            if (result != DialogResult.Yes)
                return;

            //sets currentRow 
            var currentRow = ContactsGrid.CurrentRow;
            if (currentRow == null)
            {
                MessageBox.Show("No contact selected.", "Information", MessageBoxButtons.OK);
                return;
            }

            //
            if (currentRow.DataBoundItem is not Person person)
            {
                MessageBox.Show("Selected row is not a contact.", "Error", MessageBoxButtons.OK);
                return;
            }

            //gets the key value 
            string? keyToRemove = null;
            foreach (var keyValue in PhoneDirectory.Contacts)
            {
                if (ReferenceEquals(keyValue.Value, person))
                {
                    keyToRemove = keyValue.Key;
                    break;
                }
            }

            if (string.IsNullOrEmpty(keyToRemove))
                keyToRemove = person.FirstName;

            if (string.IsNullOrEmpty(keyToRemove))
            {
                MessageBox.Show("Unable to determine contact key.", "Error", MessageBoxButtons.OK);
                return;
            }

            if (PhoneDirectory.Contacts.Remove(keyToRemove))
            {
                ContactsGrid.DataSource = null;
                ContactsGrid.DataSource = PhoneDirectory.Contacts.Values.ToList();
            }
            else
            {
                MessageBox.Show("Contact not found in the directory.", "Error", MessageBoxButtons.OK);
            }
        }

        private void txtSearchFirst_TextChanged_1(object sender, EventArgs e)
        {
            SearchPanel.Show();
            //clear everytime
            string userInput = txtSearchFirst.Text;
            PhoneDirectory.searchPersons.Clear();

            //if no input 
            if (string.IsNullOrWhiteSpace(userInput))
            {
                ContactsGrid.DataSource = null;
                ContactsGrid.DataSource = PhoneDirectory.Contacts.Values.ToList();
                return;
            }

            foreach (var record in PhoneDirectory.Contacts)
            {
                if (record.Key.StartsWith(userInput, StringComparison.OrdinalIgnoreCase))
                {
                    PhoneDirectory.searchPersons[record.Key] = record.Value;
                }
            }

            ContactsGrid.DataSource = null;
            ContactsGrid.DataSource = PhoneDirectory.searchPersons.Values.ToList();


        }

        private void toolSearch_Click(object sender, EventArgs e)
        {
            SearchPanel.Show();
            txtSearchFirst.Show();
        }
    }
}
