// <copyright file="UpdateStatutoryNotesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="UpdateStatutoryNotesCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="notes">The notes.</param>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateStatutoryNotesCommandHandler(
    IRepository<StatutoryDossier> dossiers,
    IRepository<StatutoryNotes> notes,
    DossierAccess access,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateStatutoryNotesCommand, NotesDto>
{
    /// <inheritdoc/>
    public Task<NotesDto> Handle(UpdateStatutoryNotesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Merge(StatutoryNotes workspace, JsonElement tables)
    {
        var stored = NotesViews.Tables(workspace);
        var sources = StatutoryJson.Read<Dictionary<string, string>>(workspace.SourcesJson) ?? [with(StringComparer.Ordinal)];
        foreach (var edit in tables.Deserialize<Dictionary<string, JsonElement>>()!)
        {
            var table = stored[edit.Key] as JsonObject ?? [];
            foreach (var field in edit.Value.Deserialize<Dictionary<string, JsonElement>>()!)
            {
                table[field.Key] = JsonNode.Parse(field.Value.GetRawText());
            }

            table["manual"] = true;
            table["source"] = "manual";
            stored[edit.Key] = table.Parent is null ? table : table.DeepClone();
            sources[edit.Key] = "manual";
        }

        workspace.TablesJson = stored.ToJsonString();
        workspace.SourcesJson = StatutoryJson.Write(sources);
    }

    private static void Merge(StatutoryNotes workspace, IReadOnlyList<JsonElement> edits)
    {
        List<NarrativeSectionDto> sections = [.. NotesViews.Sections(workspace)];
        foreach (var edit in edits)
        {
            var key = edit.GetProperty("key").GetString()!;
            var body = edit.GetProperty("body").GetString()!;
            var title = edit.TryGetProperty("title", out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
            var index = sections.FindIndex(s => string.Equals(s.Key, key, StringComparison.Ordinal));
            if (index < 0)
            {
                sections.Add(new NarrativeSectionDto { Key = key, Title = title ?? key, Body = body, Edited = true });
            }
            else
            {
                sections[index] = sections[index] with { Title = title ?? sections[index].Title, Body = body, Edited = true };
            }
        }

        workspace.SectionsJson = StatutoryJson.Write(sections);
    }

    private async Task<NotesDto> HandleCoreAsync(UpdateStatutoryNotesCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var workspace = (await notes.ListAsync(n => n.DossierId == dossier.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw StatutoryErrors.NotesNotPopulated();
        if (request.Tables is { } tables)
        {
            Merge(workspace, tables);
        }

        if (request.Sections is { } sections)
        {
            Merge(workspace, sections);
        }

        notes.Update(workspace);
        DossierValidation.Invalidate(dossier);
        dossiers.Update(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return NotesViews.ToDto(workspace);
    }
}
