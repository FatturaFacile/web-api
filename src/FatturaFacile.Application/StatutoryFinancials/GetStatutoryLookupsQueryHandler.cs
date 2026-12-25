// <copyright file="GetStatutoryLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GetStatutoryLookupsQuery"/>.</summary>
/// <param name="years">The fiscal years.</param>
/// <param name="translator">The dictionary.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetStatutoryLookupsQueryHandler(IRepository<FiscalYear> years, ITranslator translator, IMapper mapper)
    : IRequestHandler<GetStatutoryLookupsQuery, StatutoryLookupsDto>
{
    private static readonly string[] LabelKinds = ["report_label", "eligibility_message"];
    private static readonly string[] NarrativeKinds = ["narrative_section", "management_report", "minutes"];
    private static readonly string[] WhatIfParameters =
    [
        "ebitda_change_percent", "revenue_change_percent", "debt_service_change_percent", "extra_liquidity", "expected_cash_flow_6m", "debt_service_6m", "opening_liquidity",
    ];

    /// <inheritdoc/>
    public Task<StatutoryLookupsDto> Handle(GetStatutoryLookupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(JsonElement? value) => value switch
    {
        { ValueKind: JsonValueKind.String } element => element.GetString(),
        { ValueKind: JsonValueKind.Number } element => element.GetRawText(),
        _ => null,
    };

    private static StandardLookupDto Standard(string value, StatutoryTexts texts)
    {
        var strategy = StatutoryStandards.For(value);
        var wording = texts.Render("standard." + value);
        return new StandardLookupDto
        {
            Value = value,
            Jurisdiction = strategy.Jurisdiction,
            Scheme = StatutoryStandards.Scheme(value),
            LegalReference = StatutoryStandards.LegalReference(value),
            Label = wording.Title,
            Description = wording.Body,
            IncomeStatementMethods = strategy.IncomeStatementMethods(value),
            CashFlowMethods = StatutoryVocabulary.CashFlowMethods,
            CashFlowLabel = strategy.CashFlowLabel,
            PdfaProfile = strategy.PdfAProfile,
            Notes = strategy.NoteStructure(value),
        };
    }

    private async Task<StatutoryLookupsDto> HandleCoreAsync(GetStatutoryLookupsQuery request, CancellationToken cancellationToken)
    {
        var language = request.Locale ?? "it";
        var texts = await StatutoryTexts.LoadAsync(translator, language, cancellationToken).ConfigureAwait(false);
        var fiscalYears = await years.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var templates = StatutoryReferenceData.Templates;
        return new StatutoryLookupsDto
        {
            Locale = language,
            Standards = [.. StatutoryVocabulary.Standards.Select(s => Standard(s, texts))],
            RoundingModes = [.. StatutoryVocabulary.RoundingModes.Select(m => new RoundingModeDto(m, StatutoryStandards.Scale(m)))],
            Statuses = StatutoryVocabulary.Statuses,
            FiscalYears = mapper.Map<List<FiscalYearRefDto>>(fiscalYears.OrderByDescending(y => y.StartDate).ToList()),
            Labels = templates
                .Where(t => LabelKinds.Contains(t.Kind, StringComparer.Ordinal))
                .ToDictionary(t => t.TemplateKey, t => texts.Render(t.TemplateKey), StringComparer.Ordinal),
            NarrativeTemplates =
            [
                .. templates
                    .Where(t => NarrativeKinds.Contains(t.Kind, StringComparer.Ordinal))
                    .Select(t =>
                    {
                        var wording = texts.Render(t.TemplateKey);
                        return new NarrativeTemplateDto(t.TemplateKey, t.Family, wording.Title, wording.Body, t.Placeholders);
                    }),
            ],
            Ratios =
            [
                .. StatutoryReferenceData.Ratios.Select(r => new RatioDefinitionDto
                {
                    Code = r.Code,
                    Family = r.Family,
                    Unit = r.Unit,
                    Direction = r.Direction,
                    WarningThreshold = Text(r.WarningThreshold),
                    CriticalThreshold = Text(r.CriticalThreshold),
                    IsCrisisIndicator = r.IsCrisisIndicator,
                    Label = texts.Find($"ratio.{r.Code}.label") ?? r.Code,
                    Description = texts.Find($"ratio.{r.Code}.description") ?? string.Empty,
                }),
            ],
            WhatIfParameters = WhatIfParameters,
        };
    }
}
