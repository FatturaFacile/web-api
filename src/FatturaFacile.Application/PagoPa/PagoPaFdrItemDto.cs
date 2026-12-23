// <copyright file="PagoPaFdrItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>A payment line of a flow of the settlement.</summary>
public sealed record PagoPaFdrItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the unique payment identifier.</summary>
    public string Iuv { get; init; } = string.Empty;

    /// <summary>Gets the unique collection identifier.</summary>
    public string Iur { get; init; } = string.Empty;

    /// <summary>Gets what was paid, in cents.</summary>
    public long PaidAmountCents { get; init; }

    /// <summary>Gets the outcome code of the payment.</summary>
    public string OutcomeCode { get; init; } = string.Empty;

    /// <summary>Gets the date of the outcome.</summary>
    public DateOnly? SettlementDate { get; init; }

    /// <summary>Gets the debt position the line pays.</summary>
    public Guid? DebtPositionId { get; init; }

    /// <summary>Gets the installment the line pays.</summary>
    public Guid? InstallmentId { get; init; }

    /// <summary>Gets how the line relates to the debt positions.</summary>
    public string MatchStatus { get; init; } = string.Empty;
}
