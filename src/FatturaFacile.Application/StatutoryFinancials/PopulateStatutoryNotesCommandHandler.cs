// <copyright file="PopulateStatutoryNotesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="PopulateStatutoryNotesCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="notes">The notes.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="tables">The tables.</param>
/// <param name="translator">The dictionary.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PopulateStatutoryNotesCommandHandler(
    IRepository<StatutoryDossier> dossiers,
    IRepository<StatutoryNotes> notes,
    IRepository<Tenant> tenants,
    DossierAccess access,
    NotesTables tables,
    ITranslator translator,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PopulateStatutoryNotesCommand, NotesDto>
{
    /// <inheritdoc/>
    public Task<NotesDto> Handle(PopulateStatutoryNotesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsManual(JsonNode? table) => table?["manual"] is JsonValue value && value.TryGetValue<bool>(out var manual) && manual;

    private async Task<NotesDto> HandleCoreAsync(PopulateStatutoryNotesCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var bundle = StatementStore.Read(dossier);
        var year = await access.YearAsync(dossier.FiscalYearId, cancellationToken).ConfigureAwait(false);
        var texts = await StatutoryTexts.LoadAsync(translator, dossier.Locale, cancellationToken).ConfigureAwait(false);
        var strategy = StatutoryStandards.For(dossier.AccountingStandard);
        var structure = strategy.NoteStructure(dossier.AccountingStandard);
        var workspace = (await notes.ListAsync(n => n.DossierId == dossier.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = workspace is null;
        workspace ??= new StatutoryNotes { DossierId = dossier.Id };

        var previousTables = NotesViews.Tables(workspace);
        var filled = new JsonObject();
        var sources = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in structure.Tables)
        {
            var table = IsManual(previousTables[name])
                ? previousTables[name]!.DeepClone()
                : await tables.BuildAsync(name, bundle, year, texts, cancellationToken).ConfigureAwait(false);
            sources[name] = table["source"]?.ToString() ?? "manual";
            filled[name] = table;
        }

        var tenant = dossier.TenantId is { } tenantId
            ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            : null;
        var values = NotesPlaceholders.Build(dossier, bundle, year, tenant);
        var previous = NotesViews.Sections(workspace).ToDictionary(s => s.Key, StringComparer.Ordinal);
        var sections = structure.Sections
            .Select(key =>
            {
                if (!request.OverwriteNarrative && previous.TryGetValue(key, out var kept) && kept.Edited)
                {
                    return kept;
                }

                var wording = texts.Render(key, values);
                return new NarrativeSectionDto { Key = key, Title = wording.Title, Body = wording.Body };
            })
            .ToList();
        sections.AddRange(previous.Values.Where(s => s.Edited && !structure.Sections.Contains(s.Key, StringComparer.Ordinal)));

        workspace.TaxonomyVersion = strategy.TaxonomyVersion;
        workspace.TablesJson = filled.ToJsonString();
        workspace.SectionsJson = StatutoryJson.Write(sections);
        workspace.SourcesJson = StatutoryJson.Write(sources);
        workspace.PopulatedAt = clock.UtcNow;
        if (isNew)
        {
            await notes.AddAsync(workspace, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            notes.Update(workspace);
        }

        DossierValidation.Invalidate(dossier);
        if (string.Equals(dossier.Status, StatutoryVocabulary.Reclassified, StringComparison.Ordinal))
        {
            dossier.Status = StatutoryVocabulary.NotesPopulated;
        }

        dossiers.Update(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return NotesViews.ToDto(workspace);
    }
}
