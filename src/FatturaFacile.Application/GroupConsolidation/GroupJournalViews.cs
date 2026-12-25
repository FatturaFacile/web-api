// <copyright file="GroupJournalViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads and presents the consolidation journals.</summary>
/// <param name="journals">The journals.</param>
/// <param name="lines">The journal lines.</param>
/// <param name="translator">The dictionary.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GroupJournalViews(IRepository<EliminationJournal> journals, IRepository<EliminationJournalLine> lines, ITranslator translator, IMapper mapper)
{
    /// <summary>Loads a journal.</summary>
    /// <param name="id">The journal.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The journal that was found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such journal.</exception>
    public async Task<EliminationJournal> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await journals.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw GroupConsolidationErrors.JournalNotFound();

    /// <summary>Lists the journals of a perimeter, the automatic ones first, without their lines.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="phase">The phase to filter on.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The journals.</returns>
    public async Task<IReadOnlyList<JournalDto>> ListAsync(Guid perimeterId, string? phase, CancellationToken cancellationToken)
    {
        var rows = await journals.ListAsync(j => j.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false);
        var all = (await lines.ListAsync(l => l.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false)).ToLookup(l => l.JournalId);
        return
        [
            .. rows.Where(j => string.IsNullOrWhiteSpace(phase) || string.Equals(j.Phase, phase, StringComparison.Ordinal))
                .OrderByDescending(j => j.IsAutomatic)
                .ThenBy(j => j.Number, StringComparer.Ordinal)
                .Select(j => Present(j, [.. all[j.Id]], includeLines: false)),
        ];
    }

    /// <summary>Presents a journal with its lines.</summary>
    /// <param name="journal">The journal.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<JournalDto> ViewAsync(EliminationJournal journal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(journal);
        return ViewCoreAsync(journal, cancellationToken);
    }

    /// <summary>Presents a journal and its totals.</summary>
    /// <param name="journal">The journal.</param>
    /// <param name="rows">Its lines.</param>
    /// <param name="includeLines">Whether the lines are part of the view.</param>
    /// <returns>The view.</returns>
    public JournalDto Present(EliminationJournal journal, IReadOnlyList<EliminationJournalLine> rows, bool includeLines)
    {
        ArgumentNullException.ThrowIfNull(journal);
        ArgumentNullException.ThrowIfNull(rows);
        return mapper.Map<JournalDto>(journal) with
        {
            DescriptionParams = journal.DescriptionParamsJson is null ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(journal.DescriptionParamsJson),
            TotalDebit = GroupMath.Text(rows.Sum(l => l.Debit)),
            TotalCredit = GroupMath.Text(rows.Sum(l => l.Credit)),
            LinesCount = rows.Count,
            Lines = includeLines ? mapper.Map<IReadOnlyList<JournalLineDto>>(rows.OrderBy(l => l.LineNo).ToList()) : null,
        };
    }

    /// <summary>Numbers a new manual adjustment after the highest one of the year.</summary>
    /// <param name="perimeter">The perimeter.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The number.</returns>
    public Task<string> NextAdjustmentNumberAsync(GroupPerimeter perimeter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(perimeter);
        return NextCoreAsync(perimeter, cancellationToken);
    }

    /// <summary>Names a group account in the language of the request.</summary>
    /// <param name="accountCode">The account.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The name, or the code when the chart does not know it.</returns>
    public async Task<string> AccountNameAsync(string accountCode, CancellationToken cancellationToken)
    {
        var name = await translator.TranslateAsync("CONS.ACC." + accountCode, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? accountCode;
        return name.Length > 160 ? name[..160] : name;
    }

    private async Task<JournalDto> ViewCoreAsync(EliminationJournal journal, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.JournalId == journal.Id, cancellationToken).ConfigureAwait(false);
        return Present(journal, rows, includeLines: true);
    }

    private async Task<string> NextCoreAsync(GroupPerimeter perimeter, CancellationToken cancellationToken)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"ADJ-{perimeter.FiscalYear}-");
        var rows = await journals.ListAsync(j => j.PerimeterId == perimeter.Id && !j.IsAutomatic, cancellationToken).ConfigureAwait(false);
        var last = rows
            .Select(j => int.TryParse(j.Number.AsSpan(j.Number.AsSpan().LastIndexOf('-') + 1), NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : 0)
            .DefaultIfEmpty(0)
            .Max();
        return prefix + (last + 1).ToString("0000", CultureInfo.InvariantCulture);
    }
}
