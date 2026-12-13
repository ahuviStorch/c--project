namespace DalTest;

using DalApi;
using DO;

public static class Initialization
{
    private static IDal? s_dal;

    private static void CreateTests()
    {
        // מבחן 1000: עבר  |  מבחן 1001: עתידי  |  מבחן 1002: עתידי  |  מבחן 1003: עבר  |  מבחן 1004: עתידי

        s_dal!.Test.Create(new Test(0, Subject.Math, new DateTime(2026, 9, 10), 3));
        s_dal.Test.Create(new Test(0, Subject.Math, DateTime.Now.AddDays(7), 3));
        s_dal.Test.Create(new Test(0, Subject.Science, DateTime.Now.AddDays(14), 3));
        s_dal.Test.Create(new Test(0, Subject.English, new DateTime(2026, 10, 5), 3));
        s_dal.Test.Create(new Test(0, Subject.English, DateTime.Now.AddDays(21), 3));
    }

    private static void CreateStudents()
    {
        // ← החלף את "שם מלא 1" בשם האמיתי שלך
        // תלמיד 1: כבר עבר מבחן (1000) עם ציון 55 — לא עבר, מבחן 1001 מחכה לו
        s_dal!.Student.Create(new Student(12345679, "", "ישראל ישראלי", 1001, 55));

        // ← החלף את "שם מלא 2" בשם האמיתי שלך
        // תלמיד 2: כבר עבר מבחן (1000) עם ציון 92 — עבר, מבחן 1001 לא יוצג לו
        s_dal.Student.Create(new Student(234567890, "", "משה כהן", 1001, 92));

        // ← החלף את "שם מלא 3" בשם האמיתי שלך
        // תלמיד 3: מבחן אנגלית (1004) עתידי
        s_dal.Student.Create(new Student(345678901, "", "דוד לוי", 1004, 0));
    }

    private static void CreateQuestions()
    {
        var bl = BL.BlApi.Factory.Get();

        // <<< מתמטיקה >>>
        bl.Question.Create(QuestionOf(BL.BO.Subject.Math,
            "כמה זה 2 + 2?",
            new[] { "4", "3", "5", "22" }, correctIndex: 0));

        bl.Question.Create(QuestionOf(BL.BO.Subject.Math,
            "מה נגזרת של X^2?",
            new[] { "x", "2", "2x", "x^2" }, correctIndex: 2));

        bl.Question.Create(QuestionOf(BL.BO.Subject.Math,
            "כמה זה 100 לחלק ל-4?",
            new[] { "100", "25", "1", "22" }, correctIndex: 1));

        bl.Question.Create(QuestionOf(BL.BO.Subject.Math,
            "מהו השורש הריבועי של 81?",
            new[] { "7", "8", "9", "18" }, correctIndex: 2));

        bl.Question.Create(QuestionOf(BL.BO.Subject.Math,
            "אם 3x = 15, כמה שווה x?",
            new[] { "3", "5", "12", "45" }, correctIndex: 1));

        // <<< מדעים >>>
        bl.Question.Create(QuestionOf(BL.BO.Subject.Science,
            "מה נקודת הקיפאון של המים במעלות צלזיוס?",
            new[] { "0", "100", "-10", "25" }, correctIndex: 0));

        bl.Question.Create(QuestionOf(BL.BO.Subject.Science,
            "מהו הסימון הכימי של מים?",
            new[] { "CO2", "H2O", "O2", "NaCl" }, correctIndex: 1));

        bl.Question.Create(QuestionOf(BL.BO.Subject.Science,
            "איזה כוכב לכת הוא הקרוב ביותר לשמש?",
            new[] { "נוגה", "מאדים", "כוכב חמה", "כדור הארץ" }, correctIndex: 2));

        bl.Question.Create(QuestionOf(BL.BO.Subject.Science,
            "איזה גז צמחים קולטים בתהליך הפוטוסינתזה?",
            new[] { "חמצן", "חנקן", "פחמן דו-חמצני", "מימן" }, correctIndex: 2));

        bl.Question.Create(QuestionOf(BL.BO.Subject.Science,
            "מהו האיבר הגדול ביותר בגוף האדם?",
            new[] { "הכבד", "המוח", "העור", "הלב" }, correctIndex: 2));

        // <<< אנגלית >>>
        bl.Question.Create(QuestionOf(BL.BO.Subject.English,
            "Choose the correct word: I like ___ new things.",
            new[] { "sleep", "learning", "learns", "ball" }, correctIndex: 1));

        bl.Question.Create(QuestionOf(BL.BO.Subject.English,
            "מה הפירוש של המילה software?",
            new[] { "תוכנה", "חומרה", "מבחן", "חלום" }, correctIndex: 0));

        bl.Question.Create(QuestionOf(BL.BO.Subject.English,
            "מה הפירוש של המילה knowledge?",
            new[] { "הצלחה", "ידע", "זיכרון", "מהירות" }, correctIndex: 1));

        bl.Question.Create(QuestionOf(BL.BO.Subject.English,
            "Which word is the opposite of 'expensive'?",
            new[] { "Rich", "Fast", "Cheap", "Heavy" }, correctIndex: 2));

        bl.Question.Create(QuestionOf(BL.BO.Subject.English,
            "Complete the sentence: She ___ to school every morning.",
            new[] { "go", "going", "goes", "gone" }, correctIndex: 2));
    }

    // בונה BO.Question — ואינדקס הנכונה מומר ל-Id אמיתי ע"י ה-BL
    private static BL.BO.Question QuestionOf(
        BL.BO.Subject sub, string content, string[] answers, int correctIndex)
        => new BL.BO.Question
        {
            Sub = sub,
            content = content,
            correcctAns = correctIndex,
            answers = answers.Select(a => new BL.BO.Answer { Content = a }).ToList()
        };

    private static void CreateAnswersToStudents()
    {
        // תלמיד 1 ענה על מבחן מתמטיקה 1000 (3 שאלות)
        // שאלות מתמטיקה: 1000, 1001, 1002
        // תשובות נכונות בהתאמה: 1000, 1006, 1009
        s_dal!.AnsToStudent.Create(new AnsToStudent(0, 12345679, 1000, 1000, 1000)); // שאלה 1000 → נכונה
        s_dal.AnsToStudent.Create(new AnsToStudent(0, 12345679, 1000, 1001, 1006)); // שאלה 1001 → שגויה
        s_dal.AnsToStudent.Create(new AnsToStudent(0, 12345679, 1000, 1002, 1009)); // שאלה 1002 → שגויה
    }

    public static void Initialize()
    {
        s_dal = DalApi.Factory.Get;
        CreateTests();
        CreateStudents();
        CreateQuestions();
        CreateAnswersToStudents();
    }
}