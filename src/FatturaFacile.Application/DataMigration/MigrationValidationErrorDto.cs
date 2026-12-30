// <copyright file="MigrationValidationErrorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>A problem of a row.</summary>
public sealed record MigrationValidationErrorDto
{
    /// <summary>Gets the problem.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the job.</summary>
    public Guid MigrationJobId { get; init; }

    /// <summary>Gets the row number.</summary>
    public int RowIndex { get; init; }

    /// <summary>Gets the identifier in the source system.</summary>
    public string? SourceRecordIdentifier { get; init; }

    /// <summary>Gets the target entity.</summary>
    public string EntityType { get; init; } = string.Empty;

    /// <summary>Gets the field.</summary>
    public string FieldName { get; init; } = string.Empty;

    /// <summary>Gets the rejected value.</summary>
    public string? RawValue { get; init; }

    /// <summary>Gets the code.</summary>
    public string ErrorCode { get; init; } = string.Empty;

    /// <summary>Gets the translation key.</summary>
    public string MessageKey { get; init; } = string.Empty;

    /// <summary>Gets the proposed value.</summary>
    public string? SuggestedFix { get; init; }

    /// <summary>Gets a value indicating whether the row was corrected since.</summary>
    public bool IsResolved { get; init; }
}
