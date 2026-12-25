// <copyright file="GetStatutoryPreviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GetStatutoryPreviewQuery"/>.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="sources">The XBRL sources.</param>
/// <param name="deposits">The deposit packages.</param>
/// <param name="translator">The dictionary.</param>
public sealed class GetStatutoryPreviewQueryHandler(DossierAccess access, XbrlSources sources, DepositPackages deposits, ITranslator translator)
    : IRequestHandler<GetStatutoryPreviewQuery, PreviewDto>
{
    private const int ExcerptLength = 12000;

    /// <inheritdoc/>
    public Task<PreviewDto> Handle(GetStatutoryPreviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PreviewSectionDto Section(string statement, IReadOnlyList<StatutoryLineDto> lines, StatutoryTexts texts) =>
        new(
            statement,
            texts.Render("report." + statement).Title,
            [
                .. lines.Select(l => new PreviewRowDto
                {
                    Code = l.Code,
                    Label = texts.Line(l.Code),
                    Level = l.Level,
                    IsTotal = l.IsTotal,
                    IsRounding = l.IsRounding,
                    XbrlElement = l.XbrlElement,
                    Amount = l.Amount,
                    ComparativeAmount = l.ComparativeAmount,
                }),
            ]);

    private async Task<PreviewDto> HandleCoreAsync(GetStatutoryPreviewQuery request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var source = await sources.ReadAsync(dossier, cancellationToken).ConfigureAwait(false);
        var texts = await StatutoryTexts.LoadAsync(translator, dossier.Locale, cancellationToken).ConfigureAwait(false);
        var notes = await sources.NotesAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        var package = await deposits.FindAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        var xml = Encoding.UTF8.GetString(XbrlInstanceBuilder.Build(source));
        List<PreviewSectionDto> sections =
        [
            Section("balance_sheet", source.BalanceSheet, texts),
            Section("income_statement", source.IncomeStatement, texts),
        ];
        if (source.CashFlow.Count > 0)
        {
            sections.Add(Section("cash_flow", source.CashFlow, texts));
        }

        var taxonomy = source.Taxonomy;
        return new PreviewDto
        {
            Title = texts.Render("report.ministerial_preview").Title,
            Standard = dossier.AccountingStandard,
            LegalReference = StatutoryStandards.LegalReference(dossier.AccountingStandard),
            Scale = source.Scale,
            Currency = dossier.Currency,
            Taxonomy = new PreviewTaxonomyDto(taxonomy.Version, taxonomy.Prefix, taxonomy.Namespace, taxonomy.EntryPoint),
            HasComparative = source.PriorYear is not null,
            Sections = sections,
            Notes = notes is null ? null : new PreviewNotesDto(notes.QuantitativeTables, notes.NarrativeTextSections),
            Validation = DepositPackages.View(dossier, package)?.TebeniValidationReport,
            XbrlExcerpt = xml.Length > ExcerptLength ? xml[..ExcerptLength] : xml,
            XbrlTruncated = xml.Length > ExcerptLength,
        };
    }
}
