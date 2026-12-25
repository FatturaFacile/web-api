// <copyright file="SaveStatutoryDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="SaveStatutoryDossierCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="access">The lookups of dossiers and years.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveStatutoryDossierCommandHandler(
    IRepository<StatutoryDossier> dossiers,
    DossierAccess access,
    DossierViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveStatutoryDossierCommand, DossierSummaryDto>
{
    /// <inheritdoc/>
    public Task<DossierSummaryDto> Handle(SaveStatutoryDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyDetails(StatutoryDossier dossier, SaveStatutoryDossierCommand request)
    {
        dossier.Title = request.Title.Or(dossier.Title);
        dossier.Locale = request.Locale.Or(fallback: null) ?? dossier.Locale;
        dossier.Currency = request.Currency.Or(fallback: null)?.ToUpperInvariant() ?? dossier.Currency;
        dossier.ShareCapital = request.ShareCapital.Or(dossier.ShareCapital);
        if (request.Options.HasValue)
        {
            dossier.OptionsJson = Raw(request.Options.Value);
        }

        if (request.HiddenReservesConfig.HasValue)
        {
            dossier.HiddenReservesJson = Raw(request.HiddenReservesConfig.Value);
            dossier.HiddenReservesResultJson = null;
        }

        if (request.Dividends.HasValue || request.OtherReserves.HasValue || request.CarriedForward.HasValue)
        {
            var inputs = StatutoryJson.Read<AllocationInputs>(dossier.AllocationInputsJson) ?? new AllocationInputs();
            dossier.AllocationInputsJson = StatutoryJson.Write(inputs with
            {
                Dividends = request.Dividends.Or(inputs.Dividends),
                OtherReserves = request.OtherReserves.Or(inputs.OtherReserves),
                CarriedForward = request.CarriedForward.Or(inputs.CarriedForward),
            });
        }
    }

    private static string? Raw(JsonElement? value) => value is { ValueKind: not JsonValueKind.Null } element ? element.GetRawText() : null;

    private async Task<DossierSummaryDto> HandleCoreAsync(SaveStatutoryDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = request.Id is { } id
            ? await UpdateAsync(id, request, cancellationToken).ConfigureAwait(false)
            : await CreateAsync(request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.SummaryAsync(dossier, cancellationToken).ConfigureAwait(false);
    }

    private async Task<StatutoryDossier> CreateAsync(SaveStatutoryDossierCommand request, CancellationToken cancellationToken)
    {
        var standard = request.AccountingStandard.Value!;
        var strategy = StatutoryStandards.For(standard);
        var year = await access.YearAsync(request.FiscalYearId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var comparative = request.ComparativePriorYearId.Or(fallback: null);
        await CheckComparativeAsync(comparative, year.Id, cancellationToken).ConfigureAwait(false);
        var method = request.IncomeStatementMethod.Or(fallback: null) ?? StatutoryVocabulary.TotalCost;
        if (!strategy.IncomeStatementMethods(standard).Contains(method, StringComparer.Ordinal))
        {
            throw StatutoryErrors.MethodNotAllowed(method, standard);
        }

        var swiss = string.Equals(strategy.Jurisdiction, "CH", StringComparison.Ordinal);
        var dossier = new StatutoryDossier
        {
            FiscalYearId = year.Id,
            ComparativePriorYearId = comparative,
            AccountingStandard = standard,
            RoundingMode = request.RoundingToUnitMode.Or(fallback: null) ?? StatutoryVocabulary.ExactCents,
            IncomeStatementMethod = method,
            CashFlowMethod = request.CashFlowMethod.Or(fallback: null) ?? StatutoryVocabulary.Indirect,
            Locale = swiss ? "de" : "it",
            Currency = swiss ? "CHF" : "EUR",
        };
        dossier.AssignCompany(year.CompanyId);
        ApplyDetails(dossier, request);
        await dossiers.AddAsync(dossier, cancellationToken).ConfigureAwait(false);
        return dossier;
    }

    private async Task<StatutoryDossier> UpdateAsync(Guid id, SaveStatutoryDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(id, cancellationToken).ConfigureAwait(false);
        var before = (dossier.AccountingStandard, dossier.RoundingMode, dossier.IncomeStatementMethod, dossier.CashFlowMethod, dossier.ComparativePriorYearId);
        dossier.AccountingStandard = request.AccountingStandard.Or(fallback: null) ?? dossier.AccountingStandard;
        dossier.RoundingMode = request.RoundingToUnitMode.Or(fallback: null) ?? dossier.RoundingMode;
        dossier.IncomeStatementMethod = request.IncomeStatementMethod.Or(fallback: null) ?? dossier.IncomeStatementMethod;
        dossier.CashFlowMethod = request.CashFlowMethod.Or(fallback: null) ?? dossier.CashFlowMethod;
        if (!StatutoryStandards.For(dossier.AccountingStandard).IncomeStatementMethods(dossier.AccountingStandard).Contains(dossier.IncomeStatementMethod, StringComparer.Ordinal))
        {
            dossier.IncomeStatementMethod = StatutoryVocabulary.TotalCost;
        }

        if (request.ComparativePriorYearId.HasValue)
        {
            await CheckComparativeAsync(request.ComparativePriorYearId.Value, dossier.FiscalYearId, cancellationToken).ConfigureAwait(false);
            dossier.ComparativePriorYearId = request.ComparativePriorYearId.Value;
        }

        ApplyDetails(dossier, request);
        var stale = before != (dossier.AccountingStandard, dossier.RoundingMode, dossier.IncomeStatementMethod, dossier.CashFlowMethod, dossier.ComparativePriorYearId);
        if (stale && !string.Equals(dossier.Status, StatutoryVocabulary.Draft, StringComparison.Ordinal))
        {
            DossierValidation.Invalidate(dossier);
            dossier.Status = StatutoryVocabulary.Draft;
        }

        // The allocation and the hidden reserves follow the changed wishes while the statements still fit the settings.
        if (!stale && dossier.BalanceSheetJson is not null)
        {
            DossierProcessor.Refresh(dossier, StatementStore.Read(dossier));
        }

        dossiers.Update(dossier);
        return dossier;
    }

    private async Task CheckComparativeAsync(Guid? comparative, Guid year, CancellationToken cancellationToken)
    {
        if (comparative is not { } prior)
        {
            return;
        }

        if (prior == year)
        {
            throw StatutoryErrors.ComparativeYearSame();
        }

        _ = await access.YearAsync(prior, cancellationToken).ConfigureAwait(false);
    }
}
