// <copyright file="InstallmentPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The installment plan wizard (Laravel "InstallmentPlanService"): the preset templates and the sequential computation of every
/// installment over the VAT rates of the source. Each installment is split over what the earlier installments left of every rate (so the
/// last one takes exactly the rest, to the cent) and the plan can never state more than the source holds.
/// </summary>
public static class InstallmentPlanner
{
    /// <summary>The template of three advances, 30 %, 40 % and 30 %.</summary>
    public const string Template304030 = "30_40_30";

    /// <summary>The template of two advances of 50 %.</summary>
    public const string Template5050 = "50_50";

    /// <summary>The template of an earnest money deposit and a balance.</summary>
    public const string TemplateCaparraBalance = "caparra_balance";

    private const decimal Hundred = 100m;

    /// <summary>Gets the names of the preset templates.</summary>
    public static IReadOnlyList<string> TemplateNames { get; } = [Template304030, Template5050, TemplateCaparraBalance];

    /// <summary>Gets the preset templates of the wizard, as installment inputs.</summary>
    /// <returns>The installments of every template, by name.</returns>
    public static IReadOnlyDictionary<string, IReadOnlyList<InstallmentInput>> Presets()
    {
        static InstallmentInput Advance(string trigger, decimal percentage) =>
            new(trigger, CalculationModes.Percentage, percentage, Amount: null, InstrumentTypes.AdvanceInvoiceImmediate);
        return new Dictionary<string, IReadOnlyList<InstallmentInput>>(StringComparer.Ordinal)
        {
            [Template304030] =
            [
                Advance(InstallmentTriggers.OnOrderConfirmation, 30m),
                Advance(InstallmentTriggers.OnMaterialDelivery, 40m),
                Advance(InstallmentTriggers.OnCommissioning, 30m),
            ],
            [Template5050] =
            [
                Advance(InstallmentTriggers.OnOrderConfirmation, 50m),
                Advance(InstallmentTriggers.OnMaterialDelivery, 50m),
            ],
            [TemplateCaparraBalance] =
            [
                new InstallmentInput(InstallmentTriggers.OnOrderConfirmation, CalculationModes.Percentage, 10m, Amount: null, InstrumentTypes.EarnestMoneyDeposit),
                Advance(InstallmentTriggers.OnMaterialDelivery, 40m),
            ],
        };
    }

    /// <summary>Gets the gross a source holds: every net plus its VAT.</summary>
    /// <param name="bases">The net per VAT rate.</param>
    /// <returns>The gross.</returns>
    public static decimal GrossOf(IReadOnlyList<VatBase> bases)
    {
        ArgumentNullException.ThrowIfNull(bases);
        return DocumentTotalsCalculator.Round(bases.Sum(b => b.Net + DocumentTotalsCalculator.Round(b.Net * b.Rate / Hundred)));
    }

    /// <summary>Computes the plan over the VAT rates of the source, installment by installment.</summary>
    /// <param name="bases">The net of the source per VAT rate.</param>
    /// <param name="installments">The installments as stated.</param>
    /// <returns>The computed installments.</returns>
    /// <exception cref="FieldRuleViolationException">An installment is malformed or the plan states more than the source holds.</exception>
    public static IReadOnlyList<PlanRow> Compute(IReadOnlyList<VatBase> bases, IReadOnlyList<InstallmentInput> installments)
    {
        ArgumentNullException.ThrowIfNull(bases);
        ArgumentNullException.ThrowIfNull(installments);
        if (installments.Count == 0)
        {
            throw DownPaymentErrors.PlanRequiresInstallments();
        }

        var residual = bases.ToDictionary(b => b.Rate, b => b.Net);
        var contractNet = bases.Sum(b => b.Net);
        var contractGross = GrossOf(bases);
        var rows = new List<PlanRow>();
        for (var index = 0; index < installments.Count; index++)
        {
            var sequence = index + 1;
            var input = installments[index];
            var instrument = InstrumentTypes.All.Contains(input.InstrumentType ?? string.Empty, StringComparer.Ordinal) ? input.InstrumentType! : throw DownPaymentErrors.InstallmentInvalidInstrument(sequence);
            var mode = CalculationModes.All.Contains(input.CalculationMode ?? string.Empty, StringComparer.Ordinal) ? input.CalculationMode! : throw DownPaymentErrors.InstallmentInvalidMode(sequence);
            var trigger = InstallmentTriggers.All.Contains(input.TriggerType ?? string.Empty, StringComparer.Ordinal) ? input.TriggerType! : throw DownPaymentErrors.InstallmentInvalidTrigger(sequence);
            var percentage = string.Equals(mode, CalculationModes.Percentage, StringComparison.Ordinal) ? DocumentTotalsCalculator.Round(input.Percentage ?? 0m) : (decimal?)null;
            var amount = string.Equals(mode, CalculationModes.Percentage, StringComparison.Ordinal) ? (decimal?)null : DocumentTotalsCalculator.Round(input.Amount ?? 0m);
            if (percentage is <= 0m or > Hundred || amount is <= 0m)
            {
                throw DownPaymentErrors.InstallmentInvalidAmount(sequence);
            }

            AdvanceRow row;
            if (IsDeposit(instrument))
            {
                row = DepositRow(mode, percentage, amount, contractGross);
            }
            else
            {
                try
                {
                    row = ComputeAdvance(mode, percentage, amount, contractNet, OpenBases(residual), sequence);
                }
                catch (FieldRuleViolationException exception) when (string.Equals(exception.Code, "down_payments_advance_exceeds_residual", StringComparison.Ordinal))
                {
                    // An advance that no longer fits what the earlier installments left means the plan as a whole states more than the order holds.
                    throw DownPaymentErrors.PlanExceedsContract(contractGross, sequence);
                }

                foreach (var slice in row.VatBreakdown)
                {
                    residual[slice.VatRate] = DocumentTotalsCalculator.Round(residual[slice.VatRate] - slice.Net);
                }
            }

            var label = string.IsNullOrEmpty(input.MilestoneLabel)
                ? "Installment " + sequence.ToString(CultureInfo.InvariantCulture)
                : input.MilestoneLabel[..Math.Min(input.MilestoneLabel.Length, 200)];
            rows.Add(new PlanRow(sequence, label, trigger, input.DueDate, mode, percentage, row.AmountNet, row.AmountVat, row.AmountGross, instrument, row.VatBreakdown, row.RoundingDrift));
        }

        var advancesGross = rows.Where(r => !string.Equals(r.InstrumentType, InstrumentTypes.SecurityDeposit, StringComparison.Ordinal)).Sum(r => r.AmountGross);
        return DocumentTotalsCalculator.Round(advancesGross) > contractGross ? throw DownPaymentErrors.PlanExceedsContract(contractGross) : rows;
    }

    /// <summary>Computes what one advance installment asks for, split over the VAT rates still open.</summary>
    /// <param name="mode">The calculation mode.</param>
    /// <param name="percentage">The percentage of the contract.</param>
    /// <param name="amount">The fixed amount.</param>
    /// <param name="contractNet">The net of the whole contract.</param>
    /// <param name="openBases">The net still open per VAT rate.</param>
    /// <param name="sequence">The installment, for the error.</param>
    /// <returns>The amount and its slices.</returns>
    /// <exception cref="FieldRuleViolationException">The amount exceeds what is open.</exception>
    public static AdvanceRow ComputeAdvance(string mode, decimal? percentage, decimal? amount, decimal contractNet, IReadOnlyList<VatBase> openBases, int sequence = 0)
    {
        ArgumentNullException.ThrowIfNull(mode);
        ArgumentNullException.ThrowIfNull(openBases);
        var openNet = openBases.Sum(b => b.Net);
        var requestedNet = mode switch
        {
            CalculationModes.Percentage => DocumentTotalsCalculator.Round(contractNet * (percentage ?? 0m) / Hundred),
            CalculationModes.FixedNet => amount,
            _ => null,
        };
        if (openNet == 0m || (requestedNet is { } wanted && wanted > openNet))
        {
            throw DownPaymentErrors.AdvanceExceedsResidual(sequence, DocumentTotalsCalculator.Round(openNet));
        }

        IReadOnlyList<VatSlice> slices;
        decimal drift;
        if (requestedNet is { } net)
        {
            // The last slice of a percentage plan asks exactly for what is left, never a cent more.
            slices = MultiVatAllocator.AllocateNet(openNet - net < 0.01m ? openNet : net, openBases);
            drift = 0m;
        }
        else
        {
            var gross = amount ?? 0m;
            if (gross > GrossOf(openBases))
            {
                throw DownPaymentErrors.AdvanceExceedsResidual(sequence, DocumentTotalsCalculator.Round(openNet));
            }

            slices = MultiVatAllocator.AllocateGross(gross, openBases);
            drift = MultiVatAllocator.Drift(gross, slices);
        }

        foreach (var slice in slices)
        {
            if (slice.Net > openBases.Where(b => b.Rate == slice.VatRate).Sum(b => b.Net))
            {
                throw DownPaymentErrors.AdvanceExceedsResidual(sequence, DocumentTotalsCalculator.Round(openNet));
            }
        }

        return new AdvanceRow(
            DocumentTotalsCalculator.Round(slices.Sum(s => s.Net)),
            DocumentTotalsCalculator.Round(slices.Sum(s => s.Vat)),
            DocumentTotalsCalculator.Round(slices.Sum(s => s.Gross)),
            slices,
            drift);
    }

    private static bool IsDeposit(string instrument) =>
        InstrumentTypes.IsDeposit(instrument);

    private static List<VatBase> OpenBases(Dictionary<decimal, decimal> residual) =>
        [.. residual.OrderBy(pair => pair.Key).Select(pair => new VatBase(pair.Key, pair.Value))];

    private static AdvanceRow DepositRow(string mode, decimal? percentage, decimal? amount, decimal contractGross)
    {
        var gross = string.Equals(mode, CalculationModes.Percentage, StringComparison.Ordinal)
            ? DocumentTotalsCalculator.Round(contractGross * (percentage ?? 0m) / Hundred)
            : amount ?? 0m;

        // A deposit is outside the VAT scope: net and gross are the same amount and no VAT is stated.
        return new AdvanceRow(gross, 0m, gross, [], 0m);
    }
}
