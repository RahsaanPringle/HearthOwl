# HearthOwl

HearthOwl organizes the current user's Windows desktop. Run it with the .NET 8 SDK:

```shell
dotnet run --project HearthOwl.csproj
```

Each run moves desktop files and folders into
`Documents/HearthOwl/<year>/<English month>/<day>`, for example
`Documents/HearthOwl/2026/December/08`. It creates a desktop shortcut to
`Documents/HearthOwl` unless a shortcut to that folder already exists.

Existing destination items are never overwritten. Items that cannot be moved
are left in place and reported; the program exits with a nonzero status if any
item fails. Windows' `desktop.ini` and existing shortcuts to the organized
folder are left on the desktop. Directory links are moved without traversing
their targets and may not be movable across drives.
