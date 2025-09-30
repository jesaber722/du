// @author Joseph Saber
// This file contains the implementation of the parallel directory code.

using System.Diagnostics;

namespace Project_1;

/// <summary>
/// This class handles all of the logic for the parallel directory calculation.
/// </summary>
public class ParallelDirectory
{

    public static bool nicePrint = false;
    
    private long _numDirectories;
    private long _numFiles;
    private long _sizeInBytes;
    private object fileLock = new object();
    private object dirLock = new object();
    private List<FileInfo> files;
    private List<DirectoryInfo> dirs;

    private string _path;
    
    /// <summary>
    /// Construct a new ParallelDirectory object that can calculate the desired information about the directory.
    /// </summary>
    /// <param name="path"> The path to the directory that will be calculated. </param>
    public ParallelDirectory(string path)
    {
        this._path = path;
        files = new List<FileInfo>();
        dirs = new List<DirectoryInfo>();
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
        HandleDirectory(_path, true);
        sw.Stop();
        if (!nicePrint)
        {
        

            Console.WriteLine("Parallel Calculated in: " + sw.Elapsed.TotalSeconds + "s");
            Console.WriteLine(String.Format("{0:n0}", _numDirectories) + " folders, " +
                          String.Format("{0:n0}", _numFiles) + " files, " +
                          String.Format("{0:n0}", _sizeInBytes) + " bytes");
        }
        else
        {
            double size = _sizeInBytes;
            Console.Write("Directory: " + _path + " ");
            if (size < 1024.0)
            {
                Console.WriteLine("Size: " + size.ToString("F2") + " bytes");
            } else if (size < 1024.0 * 1024.0)
            {
                Console.WriteLine("Size: " + (size / 1024.0).ToString("F2") + " KB");
            } else if (size < 1024.0 * 1024.0 * 1024.0)
            {
                Console.WriteLine("Size: " + (size / (1024.0*1024.0)).ToString("F2") + " MB");
            }
            else
            {
                Console.WriteLine("Size: " + (size / (1024.0*1024.0*1024.0)).ToString("F2") + " GB");
            }


        }
}
    
    /// <summary>
    /// Handles the calculations of the number of files, directories, and the size in bytes for a directory and all
    /// of its subdirectories recursively and concurrently. Adds to the member variables accordingly.
    /// </summary>
    /// <param name="path"> The path of the directory to calculate. </param>
    private void HandleDirectory(string path, bool top)
    {
        try
        {
            var files = Directory.GetFiles(path);
            var directories = Directory.GetDirectories(path);
            
            Interlocked.Add(ref _numFiles, files.Length);
            
            Interlocked.Add(ref _numDirectories, directories.Length);
            
            foreach(var file in files)
            {
                try
                { 
                    var fileInfo = new FileInfo(file);
                    Interlocked.Add(ref _sizeInBytes, fileInfo.Length);
                }
                catch (FileNotFoundException)
                {
                    
                }
            }
            
            Parallel.ForEach(directories, directory =>
            {
                try
                {
                    if (top)
                    {
                        //var parDir = new ParallelDirectory(directory);
                        //parDir.Calculate(false);
                    }
                    HandleDirectory(directory, false);
                    
                }
                catch (DirectoryNotFoundException)
                {
                                
                }
            });
        }
        catch (UnauthorizedAccessException)
        {
            
        }
    }
}