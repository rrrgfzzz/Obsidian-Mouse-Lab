using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace TestSouris {
    // Conserve le nom affiché et les réglages de test pour chaque interface Windows.
    internal sealed class Profils {
        readonly Dictionary<string,string> noms=new Dictionary<string,string>();
        readonly Dictionary<string,string> reglages=new Dictionary<string,string>();
        readonly string fichier,fichierReglages;
        // Les versions antérieures pouvaient stocker le nom choisi sous forme
        // d'un indice. Conversion en texte au chargement, en lecture seule.
        static readonly string[] anciensNoms={
            "",
            "Darmoshark M3S Pro",
            "Logitech G Pro X Superlight",
            "Razer Viper",
            "Razer DeathAdder",
            "Logitech G502",
            "Logitech G305 / G203",
            "Razer Basilisk",
            "Glorious Model O",
            "ZOWIE EC",
            "ZOWIE FK",
            "Pulsar X2",
            "LAMZU Atlantis",
            "LAMZU Thorn",
            "Ninjutso Sora",
            "Finalmouse Ultralight",
            "SteelSeries Aerox",
            "SteelSeries Rival",
            "Darmoshark M3",
            "Endgame Gear OP1",
            "Endgame Gear XM",
            "WLmouse Beast X",
            "ATK F1",
            "VGN Dragonfly",
            "VXE R1",
            "Logitech MX Master",
            "Corsair Harpoon",
            "HyperX Pulsefire Haste",
            "ROCCAT Kone",
            "Pulsar Xlite",
            "GravaStar Mercury M"
        };
        internal static string Normalise(string s){return Regex.Replace((s??"").ToLowerInvariant().Replace('é','e').Replace('è','e').Replace('ê','e').Replace('à','a'),"[^a-z0-9]","");}
        internal static bool Clavier(string s){
            string a=Normalise(s);return a.Contains("mercuryv60")||a.Contains("keyboard")||a.Contains("clavier");
        }
        internal static string IdLocal(string chemin){
            if(String.IsNullOrEmpty(chemin))return "";
            using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(chemin.ToUpperInvariant()))).Replace("-","");
        }

        internal Profils(string config){
            if(String.IsNullOrEmpty(config))return;
            fichier=config+".noms";fichierReglages=config+".reglages";
            LireFichier(config+".souris",true);
            LireFichier(fichier,false);
            LireReglages();
        }
        void LireReglages(){
            try{
                if(!File.Exists(fichierReglages)||new FileInfo(fichierReglages).Length>131072)return;
                foreach(string ligne in File.ReadAllLines(fichierReglages,Encoding.UTF8)){
                    string[] v=ligne.Split('\t');
                    if(v.Length!=5||!Regex.IsMatch(v[0],"^[A-F0-9]{64}$"))continue;
                    int c,d,r,s;
                    if(Int32.TryParse(v[1],out c)&&Int32.TryParse(v[2],out d)&&Int32.TryParse(v[3],out r)&&Int32.TryParse(v[4],out s)
                        &&c>=0&&c<=3&&d>=0&&d<=3&&r>=0&&r<=200000&&s>=0&&s<=2)
                        reglages[v[0]]=v[1]+"\t"+v[2]+"\t"+v[3]+"\t"+v[4];
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        internal string LireReglages(Modele a){
            string v;
            return a!=null&&!String.IsNullOrEmpty(a.Cle)&&reglages.TryGetValue(a.Cle,out v)?v:"";
        }
        internal bool EcrireReglages(Modele a,int choix,int cm,int dpi,int seuil){
            if(a==null||String.IsNullOrEmpty(a.Cle))return false;
            reglages[a.Cle]=choix+"\t"+cm+"\t"+dpi+"\t"+seuil;
            if(fichierReglages==null)return false;
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(fichierReglages));
                var lignes=new List<string>();
                foreach(var q in reglages)lignes.Add(q.Key+"\t"+q.Value);
                File.WriteAllLines(fichierReglages,lignes.ToArray(),new UTF8Encoding(false));return true;
            }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
        }
        void LireFichier(string chemin,bool ancien){
            try{
                if(!File.Exists(chemin)||new FileInfo(chemin).Length>262144)return;
                foreach(string ligne in File.ReadAllLines(chemin,Encoding.UTF8)){
                    string[] v=ligne.Split('\t');
                    if(!Regex.IsMatch(v[0],"^[A-F0-9]{64}$"))continue;
                    if(ancien){
                        if(v.Length!=4&&v.Length!=9)continue;
                        string nom=Souris.Nettoyer(v[3]);int k;
                        if(nom==""&&Int32.TryParse(v[1],out k)&&k>0&&k<anciensNoms.Length)nom=anciensNoms[k];
                        if(nom!="")noms[v[0]]=nom;
                    }else if(v.Length==2)noms[v[0]]=Souris.Nettoyer(v[1]);
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        internal string Lire(Modele a){
            string nom;
            return a!=null&&noms.TryGetValue(a.Cle,out nom)?nom:"";
        }
        internal bool Ecrire(Modele a,string nom){
            if(a==null||String.IsNullOrEmpty(a.Cle))return false;
            noms[a.Cle]=Souris.Nettoyer(nom);
            if(fichier==null)return false;
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(fichier));
                var lignes=new List<string>();
                foreach(var q in noms)lignes.Add(q.Key+"\t"+q.Value);
                File.WriteAllLines(fichier,lignes.ToArray(),new UTF8Encoding(false));return true;
            }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
        }
    }

    internal sealed partial class Appli {
        IntPtr SourisReglages(){
            if(page==Lab)return CibleLab;
            if(page==Dpi&&fini&&resultats.Count>0&&resultats[0].dpiReference>=0&&resultats[0].source!=IntPtr.Zero)return resultats[0].source;
            if(testSource!=IntPtr.Zero)return testSource;
            return active;
        }
        void MemoriserReglages(){
            if(profils==null)return;
            IntPtr h=SourisReglages();Modele a;
            if(h!=IntPtr.Zero&&cache.TryGetValue(h,out a))profils.EcrireReglages(a,choix,cm,dpiChoisi,indiceSeuil);
        }
        void ChargerReglages(Modele a){
            if(profils==null||a==null)return;
            string v=profils.LireReglages(a);
            if(v=="")return;
            string[] p=v.Split('\t');
            int c,d,r,s;
            if(p.Length==4&&Int32.TryParse(p[0],out c)&&Int32.TryParse(p[1],out d)&&Int32.TryParse(p[2],out r)&&Int32.TryParse(p[3],out s)){
                if(c>=0&&c<=3)choix=c;
                if(d>=0&&d<=3)cm=d;
                if(r>=0&&r<=200000)dpiChoisi=r;
                if(s>=0&&s<=2)indiceSeuil=s;
            }
        }
    }
}
