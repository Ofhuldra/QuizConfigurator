using QuizConfigurator.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;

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
                _selectedQuestion = value;
                RaisePropertyChanged();
            }
        }

        public RelayCommand AddQuestionCommand { get; }
        public RelayCommand RemoveQuestionCommand { get; }
        public RelayCommand OpenPackOptionsCommand { get; }
        public RelayCommand NewPackCommand { get; }
        public RelayCommand DeletePackCommand { get; }
        public RelayCommand ShowPlayerCommand { get; }
        public RelayCommand ShowEditorCommand { get; }
        public RelayCommand AnswerCommand { get; }
        public RelayCommand ExitCommand { get; }

        public MainWindowViewModel()
        {
            Packs.Add(ActivePack);
            AddQuestionCommand = new RelayCommand(AddQuestion, p => IsEditing);
            RemoveQuestionCommand = new RelayCommand(RemoveQuestion, p => IsEditing);
            OpenPackOptionsCommand = new RelayCommand(OpenPackOptions, p => IsEditing);
            NewPackCommand = new RelayCommand(CreateNewPack, p => IsEditing);
            DeletePackCommand = new RelayCommand(DeletePack, p => IsEditing);
            ShowPlayerCommand = new RelayCommand(ShowPlayer, p => IsEditing);
            AnswerCommand = new RelayCommand(Answer);
            ShowEditorCommand = new RelayCommand(ShowEditor);
            _timer.Tick += Timer_Tick;
            ExitCommand = new RelayCommand(Exit);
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

        private bool _isPlaying;
        public bool IsEditing => !IsPlaying;

        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                _isPlaying = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(IsEditing));
            }
        }

        private List<Question> _playQuestions = new List<Question>();
        private int _currentIndex;
        private int _score;

        private Question? _currentQuestion;

        public Question? CurrentQuestion
        {
            get => _currentQuestion;
            set
            {
                _currentQuestion = value;
                RaisePropertyChanged();
            }
        }

        private string[] _currentAnswers = new string[4];

        public string[] CurrentAnswers
        {
            get => _currentAnswers;
            set
            {
                _currentAnswers = value;
                RaisePropertyChanged();
            }
        }

        private string _progressText = string.Empty;

        public string ProgressText
        {
            get => _progressText;
            set
            {
                _progressText = value;
                RaisePropertyChanged();
            }
        }

        private bool _hasAnswered;

        private string _feedbackText = string.Empty;

        public string FeedbackText
        {
            get => _feedbackText;
            set
            {
                _feedbackText = value;
                RaisePropertyChanged();
            }
        }

        private readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

        private int _timeLeft;

        public int TimeLeft
        {
            get => _timeLeft;
            set
            {
                _timeLeft = value;
                RaisePropertyChanged();
            }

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
            if (Packs.Count <= 1)
                return;
            Packs.Remove(ActivePack);
            ActivePack = Packs[0];
        }

        private int _round;
        private void ShowPlayer(object? parameter)
        {
            if (ActivePack.Questions.Count == 0)
                return;
            _playQuestions = ActivePack.Questions.OrderBy(a => Random.Shared.Next()).ToList();
            _currentIndex = 0;
            _score = 0;
            _round++;
            FeedbackText = string.Empty;
            ShowQuestion();
            IsPlaying = true;
        }

        private void ShowQuestion()
        {
            CurrentQuestion = _playQuestions[_currentIndex];
            CurrentAnswers = CurrentQuestion.IncorrectAnswers
                .Append(CurrentQuestion.CorrectAnswer)
                .OrderBy(a => Random.Shared.Next())
                .ToArray();
            ProgressText = $"Question {_currentIndex + 1} of {_playQuestions.Count}";
            _hasAnswered = false;
            TimeLeft = ActivePack.TimeLimitInSeconds;
            _timer.Start();
        }

        private async void Answer(object? parameter)
        {
            if (CurrentQuestion is null || _hasAnswered)
                return;
            _hasAnswered = true;
            _timer.Stop();

            if (parameter as string == CurrentQuestion.CorrectAnswer)
            {
                _score++;
                FeedbackText = "Rätt! Yay!";
            }
            else
            {
                FeedbackText = $"Tyvärr är detta Fel! Rätt svar är: {CurrentQuestion.CorrectAnswer}";
            }
            
            var round = _round;
            await Task.Delay(3500);
            if (round != _round || !IsPlaying)
                return;
            FeedbackText = string.Empty;
            NextQuestion();
        }

        private void NextQuestion()
        {
            _currentIndex++;
            if (_currentIndex < _playQuestions.Count)
            {
                ShowQuestion();
            }
            else
            {
                CurrentQuestion = null;
                CurrentAnswers = new string[4];
                ProgressText = "Klart";
                FeedbackText = $"Du fick {_score}  av {_playQuestions.Count} rätt";
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            TimeLeft--;
            if (TimeLeft <= 0)
                Answer(null);
        }

        private void Exit(object? parameter)
        {
            Application.Current.MainWindow.Close();
        }

        private void ShowEditor(object? parameter)
        {
            _timer.Stop();
            IsPlaying = false;
        }

        private static readonly string SaveFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QuizConfigurator");

        private static readonly string SavePath = Path.Combine(SaveFolder, "packs.json");

        public async Task SavePacksAsync()
        {
            try
            {
                Directory.CreateDirectory(SaveFolder);
                var json = JsonSerializer.Serialize(Packs, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(SavePath, json);
            }

            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"kunde inte spara frågepaket:\n{ex.Message}", "Save error");
            }
        }

        public async Task LoadPacksAsync()
        {    
            if (!File.Exists(SavePath))
                return;
            
            try
            {
                var json = await File.ReadAllTextAsync(SavePath);
                var packs = JsonSerializer.Deserialize<List<QuestionPack>>(json);
                if (packs is null || packs.Count == 0)
                    return;
                Packs.Clear();
                foreach (var pack in packs)
                    Packs.Add(pack);
                ActivePack = Packs[0];
            }
            catch (Exception ex) when (ex is JsonException || ex is IOException)
            {
                MessageBox.Show($"Kunde inte läsa sparade frågepaket:\n{ex.Message}", "Load error");
            }

            
        }

    
    }
}
