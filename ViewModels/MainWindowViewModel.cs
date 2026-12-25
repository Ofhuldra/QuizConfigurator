using System;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using QuizConfigurator.Models;
using System.Windows;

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

        public Difficulty[] Difficulties { get; } = Enum.GetValues<Difficulty>();
        public ObservableCollection<QuestionPack> Packs { get; } = new ObservableCollection<QuestionPack>();
        
        public QuestionPack? NewPack { get; set; }
        private Question? _selectedQuestion;
        public Question? SelectedQuestion
        {
            get => _selectedQuestion;
            set
            {
                _selectedQuestion= value;
                RaisePropertyChanged();
            }
        }
        public RelayCommand AddQuestionCommand { get; }
        public RelayCommand RemoveQuestionCommand { get; }
        public RelayCommand OpenPackOptionsCommand { get; }
        public RelayCommand NewPackCommand { get; }
        public RelayCommand DeletePackCommand { get; }


        public MainWindowViewModel()
        {
            Packs.Add(ActivePack);
            AddQuestionCommand = new RelayCommand(AddQuestion);
            RemoveQuestionCommand = new RelayCommand(RemoveQuestion);
            OpenPackOptionsCommand = new RelayCommand(OpenPackOptions);
            NewPackCommand = new RelayCommand(CreateNewPack);
            DeletePackCommand = new RelayCommand(DeletePack);
        }

        private void AddQuestion(object? parameter)
        {
            var question = new Question { Query = "New Question" };
            ActivePack.Questions.Add(question);
            SelectedQuestion = question;
        }

        private void RemoveQuestion(object? parameter)
        {
            if (SelectedQuestion is null)
                return;
            ActivePack.Questions.Remove(SelectedQuestion);
        }

        private void OpenPackOptions(object? parameter)
        {
            var dialog = new PackOptionsDialog
            {
                DataContext = this, Owner = Application.Current.MainWindow

            };
            dialog.ShowDialog();
        }

        private void CreateNewPack(object? parameter)
        {
            NewPack = new QuestionPack { Name = "New Pack" };
            var dialog = new CreateNewPackDialog { DataContext = this, Owner = Application.Current.MainWindow };
            if (dialog.ShowDialog() == true && NewPack is not null)
            {
                Packs.Add(NewPack);
                ActivePack = NewPack;
            }
        }

        private void DeletePack(object? parameter)
        {
            if (Packs.Count <=1)
                return;
            Packs.Remove(ActivePack);
        }
        
    }
}
