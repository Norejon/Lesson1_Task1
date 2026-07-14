public IEnumerable<Measurement> GetRecent(IQueryable<Measurement> source, int days)
{
    var cutoffDate = DateTime.Now.AddDays(-days);

    return source
        .Where(m => m.Timestamp > cutoffDate)
        .Where(m => m.Value >= 0 && m.Value < 1000)
        .OrderByDescending(m => m.Timestamp)
        .ToList();
}

// Виконання в пам'яті почнеться на рядку .Where(m => IsValid(m)).
// Чому: IsValid — це локальний C# метод. LINQ-провайдер (наприклад, Entity Framework) не може транслювати C#-код цього методу в SQL-інструкцію. 
// Тому EF Core змушений виконати весь попередній SQL-запит, завантажити всі відфільтровані за датою дані в оперативну пам'ять (RAM) клієнта, 
// і вже там локально викликати метод IsValid для кожного запису.  