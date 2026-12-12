using BL.BO;
using System.Text.RegularExpressions;
namespace BlTest;
internal class Program
{
    static readonly BL.BlApi.IBl s_bl = BL.BlApi.Factory.Get();

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        DalTest.Initialization.Initialize();
        bool exit = false;
        while (!exit)
        {
            Print("--ביצוע מבחן--");
            Print("בכל שלב ניתן להקיש  0  ליציאה");
            int studentId = ReadInt("הכנס תעודת זהות");
            if (studentId == 0) { exit = true; break; }

            BL.BO.Student? student;
            try
            {
                student = s_bl.Student.Read(studentId);
            }
            catch (Exception)
            {
                Print("תלמיד לא נמצא, נסה שוב");
                continue;
            }
            if (student is null)
            { Print("תלמיד לא נמצא, נסה שוב");continue; }

            Print($"שלום {student.Name}");
            Print("המבחנים שעליך לעשות הם:");
            List<BL.BO.Test> tests = s_bl.Student.GetTestsForStudent(studentId);


            if (tests.Count == 0)
            { Print("לא נמצאו מבחנים"); continue; }

            //הצגת המבחנים
            foreach (var t in tests)
                Print($"מבחן {t.Id}  |  מקצוע: {t.Sub}  |  תאריך: {t.Date:yyyy-MM-dd}");

            //בחירת המבחן ויציאה אם לא קיים מבחן כזה
         
            int testId = ReadInt("בחר את המבחן שאתה רוצה לעשות - הכנס את ה-id של המבחן");
            if (testId == 0) { exit = true; break; }

            if (!tests.Any(t => t?.Id == testId))
            {
                Print("המבחן שנבחר אינו זמין");
                continue;
            }

            var studentForTest = new BL.BO.Student
            {
                Id = student.Id,
                code = student.code,
                Name = student.Name,
                Test_Id = testId,
                Mark = 0
            };

            List<QuestionForStudent> selectedAnswers = new List<QuestionForStudent>();
            //הצגת השאלות
            var questions = s_bl.Student.StartTest(studentForTest);
            if (questions.Count == 0)
            {
                Print(  "לא נמצאו שאלות למבחן זה");
                continue;
            }
            Print(  "ענה על השאלות הבאות:");
            Print($"מספר השאלות: {questions.Count}");

            // הצגת השאלות והאפשרויות למענה

            for (int qi = 0; qi < questions.Count; qi++)
            {
                Print($"שאלה {qi + 1}: {questions[qi].content}");
                foreach (var ans in questions[qi].answers)
                {
                    Print($"     {ans.Id}: {ans.Content}");
                }

                int select;
                while (true)
                {
                    select = ReadInt("הכנס את מספר התשובה הנכונה");
                    if(select ==0) { exit = true; return; }
                    if (questions[qi].answers.Any(a => a.Id == select)) break;
                    Print("תשובה לא קיימת, נסה שוב");
                }

                selectedAnswers.Add(new QuestionForStudent
                {
                    QuestionId = questions[qi].Id,
                    SelectedAnswerId = select
                });
            }
            var filled = new BL.BO.Student
            {
                Id = studentForTest.Id,
                code = studentForTest.code,
                Name = studentForTest.Name,
                Test_Id = studentForTest.Test_Id,
                Mark = studentForTest.Mark,
                questions = selectedAnswers
            };

            //סיום המבחן והצגת הציון
            int mark = s_bl.Student.CheckTest(filled);
            Print($"הציון שלך: {mark}");





            // פונקציית העזר שמסדרת את העברית:


            static void Print(object? value)
            {
                string text = value?.ToString() ?? string.Empty;

                // מטפל כל שורה בנפרד כדי שאובייקטים עם ירידת שורה (\n) לא יתהפכו בין השורות
                foreach (string line in text.Split('\n'))
                {
                    if (!Regex.IsMatch(line, @"[\u0590-\u05FF]"))
                    {
                        Console.WriteLine(line);
                        continue;
                    }

                    // מפריד רק את האותיות העבריות והפיסוק הצמוד בלי לבלוע רווחים שמסביב למספרים
                    var tokens = Regex.Matches(line, @"[\u0590-\u05FF""'.,!?():-]+|[^\u0590-\u05FF""'.,!?():-]+")
                                      .Select(m =>
                                      {
                                          string val = m.Value;
                                          if (Regex.IsMatch(val, @"[\u0590-\u05FF]"))
                                          {
                                              char[] arr = val.ToCharArray();
                                              Array.Reverse(arr);
                                              return new string(arr);
                                          }
                                          return val;
                                      })
                                      .Reverse();

                    Console.WriteLine(string.Concat(tokens));
                }
            }


            
            static int ReadInt(string prompt)
            {
                while (true)
                {
                    Print(prompt);
                    if (int.TryParse(Console.ReadLine(), out int n)) return n;
                    Print("קלט לא תקין, נסה שוב");
                }
            }

        }


    }
}