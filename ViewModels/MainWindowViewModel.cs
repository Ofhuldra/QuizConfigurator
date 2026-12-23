using System;
using System.Collections.Generic;
using System.Text;
using QuizConfigurator.Models;

namespace QuizConfigurator.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private QuestionPack _activePack = new QuestionPack { Name = "Mitt första paket" };
        
        public QuestionPack ActivePack
        {
            get => _activePack;
            set
            {
                _activePack = value;
                RaisePropertyChanged();

            }
        }
        private ???_selectedQuestion;
        public  ??? SelectedQuestion
        {
            get
                set
                {
                    ??? = value;
                    RaisePropertyChanged();
                }


        }
    }
}
