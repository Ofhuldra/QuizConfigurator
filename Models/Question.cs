namespace QuizConfigurator.Models;

public class Question
{
    public string Query { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public string[] IncorrectAnswers { get; set; } = new string[3];
}