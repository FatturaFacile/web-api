// <copyright file="GenerateTaxSwissPain001Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Generates the pain.001 payment order of the installments with a QR-bill.</summary>
public sealed record GenerateTaxSwissPain001Command : ICommand<TaxPain001ExportDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the schema version, 03 or 09.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the installments; every open one with a QR-bill when absent.</summary>
    public IReadOnlyList<Guid>? InstallmentIds { get; init; }

    /// <summary>Gets the execution date; tomorrow when absent.</summary>
    public DateOnly? ExecutionDate { get; init; }
}
