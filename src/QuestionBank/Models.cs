namespace QuestionBank;

// Rapor 6. bolumdeki SQLite semasina karsilik gelen kayitlar.
// JSON dosyasi bu kayitlarla yazilir; uygulama ilk acilista JSON'u SQLite'a yukler.

/// <summary>Ders (Subject tablosu).</summary>
public record Subject(int Id, string ExamType, string Name);

/// <summary>Konu (Topic tablosu). ExamWeight ve IdealIntervalDays algoritmanin girdisidir.</summary>
public record Topic(
    int Id,
    int SubjectId,
    string Code,
    string Name,
    double ExamWeight,
    double IdealIntervalDays);

/// <summary>
/// Soru (Question tablosu). Rapordaki alanlara ek olarak:
/// Explanation: cozum aciklamasi, TemplateId ve Parameters: sorunun hangi sablondan
/// hangi degerlerle uretildigi (bagimsiz dogrulama icin).
/// </summary>
public record Question(
    int Id,
    int TopicId,
    string Text,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    string OptionE,
    string CorrectOption,
    int Difficulty,
    string Explanation,
    string TemplateId,
    Dictionary<string, double> Parameters);

/// <summary>JSON dosyasinin kok nesnesi.</summary>
public record QuestionBankData(
    string Version,
    int Seed,
    string Note,
    List<Subject> Subjects,
    List<Topic> Topics,
    List<Question> Questions);
