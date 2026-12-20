// <copyright file="RecordShortTimeReimbursementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Records the compensation the authority paid for a submitted short-time work claim.</summary>
public sealed record RecordShortTimeReimbursementCommand : ICommand<PayrollShortTimeClaimDto>, ITransactionalRequest
{
    /// <summary>Gets the claim.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the compensation paid out.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the date of the payment (today when it is not sent).</summary>
    public Optional<DateOnly?> PaidOn { get; init; }
}
