using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MentorMatch.ViewModels.Pages
{
    public class MentorsViewModel : BaseViewModel
    {
        private readonly IMentorDataProvider _mentorDataProvider;

        public ObservableCollection<MentorViewModel> Mentors { get; } = new ObservableCollection<MentorViewModel>();

        public MentorsViewModel(IMentorDataProvider mentorDataProvider)
        {
            _mentorDataProvider = mentorDataProvider;
        }

        public void ChargerDonnees()
        {
            Mentors.Clear();
            List<EtudiantMentor> mentors = _mentorDataProvider.GetTousMentorsAvecDemandes();

            foreach (EtudiantMentor mentor in mentors)
            {
                Mentors.Add(new MentorViewModel(mentor));
            }
        }
    }
}