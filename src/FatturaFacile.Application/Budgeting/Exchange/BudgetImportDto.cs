// <copyright file="BudgetImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>The outcome of an import.</summary>
public sealed record BudgetImportDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }

    /// <summary>Gets the file name.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the format.</summary>
    public string Format { get; init; } = string.Empty;

    /// <summary>Gets the mode.</summary>
    public string Mode { get; init; } = string.Empty;

    /// <summary>Gets the outcome.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the rows read.</summary>
    public int TotalRows { get; init; }

    /// <summary>Gets the rows written.</summary>
    public int ImportedRows { get; init; }

    /// <summary>Gets the rows with problems.</summary>
    public int ErrorRows { get; init; }

    /// <summary>Gets the problems, at most 500.</summary>
    public IReadOnlyList<BudgetImportErrorDto> Errors { get; init; } = [];

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets when it was imported.</summary>
    public DateTime? CreatedAt { get; init; }
}
