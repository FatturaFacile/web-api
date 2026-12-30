// <copyright file="RecipientPaymentPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>
/// Posts the payment of a compensation (cash principle). The recipient row is touched, so two concurrent postings for one recipient
/// collide on its version instead of both reading the same year totals.
/// </summary>
/// <param name="profiles">The recipients.</param>
/// <param name="settlements">The settlements.</param>
/// <param name="engine">The calculation engine.</param>
/// <param name="coverage">The INL gate.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecipientPaymentPoster(
    IRepository<RecipientProfile> profiles,
    IRepository<RecipientSettlement> settlements,
    CompensationEngine engine,
    InlCoverage coverage,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Posts a validated payment and saves it, so that the next one sees it in the year totals.</summary>
    /// <param name="payment">The payment.</param>
    /// <param name="field">The request field of the recipient, for the error of an unknown one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement and the recipient.</returns>
    public Task<(RecipientSettlement Settlement, RecipientProfile Profile)> PostAsync(RecipientPaymentInput payment, string field, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payment);
        ArgumentNullException.ThrowIfNull(field);
        return PostCoreAsync(payment, field, cancellationToken);
    }

    private async Task<(RecipientSettlement Settlement, RecipientProfile Profile)> PostCoreAsync(RecipientPaymentInput payment, string field, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(payment.RecipientProfileId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField(field, "The selected recipient profile id is invalid.");
        if (!profile.IsActive)
        {
            throw WithholdingRecipientErrors.RecipientInactive();
        }

        var paymentDate = payment.PaymentDate!.Value;
        var serviceDate = payment.ServiceDate ?? paymentDate;
        if (serviceDate > paymentDate)
        {
            throw WithholdingRecipientErrors.ServiceAfterPayment();
        }

        var notification = string.Equals(profile.Regime, RecipientRegimes.OccasionalWorker, StringComparison.Ordinal)
            ? await coverage.RequireAsync(profile.Id, serviceDate, cancellationToken).ConfigureAwait(false)
            : null;
        var facts = new CompensationFacts
        {
            GrossAmount = payment.GrossAmount,
            PaymentDate = paymentDate,
            ServiceDate = serviceDate,
            PerformanceDays = payment.PerformanceDays,
            AcquisitionExpenses = payment.AcquisitionExpenses,
        };
        var input = await engine.InputAsync(facts, profile, cancellationToken).ConfigureAwait(false);
        var result = CompensationCalculators.Calculate(input);
        if (result.NetPayable <= 0m)
        {
            throw WithholdingRecipientErrors.NetNotPositive();
        }

        var settlement = RecipientSettlementFactory.Create(profile, payment, input, result);
        settlement.InlNotificationId = notification?.Id;
        settlement.DocumentNumber = payment.DocumentNumber ?? await NextNumberAsync(input.TaxYear, cancellationToken).ConfigureAwait(false);
        profile.LastPostedAt = clock.UtcNow;
        await settlements.AddAsync(settlement, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (settlement, profile);
    }

    private async Task<string> NextNumberAsync(int taxYear, CancellationToken cancellationToken)
    {
        var count = await settlements.CountAsync(s => s.TaxYear == taxYear, cancellationToken).ConfigureAwait(false);
        return string.Create(CultureInfo.InvariantCulture, $"CP-{taxYear}-{count + 1:00000}");
    }
}
