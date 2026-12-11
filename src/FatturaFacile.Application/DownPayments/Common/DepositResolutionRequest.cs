// <copyright file="DepositResolutionRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The way out chosen for a held deposit.
/// </summary>
/// <param name="Resolution">The resolution, see <see cref="Domain.DownPayments.DepositResolutions"/>.</param>
/// <param name="Date">The day of the resolution.</param>
/// <param name="Doubled">Whether a refund pays back the double (Art. 1385 c.c.).</param>
/// <param name="PaymentAccount">The account a refund is paid from, "bank" or "cash".</param>
/// <param name="Notes">The notes.</param>
public sealed record DepositResolutionRequest(string Resolution, DateOnly Date, bool Doubled, string? PaymentAccount, string? Notes);
