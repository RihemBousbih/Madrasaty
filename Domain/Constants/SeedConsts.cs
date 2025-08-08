namespace MadrasatyBackend.Domain.Constants;

public static class SeedConsts
{
    public const int CommitEvery          = 10 * 1000;
    public const int HistoryInYears       = 1;
    public const int StudentsPerCourse    = 50;
    public const int SeancesPerCourse     = 60;
    public const int RecitationsPerSeance = 20;

    public static string[] Countries   = new[] { "Tunisie", "France", "UK", "USA", "Canada" };
    public static string[] Cities      = new[] { "Mecca", "Tunis", "London", "Toronto", "New York", "Berlin", "Tokyo" };
    public static string[] Schools     = new[]
    {
        "المدرسة القرآنية", "مدرسة آل داوود للقرآن", "المدرسة الإسلامية", "المركز الإسلامي", "مدرسة أم القرى",
        "Harvard", "MIT", "Princeton", "Stanford", "Columbia", "Yale", "Oxford", "Cambridge",
        "Microsoft Educator Center", "Cisco Networking Academy"
    };

    public static string[] Exams       = new[] { "Examen Contrôle", "Projet", "Examen Final" };
    public static string[] Terms       = new[] { "Hiver", "Automne", "Été" };  // "Cours de Soir"
    public static int[]    StartMonths = new[] { 1, 9, 6 };
    public static int[]    EndMonths   = new[] { 3, 12, 7 };
    public static int[]    Recurrences = new[] { 7, 30, 180, 365 };

    public static string[] FirstNames  = new[] { "Khaled", "Oussama", "Mohamed", "Yassine", "Slim", "Joe", "John", "Rania", "Issam", "Michelle", "Jouda", "Sami", "Haithem", "Haroun", "Nicole" };
    public static string[] LastNames   = new[] { "Gdhami", "Ben Hassine", "Brett", "Davis", "Green", "Washington", "Doe", "Esser", "Thompson", "Peters" };

    public static string[] Courses     = new[]
    {
        "القرآن",
        "الحديث",
        "النحو",
        "التفسير",
        "القراءات",
        "الرسم والضبط",
        "أسباب النزول",
        "الوقف والابتداء",
        "الأحكام الفقهية",
        "الناسخ والمنسوخ",
        "English",
        "Physics",
        "Java I",
        "Java II",
        "Databases"
    };
    public static string[] Disciplines = new[]
    {
        "تحفيظ القرآن",
        "علوم الحديث",
        "التربية الإسلامية",
        "الشريعة و أصول الدين",
        "Engineering",
        "Biology",
        "Computing",
        "Formation Angular",
        "Formation .NET Core",
        "Formation Java"
    };
    public static string[] SIRETs      = new[]
    {
        "41111111111111",
        "49740142338455",
        "35600000000048",
        "97035480906916",
        "35600000000043"
    };
    public static string[] StreetNames = new[]
    {
        "Rue de Tanger",
        "Avenue Teboulbi",
        "Rue Jaber Ibn Hayen",
        "Rue Des Entrepreneurs",
        "Rue Abdelaziz Thâalbi",
        "Rue Talleyrand",
        "Rue Andalousie"
    };
    public static KeyValuePair<string, string>[] Rules = new KeyValuePair<string, string>[]
    {
        new KeyValuePair<string, string>("Minimum Age",     ">= 5"),
        new KeyValuePair<string, string>("Education Level", "Kinder Garden")
    };
    public static string[] Poems = new[]
    {
        "وُلد الهدى",
        "قصيدة حسان بن ثابت",
        "قصيدة نهج البردة",
        "قصيدة إرادة الحياة",
        "قصيدة العيب فينا",
        "قصيدة قارئة الفنجان",
        "قصيدة موطني",
        "المعلقات",
        "مُعلّقة امرؤ القيس",
        "مُعلّقة عنترة بن شداد",
    };
}