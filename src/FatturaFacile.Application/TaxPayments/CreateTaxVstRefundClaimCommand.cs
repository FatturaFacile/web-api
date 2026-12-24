// <copyright file="CreateTaxVstRefundClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Prepares a refund claim, from a declaration or from the given benefit.</summary>
public sealed record CreateTaxVstRefundClaimCommand : ICommand<TaxVstRefundClaimDto>, ITransactionalRequest
{
    /// <summary>Gets the declaration the data are taken from.</summary>
    public Guid? DeclarationId { get; init; }

    /// <summary>Gets the claimant.</summary>
    public string? ClaimantName { get; init; }

    /// <summary>Gets the year of the claim.</summary>
    public int? ClaimYear { get; init; }

    /// <summary>Gets the due date of the benefit.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the gross income.</summary>
    public decimal? GrossIncome { get; init; }

    /// <summary>Gets the tax withheld.</summary>
    public decimal? WithheldAmount { get; init; }

    /// <summary>Gets the fields of the form as JSON text.</summary>
    public string? FormData { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
