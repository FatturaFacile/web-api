// <copyright file="TaxPain001ExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A generated payment order.</summary>
public sealed record TaxPain001ExportDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the schedule.</summary>
    public Guid ScheduleId { get; init; }

    /// <summary>Gets the message identifier.</summary>
    public string MessageId { get; init; } = string.Empty;

    /// <summary>Gets the schema version.</summary>
    public string SchemaVersion { get; init; } = string.Empty;

    /// <summary>Gets the number of transactions.</summary>
    public int TransactionsCount { get; init; }

    /// <summary>Gets the control sum.</summary>
    public decimal ControlSum { get; init; }

    /// <summary>Gets the installments paid.</summary>
    public IReadOnlyList<Guid> InstallmentIds { get; init; } = [];

    /// <summary>Gets the hash of the XML.</summary>
    public string XmlHash { get; init; } = string.Empty;

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
