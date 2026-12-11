// <copyright file="ChainDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.DownPayments;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A down-payment chain as the lists show it (Laravel "ChainResource").
/// </summary>
public record ChainDto
{
    /// <summary>Gets the chain.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string ChainNumber { get; init; } = string.Empty;

    /// <summary>Gets the kind of source.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the source document.</summary>
    public Guid SourceId { get; init; }

    /// <summary>Gets the number of the source document.</summary>
    public string? SourceNumber { get; init; }

    /// <summary>Gets the order the invoices bill.</summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the net of the contract.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalContractNet { get; init; }

    /// <summary>Gets the VAT of the contract.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalContractVat { get; init; }

    /// <summary>Gets the gross of the contract.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalContractGross { get; init; }

    /// <summary>Gets the earnest money held.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalEarnestDepositsHeld { get; init; }

    /// <summary>Gets the security deposits held.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalSecurityDepositsHeld { get; init; }

    /// <summary>Gets the net of the advance invoices.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalAdvanceInvoicedNet { get; init; }

    /// <summary>Gets the VAT of the advance invoices.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalAdvanceInvoicedVat { get; init; }

    /// <summary>Gets the gross of the advance invoices.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalAdvanceInvoicedGross { get; init; }

    /// <summary>Gets the gross credited.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalCreditedAdvancesGross { get; init; }

    /// <summary>Gets the gross still open on the order.</summary>
    [FixedScaleDecimal(2)]
    public decimal ResidualOrderGross { get; init; }

    /// <summary>Gets the final settlement invoice.</summary>
    public Guid? FinalInvoiceId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when the chain was opened.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Presents a chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <returns>The chain as the lists show it.</returns>
    public static ChainDto From(DownPaymentChain chain)
    {
        ArgumentNullException.ThrowIfNull(chain);
        return new ChainDto
        {
            Id = chain.Id,
            ChainNumber = chain.ChainNumber,
            SourceType = chain.SourceType,
            SourceId = chain.SourceId,
            SourceNumber = chain.SourceNumber,
            SalesOrderId = chain.SalesOrderId,
            CustomerId = chain.CustomerId,
            CustomerName = chain.CustomerName,
            Currency = chain.Currency,
            Jurisdiction = chain.Jurisdiction,
            Status = chain.Status,
            TotalContractNet = chain.TotalContractNet,
            TotalContractVat = chain.TotalContractVat,
            TotalContractGross = chain.TotalContractGross,
            TotalEarnestDepositsHeld = chain.TotalEarnestDepositsHeld,
            TotalSecurityDepositsHeld = chain.TotalSecurityDepositsHeld,
            TotalAdvanceInvoicedNet = chain.TotalAdvanceInvoicedNet,
            TotalAdvanceInvoicedVat = chain.TotalAdvanceInvoicedVat,
            TotalAdvanceInvoicedGross = chain.TotalAdvanceInvoicedGross,
            TotalCreditedAdvancesGross = chain.TotalCreditedAdvancesGross,
            ResidualOrderGross = chain.ResidualOrderGross,
            FinalInvoiceId = chain.FinalInvoiceId,
            Notes = chain.Notes,
            CreatedAt = chain.CreatedAt,
        };
    }
}
