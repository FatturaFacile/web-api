// <copyright file="CreateYearEndRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="CreateYearEndRunCommand"/>: a run of its own with one line, a positive or negative amount.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="corridors">The monitor.</param>
/// <param name="writer">The run writer.</param>
/// <param name="records">The runs and lines.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateYearEndRunCommandHandler(
    AgreementViews agreements,
    CorridorService corridors,
    RunWriter writer,
    RunInvoicingRepositories records,
    RunViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateYearEndRunCommand, RunDetailDto>
{
    private const string Source = "year_end_adjustment";

    private const string YearEnd = "YEAR_END";

    /// <inheritdoc/>
    public Task<RunDetailDto> Handle(CreateYearEndRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TransferPricingRunLine Line(TransferPricingRun run, TransferPricingAgreement agreement, CorridorIndicatorDto result, decimal amount) => new()
    {
        RunId = run.Id,
        AgreementId = agreement.Id,
        RecipientTenantId = agreement.RecipientTenantId,
        RecipientCompanyId = agreement.RecipientCompanyId,
        CostClassification = TransferPricingRunVocabulary.EligibleIndirect,
        DriverSharePct = 100m,
        MarkupAmount = amount,
        TotalLineAmount = amount,
        SourceReferenceType = Source,
        SourceReferenceId = string.Create(CultureInfo.InvariantCulture, $"{agreement.Id}:{run.FiscalYear}:{result.Indicator}"),
        SourceDescription = string.Create(CultureInfo.InvariantCulture, $"{result.Indicator} -> {result.Adjustment!.Target:0.0000}"),
        PostingDate = run.PeriodEnd,
        BenefitTestEvidenceJson = JsonSerializer.Serialize(new YearEndEvidence(result.Indicator, result.Adjustment, result.Ytd)),
    };

    private async Task<RunDetailDto> HandleCoreAsync(CreateYearEndRunCommand request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.RequireAsync(request.AgreementId, cancellationToken).ConfigureAwait(false);
        var year = request.Input.FiscalYear!.Value;
        var result = await corridors.AdjustmentAsync(agreement, year, request.Input.Indicator, cancellationToken).ConfigureAwait(false);
        var amount = result.Adjustment is { } adjustment ? decimal.Parse(adjustment.AdjustmentAmount, CultureInfo.InvariantCulture) : 0m;
        if (amount == 0m)
        {
            throw TransferPricingErrors.NoAdjustmentNeeded();
        }

        await EnsureNoneAsync(agreement.Id, year, cancellationToken).ConfigureAwait(false);
        var run = new TransferPricingRun
        {
            GroupId = agreement.GroupId,
            ProviderCompanyId = agreement.ProviderCompanyId,
            ProviderTenantId = agreement.ProviderTenantId,
            RunCode = await writer.NextCodeAsync(year, cancellationToken).ConfigureAwait(false),
            PeriodStart = new DateOnly(year, 1, 1),
            PeriodEnd = new DateOnly(year, 12, 31),
            FiscalYear = year,
            PeriodKind = YearEnd,
            RunType = TransferPricingRunVocabulary.YearEndAdjustment,
            Status = TransferPricingRunVocabulary.Simulated,
            AgreementIds = [agreement.Id],
            AppliedMarkupAmount = amount,
            TotalRechargeAmount = amount,
            Currency = agreement.Currency,
            Notes = request.Input.Notes,
        };
        await records.Runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        await records.Lines.AddAsync(Line(run, agreement, result, amount), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(run, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureNoneAsync(Guid agreementId, int year, CancellationToken cancellationToken)
    {
        var runs = await records.Runs.ListAsync(
            r => r.FiscalYear == year && r.RunType == TransferPricingRunVocabulary.YearEndAdjustment && r.Status != TransferPricingRunVocabulary.Reversed,
            cancellationToken).ConfigureAwait(false);
        if (runs.Any(r => r.AgreementIds?.Contains(agreementId) == true))
        {
            throw TransferPricingErrors.AdjustmentExists();
        }
    }
}
