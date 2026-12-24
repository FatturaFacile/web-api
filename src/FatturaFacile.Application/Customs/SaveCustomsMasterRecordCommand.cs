// <copyright file="SaveCustomsMasterRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs;

/// <summary>Adds a code of the company or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveCustomsMasterRecordCommand : ICommand<CustomsMasterRecordDto>, ITransactionalRequest
{
    /// <summary>Gets the code table of the URL.</summary>
    public string DataType { get; init; } = string.Empty;

    /// <summary>Gets the row to change; <see langword="null"/> to add one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the tariff number of a statistical key.</summary>
    public Optional<string?> TariffCode { get; init; }

    /// <summary>Gets the German name.</summary>
    public Optional<string?> NameDe { get; init; }

    /// <summary>Gets the French name.</summary>
    public Optional<string?> NameFr { get; init; }

    /// <summary>Gets the Italian name.</summary>
    public Optional<string?> NameIt { get; init; }

    /// <summary>Gets the English name.</summary>
    public Optional<string?> NameEn { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets whether the code can be used.</summary>
    public Optional<bool?> IsActive { get; init; }
}
