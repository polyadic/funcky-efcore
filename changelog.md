# Changelog

## 2.0.0
* Breaking: Updated to Funcky 4.0.0.
* Add support for Entity Framework Core 10.0 and 11.0.
* Breaking: Entity Framework Core 6.0.36 or newer is required. Support for EF Core 3.1 and 5.0 was dropped.
  On .NET 10+, Funcky 4 ships its own `*OrNoneAsync` extensions for `IAsyncEnumerable<T>`, which would make calls
  on a `DbSet<T>` of EF Core 3.1 and 5.0 ambiguous (it implements both `IQueryable<T>` and `IAsyncEnumerable<T>` there).
* Breaking: Target frameworks are now `net6.0`, `net8.0`, `net9.0`, `net10.0` and `net11.0`. The `netstandard2.0` and `net7.0` targets were removed.
* Add support for Entity Framework Core 10.0 and 11.0.

## 1.3.0
* Add support for Entity Framework Core 8.0 and 9.0.

## 1.1.0
* Add support for Entity Framework Core 7.0.

## 1.0.0
* Breaking: Updated to Funcky 3.0.0.
* Breaking: Add an optional `cancellationToken` parameter to all async `IQueryable` extensions. (polyadic/funcky#433)
* Breaking: Move extensions to `Funcky.Extensions` namespace. (polyadic/funcky#460)

## 0.1.0
Initial release
