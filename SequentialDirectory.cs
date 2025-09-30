// @author Joseph Saber
// This file contains the implementation of the sequential directory code.
using System.Diagnostics;

namespace Project_1;

/// <summary>
/// This class handles all of the logic for the sequential directory calculation.
/// </summary>
public class SequentialDirectory
{
    private long _numDirectories;
    private long _numFiles;
    private long _sizeInBytes;
    private string _path;

    /// <summary>
    /// Construct a new SequentialDirectory object that can calculate the desired information about the directory.
    /// </summary>
    /// <param name="path"> The path to the directory that will be calculated. </param>
    public SequentialDirectory(string path)
    {
        this._path = path;
    }
    
    /// <summary>
    /// Calculates the number of directories, files, and the size of all the files combined in bytes for the
    /// path that was given to construct the object. Times how long it took and at the end displays results.
    /// </summary>
    public void Calculate()
    {
        _numDirectories = 0;
        _numFiles = 0;
        _sizeInBytes = 0;
        var sw = new Stopwatch();
        sw.Start();
        HandleDirectory(_path);
        sw.Stop();
        Console.WriteLine("Sequential Calculated in: "+ sw.Elapsed.TotalSeconds + "s");
        Console.WriteLine(String.Format("{0:n0}", _numDirectories) + " folders, " +
                          String.Format("{0:n0}", _numFiles) + " files, " +
                          String.Format("{0:n0}", _sizeInBytes) + " bytes");
    }
    
    /// <summary>
    /// Handles the calculations of the number of files, directories, and the size in bytes for a directory and all
    /// of its subdirectories recursively and sequentially. Adds to the member variables accordingly.
    /// </summary>
    /// <param name="path"> The path of the directory to calculate. </param>
    private void HandleDirectory(string path)
    {
        try
        {
            var files = Directory.GetFiles(path);
            foreach (var file in files)
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.Length < 1000)
                    {
                        Console.WriteLine(fileInfo.Name + "\t\t" + fileInfo.Length + " bytes");
                    } else if (fileInfo.Length < 1000000)
                    {
                        Console.WriteLine(String.Format("{0, -10}", fileInfo.Name) + "\t\t" + ((fileInfo.Length + 500) / 1000) + " KB");
                    } else if (fileInfo.Length < 1000000000)
                    {
                        Console.WriteLine(fileInfo.Name + "\t\t" + ((fileInfo.Length + 500000) / 1000000) + " MB");
                    }
                    else
                    {
                        Console.WriteLine(fileInfo.Name + "\t\t" + ((fileInfo.Length + 500000000) / 1000000000) + " GB");
                    }
                    //Console.WriteLine(fileInfo.Name + "\t\t" + fileInfo.Length);
                    _sizeInBytes += fileInfo.Length;
                    _numFiles++;
                }
                catch (FileNotFoundException)
                {
                    
                }
            }

            var directories = Directory.GetDirectories(path);
            foreach (var directory in directories)
            {
                try
                {
                    _numDirectories++;
                    var parDir = new ParallelDirectory(directory);
                    parDir.Calculate();
                    //HandleDirectory(directory);
                }
                catch (DirectoryNotFoundException)
                {
                    
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            
        }
    }
}