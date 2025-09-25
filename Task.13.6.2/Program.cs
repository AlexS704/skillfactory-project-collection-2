/*
 * Ваша задача — написать программу ,которая позволит понять, какие 10 слов чаще всего встречаются в тексте. 
*/
namespace Task._13._6._2
{
    internal class Program
    {
        /// <summary>
        /// Метод GetWordFrequency читает весь файл в одну строку.
        /// Создается массив разделителей и исключается из текста
        /// Все слова приводятся под единый формат и группируются для последующего определения частоты
        /// Формируется словарь ключ-значение, где ключ-слово, значение - частота
        /// </summary>
        /// <param name="filePath">путь до файла</param>
        /// <returns></returns>
        static Dictionary<string, int> GetWordFrequency(string filePath)
        {
            string text = File.ReadAllText(filePath);

            //Удаляем все знаки препинания из текста
            var noPunctuationText = new string(text.Where(c => !char.IsPunctuation(c)).ToArray());

            //Разделяем по пробелам и переносам строк
            char[] separators = { ' ', '\n', '\r', '\t' };

            var wordFrequency = noPunctuationText.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Select(word => word.ToLower().Trim())
                .Where(word => word.Length > 0)
                .GroupBy(word => word)
                .ToDictionary(group => group.Key, group => group.Count());

            return wordFrequency;
        }

        static void Main(string[] args)
        {
            //Путь до рабочего стола текущего пользователя
            string desktopPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Desktop");
            const string fileName = "input.txt";
            string filePath = Path.Combine(desktopPath, fileName);

            if (File.Exists(filePath))
            {
                Console.WriteLine($"Файл '{fileName}' найден на рабочем столе.");
                Console.WriteLine($"Полный путь: {filePath}");

                // Дополнительная информация о файле
                FileInfo fileInfo = new FileInfo(filePath);
                Console.WriteLine($"Размер: {fileInfo.Length} байт");
                Console.WriteLine($"Создан: {fileInfo.CreationTime}");

                Dictionary<string, int> wordFrequency = GetWordFrequency(filePath);
                Console.WriteLine($"Уникальных слов: {wordFrequency.Count}");

                //Сортировка по частоте
                var sortedWords = wordFrequency.OrderByDescending(pair => pair.Value);

                Console.WriteLine("Топ-10 самых частых слов:");
                int counter = 1;
                foreach (var pair in sortedWords.Take(10))
                {
                    Console.WriteLine($"{counter}.{pair.Key} - {pair.Value} раз");
                    counter++;
                }
            }
            else
            {
                Console.WriteLine($"Файл '{fileName}' отсутствует на рабочем столе.");
            }
        }
    }    
}
