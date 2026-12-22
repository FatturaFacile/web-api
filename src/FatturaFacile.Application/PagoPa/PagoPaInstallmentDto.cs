// <copyright file="PagoPaInstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa.Gateways;

namespace FatturaFacile.Application.PagoPa;

/// <summary>One payment of the installment plan of a debt position.</summary>
public sealed record PagoPaInstallmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position in the plan, from 1.</summary>
    public int InstallmentNumber { get; init; }

    /// <summary>Gets the unique payment identifier.</summary>
    public string Iuv { get; init; } = string.Empty;

    /// <summary>Gets the number of the payment notice.</summary>
    public string NoticeNumber { get; init; } = string.Empty;

    /// <summary>Gets the amount, in cents.</summary>
    public long AmountCents { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets how the amount goes to the beneficiaries.</summary>
    public IReadOnlyList<PagoPaTransferLine> TransferBreakdown { get; init; } = [];
}
