// <copyright file="ImportBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Imports, or only validates, a budget file into a draft version.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The bytes of the file.</param>
/// <param name="Mode">"merge" (default) or "replace".</param>
/// <param name="ValidateOnly">"1" or "true" to change nothing.</param>
public sealed record ImportBudgetCommand(Guid VersionId, string? FileName, ReadOnlyMemory<byte>? Content, string? Mode, string? ValidateOnly)
    : ICommand<BudgetImportDto>, ITransactionalRequest
{
    /// <summary>Gets the format of the file, "xlsx" or "csv"; null when not supported.</summary>
    public string? Format => Path.GetExtension(FileName ?? string.Empty).ToUpperInvariant() switch
    {
        ".XLSX" => "xlsx",
        ".CSV" => "csv",
        _ => null,
    };
}
