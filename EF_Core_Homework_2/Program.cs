namespace EF_Core_Homework_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            using (AcademyDBContext db = new AcademyDBContext())
            {
                // -----------------------ТАБЛИЦА Groups-----------------------------------------
                ///INSERT

                //Group group1 = new Group { GroupName = "GB-311", GroupRating = 1, GroupYear = 1 };
                //Group group2 = new Group { GroupName = "GB-312", GroupRating = 3, GroupYear = 2 };

                //////// додавання їх у бд
                //db.Groups.Add(group1);
                //db.Groups.Add(group2);
                //db.SaveChanges();
                //Console.WriteLine("Об'єкти успішно збережені");

                //1.1
                /*
                 List<Group> group = new List<Group>()
                  {
                      new Group { GroupName = "GB-313", GroupRating = 5, GroupYear = 3 },
                      new Group { GroupName = "GB-315", GroupRating = 5, GroupYear = 5 }
                  };

                 //db.Groups.AddRangeAsync(group);

                 db.Groups.AddRange(group);
                 db.SaveChanges();
                 Console.WriteLine("Об'єкти успішно збережені");
                */
                //////////////////////////////////////////////////

                ////SELECT
                /*
                // отримання об'єктів з бд та виведення на консоль
                var groups = db.Groups.ToList();
                Console.WriteLine("Список об'єктів:");
                foreach (Group g in groups)
                {
                    Console.WriteLine($"{g.GroupId}.{g.GroupName} Год - {g.GroupYear} Рейтинг - {g.GroupRating}");
                }
                */

                /*
                ///редагування 
                ///
                ////UPDATE

                Group group = db.Groups.FirstOrDefault();
                if (group != null)
                {
                    group.GroupName = group.GroupName + "*";
                }
                db.SaveChanges();
                */


                ////// видалення 
                ///
                /// DELETE

                /*Group g = db.Groups.FirstOrDefault();
                if (g != null)
                {
                    db.Groups.Remove(g);
                }
                db.SaveChanges();
                */

                // -----------------------ТАБЛИЦА Departments-----------------------------------------
                ///INSERT

                /*Department department1 = new Department { DepartmentName = "Экономики", DepartmentFinancing = 250000 };
                Department department2 = new Department { DepartmentName = "Физики", DepartmentFinancing = 150000 };

                //////// додавання їх у бд
                db.Departments.Add(department1);
                db.Departments.Add(department2);
                db.SaveChanges();
                Console.WriteLine("Об'єкти успішно збережені");
                */

                //1.1

                /*List<Department> departments = new List<Department>()
                 {
                     new Department { DepartmentName = "Химии", DepartmentFinancing = 100000 },
                     new Department { DepartmentName = "Математики", DepartmentFinancing = 170000 }
                 };

                db.Departments.AddRange(departments);
                db.SaveChanges();
                Console.WriteLine("Об'єкти успішно збережені");
               */

                //////////////////////////////////////////////////

                ////SELECT

                // отримання об'єктів з бд та виведення на консоль
                /* var departments = db.Departments.ToList();
                 Console.WriteLine("Список об'єктів:");
                 foreach (Department d in departments)
                 {
                     Console.WriteLine($"{d.DepartmentId}.{d.DepartmentName} - {d.DepartmentFinancing}");
                 }
                 */


                ///редагування 
                ///
                ////UPDATE
                /*
                Department d = db.Departments.FirstOrDefault();
                if (d != null)
                {
                    d.DepartmentName = d.DepartmentName + "Кафедра";
                }
                db.SaveChanges();
                */


                ////// видалення 
                ///
                /// DELETE

                /*Department d = db.Departments.FirstOrDefault();
                if (d != null)
                {
                    db.Departments.Remove(d);
                }
                db.SaveChanges();
                */

                // -----------------------ТАБЛИЦА Faculties-----------------------------------------
                ///INSERT

                /*Faculty faculty1 = new Faculty { FacultyName = "Юридический" };
                Faculty faculty2 = new Faculty { FacultyName = "Академический вокал" };

                //////// додавання їх у бд
                db.Faculties.Add(faculty1);
                db.Faculties.Add(faculty2);
                db.SaveChanges();
                Console.WriteLine("Об'єкти успішно збережені");
                */

                //1.1

                /*List<Faculty> faculties = new List<Faculty>()
                 {
                     new Faculty { FacultyName = "Информатика" },
                     new Faculty { FacultyName = "Журналистика" }
                 };

                db.Faculties.AddRange(faculties);
                db.SaveChanges();
                Console.WriteLine("Об'єкти успішно збережені");
               */

                //////////////////////////////////////////////////

                ////SELECT

                // отримання об'єктів з бд та виведення на консоль
                /*var faculties = db.Faculties.ToList();
                Console.WriteLine("Список об'єктів:");
                foreach (Faculty f in faculties)
                {
                    Console.WriteLine($"{f.FacultyId}.{f.FacultyName}");
                }
                */


                ///редагування 
                ///
                ////UPDATE

                /*Faculty f = db.Faculties.FirstOrDefault();
                if (f != null)
                {
                    f.FacultyName = f.FacultyName + "Факультет";
                }
                db.SaveChanges();
                */


                ////// видалення 
                ///
                /// DELETE

                /*Faculty f = db.Faculties.FirstOrDefault();
                if (f != null)
                {
                    db.Faculties.Remove(g);
                }
                db.SaveChanges();
                */

                // -----------------------ТАБЛИЦА Teachers-----------------------------------------
                ///INSERT

                /*Teacher teacher1 = new Teacher
                {
                    TeacherName = "Юлия",
                    TeacherEmploymentDate = new DateOnly(2025, 09, 14),
                    TeacherPremium = 100,
                    TeacherSalary = 5600,
                    TeacherSurname = "Иванова"
                };
                Teacher teacher2 = new Teacher
                {
                    TeacherName = "Наталия",
                    TeacherEmploymentDate = new DateOnly(2025, 08, 10),
                    TeacherPremium = 150,
                    TeacherSalary = 5600,
                    TeacherSurname = "Кочеткова"
                };

                //////// додавання їх у бд
                db.Teachers.Add(teacher1);
                db.Teachers.Add(teacher2);
                db.SaveChanges();
                Console.WriteLine("Об'єкти успішно збережені");
                */

                //1.1
                
                 /*List<Teacher> teachers = new List<Teacher>()
                  {
                      new Teacher { TeacherName = "Иван",
                                    TeacherEmploymentDate = new DateOnly(2025, 07, 25),
                                    TeacherPremium = 250,
                                    TeacherSalary = 16000,
                                    TeacherSurname = "Сотников" },

                      new Teacher { TeacherName = "Петр",
                                    TeacherEmploymentDate = new DateOnly(2025, 08, 31),
                                    TeacherPremium = 50,
                                    TeacherSalary = 5600,
                                    TeacherSurname = "Савельев" }
                  };

                 db.Teachers.AddRange(teachers);
                 db.SaveChanges();
                 Console.WriteLine("Об'єкти успішно збережені");
                */

                //////////////////////////////////////////////////

                ////SELECT
                
                // отримання об'єктів з бд та виведення на консоль
                /*var teachers = db.Teachers.ToList();
                Console.WriteLine("Список об'єктів:");
                foreach (Teacher t in teachers)
                {
                    Console.WriteLine($"{t.TeacherId}.{t.TeacherName} {t.TeacherSurname} Зарплата - {t.TeacherSalary} Премия - {t.TeacherPremium}");
                }
                */

                
                ///редагування 
                ///
                ////UPDATE

                /*Teacher teacher = db.Teachers.FirstOrDefault();
                if (teacher != null)
                {
                    teacher.TeacherPremium = teacher.TeacherPremium + 20;
                }
                db.SaveChanges();
                */


                ////// видалення 
                ///
                /// DELETE

                /*Teacher t = db.Teachers.FirstOrDefault();
                if (t != null)
                {
                    db.Teachers.Remove(g);
                }
                db.SaveChanges();
                */


            }

            Console.ReadLine();
        }
    }
}
