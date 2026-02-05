using System.Text.Json;

namespace LIB_BDD_REGIONS
{

    public class REGION
    {
        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string slug { get; set; }

        public override string ToString()
        {
            return name;
        }
    }


    public class DEPARTEMENT
    {
        public int id { get; set; }
        public string region_code { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string slug { get; set; }

        public override string ToString()
        {
            return name;
        }
    }



    public class VILLE
    {
        public int id { get; set; }
        public string department_code { get; set; }
        public string insee_code { get; set; }
        public string zip_code { get; set; }
        public string name { get; set; }
        public string slug { get; set; }
        public float gps_lat { get; set; }
        public float gps_lng { get; set; }


        public override string ToString()
        {
            return name;
        }
    }


    public class BDD_REGION
    {
        List<REGION> Regions;
        List<DEPARTEMENT> Departements;
        List<VILLE> Villes;

        const string NOM_FICHIER_VILLE = "cities.json";
        const string NOM_FICHIER_REGION = "regions.json";
        const string NOM_FICHIER_DEPARTEMENT = "departments.json";

        public BDD_REGION()
        {
            Regions = new List<REGION>();
            Departements = new List<DEPARTEMENT>();
            Villes = new List<VILLE>();
            Chargement();
        }

        public void Chargement()
        {
            string data_json_region = File.ReadAllText(NOM_FICHIER_REGION);
            string data_json_ville = File.ReadAllText(NOM_FICHIER_VILLE);
            string data_json_dprtm = File.ReadAllText(NOM_FICHIER_DEPARTEMENT);

            Regions =  JsonSerializer.Deserialize<List<REGION>>(data_json_region);
            Departements = JsonSerializer.Deserialize<List<DEPARTEMENT>>(data_json_dprtm);
            Villes = JsonSerializer.Deserialize<List<VILLE>>(data_json_ville);
        }

        public List<REGION> Retourner_Regions()
        {
            return Regions;
        }

        public List<DEPARTEMENT> Retourner_Departements()
        {
            return Departements;
        }

        public List<VILLE> Retourner_Ville()
        {
            return Villes;
        }
        
        public List<DEPARTEMENT> Retourner_Departement_Par_Code_Region(string P_Code_Region)
        {
            List<DEPARTEMENT> liste_Dept = new List<DEPARTEMENT>();

            foreach (var Departement in Departements)
            {
                if(Departement.region_code == P_Code_Region)
                {
                    liste_Dept.Add(Departement);
                }
            }

            return liste_Dept;

        }

        public List<VILLE> Retourner_Villes_Par_Code_Dpt(string P_Code_Dpt)
        {
            List<VILLE> liste_Ville = new List<VILLE>();

            foreach (var Ville in Villes)
            {
                if (Ville.department_code == P_Code_Dpt)
                {
                    liste_Ville.Add(Ville);
                }
            }

            return liste_Ville;

        }


    }
}
