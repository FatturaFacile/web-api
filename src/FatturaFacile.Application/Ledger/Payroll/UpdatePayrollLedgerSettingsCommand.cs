// <copyright file="UpdatePayrollLedgerSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Changes the payroll accounts of the tenant (Laravel "PayrollLedgerController@updateSettings"): only the fields that are sent change,
/// and a null account clears its field. Needs accounting access.
/// </summary>
public sealed record UpdatePayrollLedgerSettingsCommand : ICommand<PayrollLedgerSettingsDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the accounts that were sent, by field name (see <see cref="FatturaFacile.Domain.Ledger.PayrollAccountFields"/>); a null value clears the field.
    /// </summary>
    public IReadOnlyDictionary<string, Guid?> Accounts { get; init; } = new Dictionary<string, Guid?>(StringComparer.Ordinal);

    /// <summary>
    /// Gets the account of each wage type code; null clears the map.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, Guid?>?> WageTypeAccounts { get; init; }
}
