// <copyright file="CreateCsvProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Saves the column and delimiter mapping of the CSV statement export of a bank. Every field is optional on the wire so the validator
/// can answer like the Laravel form request.
/// </summary>
public sealed record CreateCsvProfileCommand : ICommand<CsvProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the name, unique in the tenant.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the IBAN of the account the statements belong to, if fixed.</summary>
    public Optional<string?> AccountIban { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the column delimiter.</summary>
    public Optional<string?> Delimiter { get; init; }

    /// <summary>Gets a value indicating whether the first row names the columns.</summary>
    public Optional<bool?> HasHeader { get; init; }

    /// <summary>Gets the format of the dates.</summary>
    public Optional<string?> DateFormat { get; init; }

    /// <summary>Gets the decimal separator.</summary>
    public Optional<string?> DecimalSeparator { get; init; }

    /// <summary>Gets the thousands separator, if any.</summary>
    public Optional<string?> ThousandsSeparator { get; init; }

    /// <summary>Gets the mapping of the fields to the columns.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Columns { get; init; }
}
