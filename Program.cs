using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace HearthOwl;

class Program
{
    [STAThread]
    static int Main()
    {
        if (!OperatingSystem.IsWindows())
        {
            Console.Error.WriteLine("HearthOwl requires Windows.");
            return 1;
        }

        try
        {
            return OrganizeDesktop();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unable to organize the desktop: {ex.Message}");
            return 1;
        }
    }

    [SupportedOSPlatform("windows")]
    static int OrganizeDesktop()
    {
        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (string.IsNullOrWhiteSpace(desktop) || string.IsNullOrWhiteSpace(documents))
            throw new InvalidOperationException("The desktop or Documents folder could not be found.");

        desktop = Path.GetFullPath(desktop);
        string root = Path.GetFullPath(Path.Combine(documents, "HearthOwl"));
        if (root.Equals(desktop, StringComparison.OrdinalIgnoreCase) ||
            root.StartsWith(Path.TrimEndingDirectorySeparator(desktop) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The organized folder cannot be inside the desktop.");

        DateTime today = DateTime.Now;
        string destination = Path.Combine(root, today.ToString("yyyy", CultureInfo.InvariantCulture),
            today.ToString("MMMM", CultureInfo.InvariantCulture), today.ToString("dd", CultureInfo.InvariantCulture));
        Directory.CreateDirectory(destination);

        Type shellType = Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new InvalidOperationException("Windows Script Host is unavailable.");
        dynamic shell = Activator.CreateInstance(shellType)
            ?? throw new InvalidOperationException("Windows Script Host could not be started.");
        bool success = true;
        bool hasShortcut = false;
        try
        {
            foreach (string item in Directory.EnumerateFileSystemEntries(desktop))
            {
                string name = Path.GetFileName(item);
                if (name.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (Path.GetExtension(item).Equals(".lnk", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        if (ShortcutTargetsFolder(shell, item, destination))
                        {
                            hasShortcut = true;
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Skipped {item}: could not inspect shortcut: {ex.Message}");
                        success = false;
                        continue;
                    }
                }

                if (!MoveItem(item, Path.Combine(destination, name)))
                    success = false;
            }

            if (!hasShortcut)
            {
                string shortcutPath = Path.Combine(desktop, "HearthOwl.lnk");
                if (Path.Exists(shortcutPath))
                    throw new IOException($"Cannot create shortcut because {shortcutPath} already exists.");
                dynamic shortcut = shell.CreateShortcut(shortcutPath);
                try
                {
                    shortcut.TargetPath = destination;
                    shortcut.Save();
                }
                finally
                {
                    Marshal.FinalReleaseComObject(shortcut);
                }
            }
        }
        finally
        {
            Marshal.FinalReleaseComObject(shell);
        }

        Console.WriteLine($"Organized desktop items into {destination}");
        return success ? 0 : 1;
    }

    [SupportedOSPlatform("windows")]
    static bool ShortcutTargetsFolder(dynamic shell, string shortcutPath, string folder)
    {
        dynamic shortcut = shell.CreateShortcut(shortcutPath);
        try
        {
            string target = shortcut.TargetPath;
            return !string.IsNullOrWhiteSpace(target) &&
                string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(target)),
                    Path.TrimEndingDirectorySeparator(folder), StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Marshal.FinalReleaseComObject(shortcut);
        }
    }

    static bool MoveItem(string source, string destination)
    {
        try
        {
            if (Path.Exists(destination))
                throw new IOException("An item with the same name already exists in the destination.");

            FileAttributes attributes = File.GetAttributes(source);
            if ((attributes & FileAttributes.Directory) == 0)
            {
                File.Move(source, destination);
            }
            else if ((attributes & FileAttributes.ReparsePoint) != 0)
            {
                Directory.Move(source, destination);
            }
            else
            {
                Directory.CreateDirectory(destination);
                bool success = true;
                foreach (string child in Directory.EnumerateFileSystemEntries(source))
                    success &= MoveItem(child, Path.Combine(destination, Path.GetFileName(child)));
                if (!success)
                    return false;
                Directory.Delete(source);
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Skipped {source}: {ex.Message}");
            return false;
        }
    }
}
