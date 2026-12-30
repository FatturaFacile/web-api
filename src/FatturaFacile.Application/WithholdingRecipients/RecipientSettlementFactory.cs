// <copyright file="RecipientSettlementFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Freezes the figures of a calculation into a settlement.</summary>
public static class RecipientSettlementFactory
{
    /// <summary>Creates the settlement; the document number and the INL communication are set by the caller.</summary>
    /// <param name="profile">The recipient.</param>
    /// <param name="payment">The payment.</param>
    /// <param name="input">The calculation input.</param>
    /// <param name="result">The calculation.</param>
    /// <returns>The settlement.</returns>
    public static RecipientSettlement Create(RecipientProfile profile, RecipientPaymentInput payment, CompensationInput input, CompensationResult result)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(payment);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(result);
        var paymentDate = input.PaymentDate;
        var lines = RecipientF24Lines.Build(profile.Regime, result, paymentDate, input.TaxYear);
        return new RecipientSettlement
        {
            RecipientProfileId = profile.Id,
            Regime = profile.Regime,
            Jurisdiction = RecipientRegimes.Jurisdiction(profile.Regime),
            Currency = result.Currency,
            ServiceDate = payment.ServiceDate ?? paymentDate,
            PaymentDate = paymentDate,
            TaxYear = input.TaxYear,
            AccrualMonth = paymentDate.ToString("yyyy-MM", CultureInfo.InvariantCulture),
            GrossAmount = result.Gross,
            FlatRateDeduction = result.FlatRateDeduction,
            TaxableBase = result.TaxableBase,
            WithholdingRate = result.WithholdingRate,
            IrpefWithholding = result.Withholding,
            InpsBase = result.InpsBase,
            InpsTotal = result.InpsTotal,
            InpsWorker = result.InpsWorker,
            InpsCompany = result.InpsCompany,
            StampDuty = result.StampDuty,
            EnasarcoBase = result.EnasarcoBase,
            EnasarcoAgent = result.EnasarcoAgent,
            EnasarcoCompany = result.EnasarcoCompany,
            FirrAccrual = result.FirrAccrual,
            AvsBase = result.AvsBase,
            AvsEmployee = result.AvsEmployee,
            AvsEmployer = result.AvsEmployer,
            AcquisitionExpenses = result.AcquisitionExpenses,
            SourceTax = result.SourceTax,
            NonTaxableAmount = result.NonTaxable,
            NonTaxableCode = result.NonTaxableCode,
            CuCausal = profile.CuCausal ?? result.CuCausal,
            NetPayable = result.NetPayable,
            CompanyCost = result.CompanyCost,
            F24DueDate = lines.Count > 0 ? CashPeriods.F24DueDate(paymentDate) : null,
            F24Lines = JsonSerializer.Serialize(lines),
            UniemensRequired = result.InpsTotal > 0m,
            PaymentReference = payment.PaymentReference,
            Breakdown = JsonSerializer.Serialize(new RecipientSettlementBreakdownDto([.. result.Thresholds], [.. result.Notes], result.EffectiveRate)),
            Warnings = JsonSerializer.Serialize(result.Warnings),
            Notes = payment.Notes,
        };
    }
}
