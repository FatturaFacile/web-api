// <copyright file="SaveCommissionSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Sets the accounts of the commission accrual ("PUT /api/v1/invoicing/commission-settings"); a manager only.
/// </summary>
public sealed record SaveCommissionSettingsCommand : ICommand<CommissionSettingsDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the expense account (required, must exist for the tenant).
    /// </summary>
    public Optional<Guid?> ExpenseAccountId { get; init; }

    /// <summary>
    /// Gets the payable account (required, must exist for the tenant).
    /// </summary>
    public Optional<Guid?> PayableAccountId { get; init; }
}
