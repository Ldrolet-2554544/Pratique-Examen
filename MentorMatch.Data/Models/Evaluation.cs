using MentorMatch.Data.Models.TypesEnum;

namespace MentorMatch.Data.Models
{
    public class Evaluation
    {
        public int id { get; set; }

        public string CommentaireMentor { get; set; }

        public string CommentaireEtudiant { get; set; }

        public int DemandeMentoratid { get; set; }

        public DemandeMentorat DemandeMentorat { get; set; }

        public int NoteGlobale { get; set; }

        public Evaluation(string CommentaireMentor = "", string CommentaireEtudiant = "")
        {
            this.CommentaireMentor = CommentaireMentor;
            this.CommentaireEtudiant = CommentaireEtudiant;
        }

    }
}