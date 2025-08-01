
using System.Collections;
using System.Reflection;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public float Fees { get; set; }
    public short Age { get; set; }
    public string[] Subjects { get; set; }
    public List<Teacher> Teachers { get; set; }
}
public class Teacher
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string SubjectHandle { get; set; }
    public int StudnetId { get; set; }
    public Student Student { get; set; }
}





public class Program
{
    private static void PrintObjectProperties(object obj, int indentLevel = 0)
    {
        if (obj == null) return;

        string indent = new string(' ', indentLevel * 2);
        Type type = obj.GetType();

        foreach (PropertyInfo property in type.GetProperties())
        {
            object value = property.GetValue(obj, null);

            if (value == null)
            {
                Console.WriteLine($"{indent}{property.Name}: null");
            }
            else if (value is string || value.GetType().IsValueType)
            {
                Console.WriteLine($"{indent}{property.Name}: {value}");
            }
            else if (value is IEnumerable enumerable && !(value is string))
            {
                Console.WriteLine($"{indent}{property.Name}:");
                foreach (var item in enumerable)
                {
                    if (item == null)
                    {
                        Console.WriteLine($"{indent}  null");
                    }
                    else if (item.GetType().IsPrimitive || item is string || item is decimal)
                    {
                        Console.WriteLine($"{indent}  {item}");
                    }
                    else
                    {
                        PrintObjectProperties(item, indentLevel + 1);
                    }
                }
            }
            else
            {
                Console.WriteLine($"{indent}{property.Name}:");
                PrintObjectProperties(value, indentLevel + 1);
            }
        }
    }
    public static void Main(String[] args)
    {
        var student = new Student()
        {
            Id = 1,
            Age = 20,
            Description = "student",
            Fees = 20f,
            Name = "Logu",
            Subjects = new string[] { "Tamil", "English" },
            Teachers = new List<Teacher>
            {
                new Teacher{Name="Malar",Description="Tamil teacher", SubjectHandle="Tamil",Id=11},
                new Teacher{Name="Marry",Description="English teacher", SubjectHandle="English",Id=22}
            }
        };
        PrintObjectProperties(student);
    }
}