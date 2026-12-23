using System;
using System.Collections.ObjectModel;
using System.Text;

namespace QuizConfigurator.Models
{
    public enum Difficulty { Easy, Medium, Hard}
    public class QuestionPack
    {
        public string Name { get; set; } = string.Empty;
        public Difficulty Difficulty { get; set; } = Difficulty.Medium;
        public int TimeLimitInSeconds { get; set; } = 30;
        public ObservableCollection<Question> Questions { get; set; } = new ObservableCollection<Question>();

    }
}
