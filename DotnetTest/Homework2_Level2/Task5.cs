public interface IReportFormatter
{
    string SupportedType { get; }
    string Format(List<Measurement> data);
}

public interface IReportSender
{
    void Send(string content, string destination);
}

public class CsvFormatter : IReportFormatter
{
    public string SupportedType => "csv";
    public string Format(List<Measurement> data) =>
        string.Join("\n", data.Select(d => $"{d.Timestamp},{d.Value}"));
}

public class JsonFormatter : IReportFormatter
{
    public string SupportedType => "json";
    public string Format(List<Measurement> data) =>
        "[" + string.Join(",", data.Select(d => $"{{\"t\":\"{d.Timestamp}\",\"v\":{d.Value}}}")) + "]";
}

public class SmtpSender : IReportSender
{
    public void Send(string content, string destination)
    {
        using var smtp = new System.Net.Mail.SmtpClient("smtp.company.local");
        smtp.Send("reports@company.local", destination, "Звіт", content);
    }
}

public class ReportGenerator
{
    private readonly IEnumerable<IReportFormatter> _formatters;
    private readonly IReportSender _sender;

    public ReportGenerator(IEnumerable<IReportFormatter> formatters, IReportSender sender)
    {
        _formatters = formatters;
        _sender = sender;
    }

    public void GenerateAndSend(string reportType, List<Measurement> data, string email)
    {
        var formatter = _formatters.FirstOrDefault(f => f.SupportedType == reportType)
            ?? throw new NotSupportedException($"Format {reportType} is not supported.");

        string content = formatter.Format(data);
        File.WriteAllText($"report.{reportType}", content);
        _sender.Send(content, email);
    }
}

//Які принципи порушені і де?  
//SRP (Single Responsibility): Клас ReportGenerator займається форматуванням (CSV/JSON), збереженням файлу та відправкою SMTP-листів.  
//OCP (Open/Closed): Щоб додати новий формат звіту, нам доведеться редагувати цей клас, дописуючи нові блоки else if.  
// DIP (Dependency Inversion): Клас жорстко залежить від конкретної реалізації SmtpClient та файлової системи, замість того, щоб залежати від абстракцій.