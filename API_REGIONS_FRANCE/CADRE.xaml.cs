using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LIB_BDD_REGIONS;

namespace API_REGIONS_FRANCE
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class CADRE : Window
    {
        BDD_REGION Infos_France;
        public CADRE()
        {
            InitializeComponent();
            Infos_France = new BDD_REGION();
            Charger_Listes();
        }

        public void Charger_Listes()
        {
            Lbx_Regions.ItemsSource = Infos_France.Retourner_Regions();
            Lbx_Regions.DisplayMemberPath = "name";

            Lbx_Dpts.ItemsSource = Infos_France.Retourner_Departements();
            Lbx_Dpts.DisplayMemberPath = "name";

            Lbx_Villes.ItemsSource = Infos_France.Retourner_Ville();
            Lbx_Villes.DisplayMemberPath = "name";

            
        }

        private void Lbx_Regions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            REGION Region_selectionne = (REGION)Lbx_Regions.SelectedItem;

            if (Lbx_Regions.SelectedItem != null)
            {
                Lbx_Dpts.ItemsSource = Infos_France.Retourner_Departement_Par_Code_Region(Region_selectionne.code);
                Lbx_Dpts.DisplayMemberPath = "name";

            }
        }

        private void Lbx_Dpts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DEPARTEMENT Dpt_selectionne = (DEPARTEMENT)Lbx_Dpts.SelectedItem;

            if (Lbx_Dpts.SelectedItem != null)
            {
                Lbx_Villes.ItemsSource = Infos_France.Retourner_Villes_Par_Code_Dpt(Dpt_selectionne.code);
                Lbx_Villes.DisplayMemberPath = "name";

            }
        }

        private void Lbx_Villes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            VILLE Ville_selectionne = (VILLE)Lbx_Villes.SelectedItem;

            if  (Lbx_Villes.SelectedItem != null)
            {
                tbx_gps_last.Text = Ville_selectionne.gps_lat.ToString();
                tbx_gps_lng.Text = Ville_selectionne.gps_lng.ToString();
                tbx_insee.Text = Ville_selectionne.insee_code;
                tbx_zîp_code.Text = Ville_selectionne.zip_code;
            }
        }
    }
}