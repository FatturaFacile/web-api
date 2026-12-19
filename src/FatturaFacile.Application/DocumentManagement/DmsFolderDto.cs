// <copyright file="DmsFolderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A folder of the document manager.</summary>
public sealed record DmsFolderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent folder.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the roles allowed in the folder; an empty list opens it to every role.</summary>
    public IReadOnlyList<string> AccessRoles { get; init; } = [];

    /// <summary>Gets when the folder was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
