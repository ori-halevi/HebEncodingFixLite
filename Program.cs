using System.Text;
using Ude;

class Program
{
    static Dictionary<char, char> hebrewMap = new Dictionary<char, char>
    {
        {'à','א'},{'á','ב'},{'â','ג'},{'ã','ד'},{'ä','ה'},
        {'å','ו'},{'æ','ז'},{'ç','ח'},{'è','ט'},{'é','י'},
        {'ë','כ'},{'ê','ך'},{'ì','ל'},{'î','מ'},{'í','ם'},
        {'ð','נ'},{'ï','ן'},{'ñ','ס'},{'ò','ע'},{'ô','פ'},
        {'ó','ף'},{'ö','צ'},{'õ','ץ'},{'÷','ק'},{'ø','ר'},
        {'ù','ש'},{'ú','ת'}
    };

    static void Main()
    {
        // register extended encodings so windows-1255 works
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Drag your file here and press Enter:");
        string inputPath = Console.ReadLine().Trim('"');

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        Encoding encoding = DetectEncoding(inputPath);

        string directory = Path.GetDirectoryName(inputPath);
        string filename = Path.GetFileNameWithoutExtension(inputPath);
        string extension = Path.GetExtension(inputPath);
        string outputPath = Path.Combine(directory, $"{filename}_translated{extension}");

        try
        {
            string content = File.ReadAllText(inputPath, encoding);
            string translated = Translate(content);
            File.WriteAllText(outputPath, translated, Encoding.UTF8);
            Console.WriteLine($"Translation complete! Output saved to:\n{outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static Encoding DetectEncoding(string filePath)
    {
        using (FileStream fs = File.OpenRead(filePath))
        {
            CharsetDetector cdet = new CharsetDetector();
            cdet.Feed(fs);
            cdet.DataEnd();

            if (cdet.Charset != null)
                return Encoding.GetEncoding(cdet.Charset); // עכשיו גם windows-1255 נתמך
            else
                return Encoding.Default;
        }
    }

    static string Translate(string text)
    {
        var result = new StringBuilder();

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c == '÷')
            {
                bool isDivisionSymbol = false;
                if (i > 0 && i < text.Length - 1)
                {
                    if (char.IsDigit(text[i - 1]) && char.IsDigit(text[i + 1]))
                        isDivisionSymbol = true;
                }

                result.Append(isDivisionSymbol ? c : hebrewMap[c]);
            }
            else if (hebrewMap.ContainsKey(c))
            {
                result.Append(hebrewMap[c]);
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }
}
