using System.Reflection;

namespace Hw_WinFormsApp2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Console.Write("Введите путь к DLL-файлу: ");
            string path = Console.ReadLine();

            Assembly asm = Assembly.LoadFrom(path);

            Console.WriteLine("\n1. Список всех классов в DLL:");
            foreach (Type type in asm.GetTypes())
            {
                if (type.IsClass)
                    Console.WriteLine("- " + type.FullName);
            }

            Type personType = asm.GetType("MyLibrary.Person");
            if (personType == null)
            {
                Console.WriteLine("Класс MyLibrary.Person не найден.");
                return;
            }

            Console.WriteLine($"\n2. Класс Person найден: {personType.FullName}");

            object person = Activator.CreateInstance(personType, "Олександр", "Шевченко", 25);
            Console.WriteLine("\n3. Объект Person создан.");

            string result = personType.GetMethod("ToString").Invoke(person, null).ToString();
            Console.WriteLine("\n4. ToString(): " + result);

            Console.WriteLine("\n5. Методы класса Person:");
            foreach (MethodInfo method in personType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Console.WriteLine("- " + method.Name);
            }

            Console.WriteLine("\n6. Свойства класса Person:");
            foreach (PropertyInfo prop in personType.GetProperties())
            {
                Console.WriteLine($"- {prop.Name} ({prop.PropertyType.Name})");
            }

            PropertyInfo firstNameProp = personType.GetProperty("FirstName");
            object firstNameValue = firstNameProp.GetValue(person);
            Console.WriteLine("\n7. Значение FirstName: " + firstNameValue);

            PropertyInfo ageProp = personType.GetProperty("Age");
            ageProp.SetValue(person, 30);
            Console.WriteLine("\n8. Новый Age установлен.");

            string updatedResult = personType.GetMethod("ToString").Invoke(person, null).ToString();
            Console.WriteLine("ToString() после изменения: " + updatedResult);

            MethodInfo printInfoMethod = personType.GetMethod("PrintInfo");
            if (printInfoMethod != null)
            {
                Console.WriteLine("\n9. Метод PrintInfo найден.");

                Console.WriteLine("\n10. Вызов метода PrintInfo:");
                printInfoMethod.Invoke(person, null);
            }
            else
            {
                Console.WriteLine("Метод PrintInfo не найден.");
            }
        }
    }
}