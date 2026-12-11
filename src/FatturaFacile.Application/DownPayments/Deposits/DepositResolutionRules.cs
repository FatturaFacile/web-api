// <copyright file="DepositResolutionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DownPayments;
using FluentValidation.Results;

namespace FatturaFacile.Application.DownPayments.Deposits;

/// <summary>
/// The field rules of the resolution of a deposit, shared by its preview and its resolution (Laravel "ResolveDepositRequest").
/// </summary>
public static class DepositResolutionRules
{
    /// <summary>The two refund modes.</summary>
    public static readonly IReadOnlyList<string> RefundModes = ["single", "double"];

    /// <summary>Checks the resolution fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="resolution">The way out.</param>
    /// <param name="date">The day of the resolution.</param>
    /// <param name="refundMode">The refund mode.</param>
    /// <param name="paymentAccount">The account a refund is paid from.</param>
    /// <param name="notes">The notes.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<string?> resolution, Optional<DateOnly?> date, Optional<string?> refundMode, Optional<string?> paymentAccount, Optional<string?> notes)
    {
        ContractRules.OneOf(failures, "resolution", resolution, Presence.Required, DepositResolutions.All);
        _ = ContractRules.Filled(failures, "date", date, Presence.Optional);
        var refund = string.Equals(resolution.Value, DepositResolutions.Refund, StringComparison.Ordinal);
        ContractRules.OneOf(failures, "refund_mode", refundMode, refund ? Presence.Required : Presence.Optional, RefundModes);
        ContractRules.OneOf(failures, "payment_account", paymentAccount, Presence.Optional, PaymentAccounts.All);
        ContractRules.Text(failures, "notes", notes, Presence.Optional, EarnestAndSecurityDeposit.NotesMaxLength);
    }
}
