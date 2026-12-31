// <copyright file="IssueInternalTransferCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Issues and books an internal transfer invoice between two separate activities (Art. 36 co. 5 DPR 633/72).</summary>
public sealed record IssueInternalTransferCommand : ICommand<InternalTransferDto>, ITransactionalRequest
{
    /// <summary>Gets the transferring activity.</summary>
    public Guid? FromActivityId { get; init; }

    /// <summary>Gets the receiving activity.</summary>
    public Guid? ToActivityId { get; init; }

    /// <summary>Gets the date of the transfer.</summary>
    public DateOnly? TransferDate { get; init; }

    /// <summary>Gets the taxable amount.</summary>
    public decimal? TaxableAmount { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the issuing branch; that of the transferring activity when not sent.</summary>
    public Guid? BranchId { get; init; }
}
