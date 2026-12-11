// <copyright file="GenerateFinalSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Issues the final settlement invoice of a chain and closes it.
/// </summary>
/// <param name="ChainId">The chain.</param>
public sealed record GenerateFinalSettlementCommand(Guid ChainId) : ICommand<FinalSettlementResultDto>, ITransactionalRequest
{
    /// <summary>The most deposits to impute at once.</summary>
    public const int MaxDeposits = 50;

    /// <summary>The document types the invoice may state.</summary>
    public static readonly IReadOnlyList<string> DocumentTypes = ["TD01", "TD24"];

    /// <summary>Gets the date of the invoice; today when omitted.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the due date; thirty days after the date when omitted.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the document type, TD01 or TD24 (the Italian fiscal engine derives it from the dates).</summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>Gets the payment method code.</summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>Gets the ids of the held earnest money to impute to the price first.</summary>
    public Optional<IReadOnlyList<string>?> ImputeDepositIds { get; init; }
}
