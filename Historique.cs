using System;
using System.IO;
using System.Text;
using System.Globalization;
using System.Collections.Generic;

namespace TestSouris {
    // Score complet d'une session (fréquence, DPI, doubles clics) pour la progression.
    internal sealed class ScoreSession {
        public string Cle="",Nom="",Code="";
        public DateTime Date;
        public int Note,Hz,Cible,Dpi,Clic;
        public double Moyenne;
    }

    // Historique local : les 100 derniers résultats et les 60 derniers scores complets,
    // dans %LOCALAPPDATA%\ObsidianSouris. Format texte OBSH2 : une ligne par résultat,
    // une ligne préfixée par S pour chaque score. Les entrées relues reçoivent la
    // génération -1 et restent hors du Mouse Score de la session en cours.
    internal sealed class HistoriqueLocal {
        internal const int Maximum=100;
        internal const int MaximumScores=60;
        const long TailleMax=4L*1024*1024;
        readonly string fichier;
        internal readonly List<ScoreSession> Scores=new List<ScoreSession>();
        internal bool Invalide {get;private set;}
        internal HistoriqueLocal(string fichier){this.fichier=fichier;}
        static string EnBase64(string texte){return Convert.ToBase64String(Encoding.UTF8.GetBytes(texte??""));}
        static string DeBase64(string texte){
            try{return Encoding.UTF8.GetString(Convert.FromBase64String(texte??""));}catch(Exception){return null;}
        }
        static string NombreInv(double valeur){return valeur.ToString("R",CultureInfo.InvariantCulture);}
        static bool LireEntier(string texte,int min,int max,out int valeur){
            valeur=0;
            return Int32.TryParse(texte,NumberStyles.Integer,CultureInfo.InvariantCulture,out valeur)&&valeur>=min&&valeur<=max;
        }
        static bool LireDouble(string texte,double min,double max,out double valeur){
            valeur=0;
            return Double.TryParse(texte,NumberStyles.Float,CultureInfo.InvariantCulture,out valeur)&&!Double.IsNaN(valeur)&&!Double.IsInfinity(valeur)&&valeur>=min&&valeur<=max;
        }
        static string Ligne(Resultat a){
            var volumes=new StringBuilder();
            if(a.volumes!=null)for(int i=0;i<a.volumes.Length;i++){if(i>0)volumes.Append(',');volumes.Append(a.volumes[i]);}
            Modele souris=a.souris;
            return String.Join("\t",new string[]{
                a.date.Ticks.ToString(CultureInfo.InvariantCulture),a.type.ToString(CultureInfo.InvariantCulture),
                EnBase64(a.titre),EnBase64(a.score),EnBase64(a.detail),EnBase64(a.texte),
                a.cible.ToString(CultureInfo.InvariantCulture),a.stabilite.ToString(CultureInfo.InvariantCulture),
                a.meilleure.ToString(CultureInfo.InvariantCulture),NombreInv(a.moyenne),a.duree.ToString(CultureInfo.InvariantCulture),
                a.pauses.ToString(CultureInfo.InvariantCulture),volumes.ToString(),NombreInv(a.dpiMesure),
                a.dpiReference.ToString(CultureInfo.InvariantCulture),a.paires.ToString(CultureInfo.InvariantCulture),
                a.alertes.ToString(CultureInfo.InvariantCulture),a.seuil.ToString(CultureInfo.InvariantCulture),
                EnBase64(souris==null?null:souris.Nom),EnBase64(souris==null?null:souris.Code),EnBase64(souris==null?null:souris.Origine)
            });
        }
        static Resultat LireLigne(string ligne){
            if(String.IsNullOrEmpty(ligne))return null;
            string[] v=ligne.Split('\t');
            if(v.Length!=21)return null;
            long ticks;int type,cible,stabilite,meilleure,duree,pauses,dpiReference,paires,alertes,seuil;
            double moyenne,dpiMesure;
            if(!Int64.TryParse(v[0],NumberStyles.Integer,CultureInfo.InvariantCulture,out ticks)||ticks<DateTime.MinValue.Ticks||ticks>DateTime.MaxValue.Ticks)return null;
            if(!LireEntier(v[1],0,100,out type)
                ||!LireEntier(v[6],0,1000000,out cible)
                ||!LireEntier(v[7],0,100,out stabilite)
                ||!LireEntier(v[8],0,10000000,out meilleure)
                ||!LireDouble(v[9],0,10000000,out moyenne)
                ||!LireEntier(v[10],0,3600,out duree)
                ||!LireEntier(v[11],0,100000,out pauses)
                ||!LireDouble(v[13],0,10000000,out dpiMesure)
                ||!LireEntier(v[14],-1,1000000,out dpiReference)
                ||!LireEntier(v[15],0,10000000,out paires)
                ||!LireEntier(v[16],0,10000000,out alertes)
                ||!LireEntier(v[17],0,10000,out seuil))return null;
            string titre=DeBase64(v[2]),score=DeBase64(v[3]),detail=DeBase64(v[4]),texte=DeBase64(v[5]);
            string nom=DeBase64(v[18]),code=DeBase64(v[19]),origine=DeBase64(v[20]);
            if(titre==null||score==null||detail==null||texte==null||nom==null||code==null||origine==null)return null;
            int[] volumes=null;
            if(v[12].Length>0){
                string[] parts=v[12].Split(',');
                if(parts.Length>1000)return null;
                volumes=new int[parts.Length];
                for(int i=0;i<parts.Length;i++)if(!LireEntier(parts[i],0,1000000,out volumes[i]))return null;
            }
            var r=new Resultat{type=type,titre=titre,score=score,detail=detail,texte=texte,cible=cible,stabilite=stabilite,
                meilleure=meilleure,moyenne=moyenne,duree=duree,pauses=pauses,volumes=volumes,dpiMesure=dpiMesure,
                dpiReference=dpiReference,paires=paires,alertes=alertes,seuil=seuil,date=new DateTime(ticks),source=IntPtr.Zero,generation=-1};
            r.souris=nom==""&&code==""&&origine==""?null:new Modele(nom,code,origine,"");
            return r;
        }
        static string LigneScore(ScoreSession s){
            return String.Join("\t",new string[]{"S",EnBase64(s.Cle),s.Date.Ticks.ToString(CultureInfo.InvariantCulture),
                s.Note.ToString(CultureInfo.InvariantCulture),s.Hz.ToString(CultureInfo.InvariantCulture),
                s.Cible.ToString(CultureInfo.InvariantCulture),NombreInv(s.Moyenne),s.Dpi.ToString(CultureInfo.InvariantCulture),
                s.Clic.ToString(CultureInfo.InvariantCulture),EnBase64(s.Nom),EnBase64(s.Code)});
        }
        static ScoreSession LireScore(string[] v){
            if(v.Length!=11)return null;
            long ticks;int note,hz,cible,dpi,clic;double moyenne;
            if(!Int64.TryParse(v[2],NumberStyles.Integer,CultureInfo.InvariantCulture,out ticks)||ticks<DateTime.MinValue.Ticks||ticks>DateTime.MaxValue.Ticks)return null;
            if(!LireEntier(v[3],0,100,out note)||!LireEntier(v[4],0,100,out hz)||!LireEntier(v[5],0,1000000,out cible)
                ||!LireDouble(v[6],0,10000000,out moyenne)||!LireEntier(v[7],0,100,out dpi)||!LireEntier(v[8],0,100,out clic))return null;
            string cle=DeBase64(v[1]),nom=DeBase64(v[9]),code=DeBase64(v[10]);
            if(cle==null||nom==null||code==null)return null;
            return new ScoreSession{Cle=cle,Nom=nom,Code=code,Date=new DateTime(ticks),Note=note,Hz=hz,Cible=cible,Moyenne=moyenne,Dpi=dpi,Clic=clic};
        }
        static bool Entete(string[] lignes){return lignes.Length>0&&(lignes[0]=="OBSH1"||lignes[0]=="OBSH2");}
        static int LireLignes(string[] lignes,List<Resultat> resultats,List<ScoreSession> scores){
            int lues=0;
            for(int i=1;i<lignes.Length;i++){
                string l=lignes[i];
                if(l.StartsWith("S\t",StringComparison.Ordinal)){
                    if(scores.Count>=MaximumScores)continue;
                    ScoreSession s=LireScore(l.Split('\t'));
                    if(s!=null){scores.Add(s);lues++;}
                }else if(resultats.Count<Maximum){
                    Resultat r=LireLigne(l);
                    if(r!=null){resultats.Add(r);lues++;}
                }
            }
            return lues;
        }
        internal void Charger(List<Resultat> resultats){
            Invalide=false;Scores.Clear();
            if(String.IsNullOrEmpty(fichier)||!File.Exists(fichier))return;
            try{
                if(new FileInfo(fichier).Length>TailleMax){Invalide=true;return;}
                string[] lignes=File.ReadAllLines(fichier,Encoding.UTF8);
                if(!Entete(lignes)){Invalide=true;return;}
                int lues=LireLignes(lignes,resultats,Scores);
                if(lignes.Length>1&&lues==0)Invalide=true;
            }catch(Exception){Invalide=true;}
        }
        internal bool Sauver(List<Resultat> resultats){
            if(String.IsNullOrEmpty(fichier))return true;
            if(Ecrire(fichier,resultats,Scores)){Invalide=false;return true;}
            return false;
        }
        internal bool Effacer(){
            Scores.Clear();
            if(String.IsNullOrEmpty(fichier))return true;
            try{
                if(File.Exists(fichier))File.Delete(fichier);
                Invalide=false;
                return true;
            }catch(Exception){return false;}
        }
        internal static bool Ecrire(string chemin,List<Resultat> resultats,List<ScoreSession> scores){
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(chemin));
                int nr=Math.Min(resultats.Count,Maximum),ns=Math.Min(scores.Count,MaximumScores);
                var lignes=new string[nr+ns+1];lignes[0]="OBSH2";
                for(int i=0;i<nr;i++)lignes[i+1]=Ligne(resultats[i]);
                for(int i=0;i<ns;i++)lignes[nr+i+1]=LigneScore(scores[i]);
                File.WriteAllLines(chemin,lignes,new UTF8Encoding(false));
                return true;
            }catch(Exception){return false;}
        }
        internal static bool Lire(string chemin,List<Resultat> resultats,List<ScoreSession> scores){
            try{
                if(String.IsNullOrEmpty(chemin)||!File.Exists(chemin)||new FileInfo(chemin).Length>TailleMax)return false;
                string[] lignes=File.ReadAllLines(chemin,Encoding.UTF8);
                if(!Entete(lignes))return false;
                return LireLignes(lignes,resultats,scores)>0;
            }catch(Exception){return false;}
        }
    }
}
