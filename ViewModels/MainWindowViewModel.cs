using System;
using System.Collections.Generic;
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
        public MainWindowViewModel()
        {
            AddQuestionCommand = new RelayCommand(AddQuestion);
            RemoveQuestionCommand = new RelayCommand(RemoveQuestion);
            OpenPackOptionsCommand = new RelayCommand(OpenPackOptions);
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
        
    }
}
