using System.Windows;

namespace ContactBook
{
    public partial class ContactWindow : Window
    {
        private MainViewModel viewModel;

        public ContactWindow(MainViewModel vm)
        {
            InitializeComponent();

            viewModel = vm;
        }

        private void Button_Click(object sender,
                                  RoutedEventArgs e)
        {
            if (txtName.Text == "" ||
                txtPhone.Text == "" ||
                txtEmail.Text == "" ||
                txtAddress.Text == "")
            {
                MessageBox.Show("Please fill all fields");

                return;
            }

            Contact contact = new Contact()
            {
                Name = txtName.Text,

                Phone = txtPhone.Text,

                Email = txtEmail.Text,

                Address = txtAddress.Text
            };

            viewModel.Contacts.Add(contact);

            MessageBox.Show("Contact Added");

            Close();
        }
    }
}