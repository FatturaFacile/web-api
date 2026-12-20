// <copyright file="PreservationSealDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The result of sealing a book or the payslips of a month.</summary>
public sealed record PreservationSealDto
{
    /// <summary>Gets the package that holds the files.</summary>
    public required PreservationPackageDto Package { get; init; }

    /// <summary>Gets the files that were added to the package.</summary>
    public required IReadOnlyList<PreservationItemDto> Items { get; init; }

    /// <summary>Gets the documents of the document manager created in the folder, when a folder was given.</summary>
    public required IReadOnlyList<Guid> DocumentIds { get; init; }

    /// <summary>Gets a value indicating whether the package was closed and sealed: a package opened by the seal is, a package that was given stays open.</summary>
    public bool Sealed { get; init; }
}
