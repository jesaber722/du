// @author Joseph Saber
// This is the main file that is used to run the program.
using Project_1;

/// <summary>
/// This class contains the code that parses the command line arguments and calls the calculations which are
/// implemented in other files.
/// </summary>
public static class Program
{
    
    /// <summary>
    /// Prints the usage message.
    /// </summary>
    private static void Usage()
    {
        Console.WriteLine("Usage: du [-s] [-p] [-b] <path>");
        Console.WriteLine("Summarize disk usage of the set of FILES, recursively for directories.");
        Console.WriteLine("You MUST specify one of the parameters, -s, -p, or -b");
        Console.WriteLine("-s\tRun in single threaded mode");
        Console.WriteLine("-p\tRun in parallel mode (uses all available processors)");
        Console.WriteLine("-b\tRun in both parallel and single threaded mode.");
        Console.WriteLine("\tRuns parallel followed by sequential mode");
    }
    
    /// <summary>
    /// The Main function. This will parse the input from the command line and accordingly either run the parallel
    /// method, the sequential method, or both on the path that was passed in as an argument. If the arguments given
    /// are invalid, it will print the usage message.
    /// </summary>
    /// <param name="args"> Command line arguments. Should contain only the mode and the path. </param>
    public static void Main(string[] args)
    {

        string mode;
        string path;

        if (args.Length == 2)
        {
            mode = args[0];
            path = args[1];
        }
        else
        {
            Usage();
            return;
        }

        try
        {
            if (mode.Equals("-s"))
            {
                var handler = new SequentialDirectory(path);
                handler.Calculate();

            }
            else if (mode.Equals("-p"))
            {
                var handler = new ParallelDirectory(path);
                handler.Calculate();

            }
            else if (mode.Equals("-b"))
            {
                var parallelHandler = new ParallelDirectory(path);
                parallelHandler.Calculate();
                Console.WriteLine();
                var sequentialHandler = new SequentialDirectory(path);
                sequentialHandler.Calculate();

            }
            else if (mode.Equals("-P"))
            {
                var directories = Directory.GetDirectories(path);
                ParallelDirectory.nicePrint = true;
                foreach(var directory in directories)
                {
                    var handler = new ParallelDirectory(directory);
                    handler.Calculate();
                }
            } else
            {
                Usage();
            }
        }
        catch (Exception)
        {
            // ignored
        }
    }
}