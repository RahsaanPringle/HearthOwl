# HearthOwl

HearthOwl organizes the current user's Windows desktop. Install the
[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and run:

```shell
dotnet run --project HearthOwl.csproj
```

The application exits automatically when finished, without waiting for input.
When running with the Visual Studio debugger (F5), enable **Tools > Options >
Debugging > General > Automatically close the console when debugging stops**
to close the console window as well. This is a per-user Visual Studio setting,
not a project setting. Running from an existing terminal leaves that terminal open.

Each run moves desktop files and folders into
`Documents/HearthOwl/<year>/<English month>/<day>`, for example
`Documents/HearthOwl/2026/December/08`. It creates a desktop shortcut to that
day's folder unless a shortcut to that folder already exists.

Existing destination items are never overwritten. Items that cannot be moved
are left in place and reported; the program exits with a nonzero status if any
item fails. Windows' `desktop.ini` and existing shortcuts to the current day's
folder are left on the desktop. Directory links are moved without traversing
their targets and may not be movable across drives.
