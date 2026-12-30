public class Program
{
    public static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Write("Argument Error");
        }

        try
        {
            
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
