// <copyright file="RecurringContractErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// The errors of the recurring contracts.
/// </summary>
public static class RecurringContractErrors
{
    /// <summary>The code of a contract that does not exist.</summary>
    public const string ContractNotFound = "recurring_contract_not_found";

    /// <summary>The code of a billing run that does not exist.</summary>
    public const string RunNotFound = "billing_run_not_found";

    /// <summary>Gets the error of a billing run that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Run() => new(RunNotFound, "Billing run not found.", parameters: null);

    /// <summary>Gets the error of a contract that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Contract() => new(ContractNotFound, "Recurring contract not found.", parameters: null);
}
