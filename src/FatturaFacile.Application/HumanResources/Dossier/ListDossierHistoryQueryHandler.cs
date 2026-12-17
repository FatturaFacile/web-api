// <copyright file="ListDossierHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Handles <see cref="ListDossierHistoryQuery"/>.</summary>
/// <param name="history">The history dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class ListDossierHistoryQueryHandler(IRepository<DossierHistoryEntry> history, DossierAccess access, DossierRecorder recorder, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<ListDossierHistoryQuery, IReadOnlyList<DossierHistoryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DossierHistoryDto>> Handle(ListDossierHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DossierHistoryDto>> HandleCoreAsync(ListDossierHistoryQuery request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = employee.Id;
        var entries = await history.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var personal = DossierViewerExtensions.ShowsPersonalData(viewer.LevelFor(employee));
        JsonElement? Snapshot(string? value) => personal && value is not null ? JsonSerializer.Deserialize<JsonElement>(access.Reveal(value)!) : null;
        await recorder.ReadAsync(id.ToString("D"), "history_viewed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        DossierHistoryDto Entry(DossierHistoryEntry item) => mapper.Map<DossierHistoryDto>(item) with
        {
            PreviousSnapshot = Snapshot(item.PreviousSnapshot),
            NewSnapshot = Snapshot(item.NewSnapshot),
        };
        return [.. entries.OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.RecordedAt).Select(Entry)];
    }
}
