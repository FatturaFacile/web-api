// <copyright file="OpenBankingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>The business errors of open banking.</summary>
public static class OpenBankingErrors
{
    /// <summary>The code of a missing consent.</summary>
    public const string ConsentNotFoundCode = "treasury_open_banking_consent_not_found";

    /// <summary>The code of a consent that is no longer active.</summary>
    public const string ConsentInactiveCode = "treasury_open_banking_consent_inactive";

    /// <summary>The code of a missing payment.</summary>
    public const string PaymentNotFoundCode = "treasury_open_banking_payment_not_found";

    /// <summary>The code of a provider that is not configured.</summary>
    public const string ProviderRequiredCode = "treasury_open_banking_provider_required";

    /// <summary>The code of the simulator used in production.</summary>
    public const string SimulatorInProductionCode = "treasury_open_banking_simulator_in_production";

    /// <summary>The code of a supplier invoice that cannot be paid.</summary>
    public const string InvoiceBlockedCode = "treasury_open_banking_invoice_not_approved";

    /// <summary>The consent does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ConsentNotFound() => new(ConsentNotFoundCode, "The open banking consent does not exist.", parameters: null);

    /// <summary>The payment does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException PaymentNotFound() => new(PaymentNotFoundCode, "The open banking payment does not exist.", parameters: null);

    /// <summary>The consent is no longer active.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ConsentInactive() => new(ConsentInactiveCode, "This consent is no longer active.");

    /// <summary>No provider is configured.</summary>
    /// <returns>The exception.</returns>
    public static ServiceUnavailableException ProviderRequired() =>
        new(ProviderRequiredCode, "No open banking provider is configured.");

    /// <summary>A simulator cannot be used in production.</summary>
    /// <returns>The exception.</returns>
    public static ServiceUnavailableException SimulatorInProduction() =>
        new(SimulatorInProductionCode, "The open banking simulator cannot be used in production.");

    /// <summary>The supplier invoice waits for approval or was rejected.</summary>
    /// <param name="number">The invoice number.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvoiceBlocked(string number) =>
        new(InvoiceBlockedCode, "passive_invoice_id", $"Supplier invoice [{number}] is not approved for payment.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });
}
