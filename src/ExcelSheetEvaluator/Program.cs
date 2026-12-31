public class Program
{
    public static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Write("Argument Error");
            return;
        }

        try
        {
            var sheet = ExcelSheetReader.Read(args[0]);
            using var writer = new StreamWriter(args[1]);
            ExcelSheetWriter.Write(sheet, writer);
            
        } catch (IOException) {
            Console.Write("File Error");
            return;
        } catch (UnauthorizedAccessException) {
            Console.Write("File Error");
            return;
        } catch (ArgumentException) {
            Console.Write("File Error");
            return;
        }
    }
}
