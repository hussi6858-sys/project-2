using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ContactBook
{
    public class MainViewModel : BaseViewModel
    {
        public ObservableCollection<Contact> Contacts { get; set; }

        public ObservableCollection<Contact> FilteredContacts { get; set; }

        private Contact selectedContact;

        public Contact SelectedContact
        {
            get { return selectedContact; }

            set
            {
                selectedContact = value;

                OnPropertyChanged(nameof(SelectedContact));
            }
        }

        private string searchText;

        public string SearchText
        {
            get { return searchText; }

            set
            {
                searchText = value;

                SearchContacts();

                OnPropertyChanged(nameof(SearchText));
            }
        }

        public ICommand AddContactCommand { get; set; }

        public ICommand DeleteContactCommand { get; set; }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();

            FilteredContacts = new ObservableCollection<Contact>();

            AddContactCommand =
                new RelayCommand(OpenContactWindow);

            DeleteContactCommand =
                new RelayCommand(DeleteContact);
        }

        private void OpenContactWindow()
        {
            ContactWindow window =
                new ContactWindow(this);

            window.ShowDialog();

            RefreshContacts();
        }

        private void DeleteContact()
        {
            if (SelectedContact != null)
            {
                Contacts.Remove(SelectedContact);

                RefreshContacts();
            }
        }

        public void RefreshContacts()
        {
            FilteredContacts.Clear();

            foreach (var contact in Contacts)
            {
                FilteredContacts.Add(contact);
            }
        }

        private void SearchContacts()
        {
            FilteredContacts.Clear();

            foreach (var contact in Contacts)
            {
                if (contact.Name.ToLower()
                    .Contains(SearchText.ToLower()))
                {
                    FilteredContacts.Add(contact);
                }
            }
        }
    }
}