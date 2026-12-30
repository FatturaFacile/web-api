// <copyright file="ListDataSubjectRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Handles <see cref="ListDataSubjectRequestsQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="requests">The requests.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class ListDataSubjectRequestsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationDataSubjectRequest> requests,
    DataSubjectRequests presenter,
    IGridQuery grid,
    TimeProvider timeProvider)
    : IRequestHandler<ListDataSubjectRequestsQuery, GridResult<DataSubjectRequestDto>>
{
    private static readonly GridColumnMap<AssociationDataSubjectRequest> Columns = new GridColumnMap<AssociationDataSubjectRequest>()
        .Add("kind", x => x.Kind)
        .Add("status", x => x.Status)
        .Add("received_at", x => x.ReceivedAt)
        .Add("due_on", x => x.DueOn);

    /// <inheritdoc/>
    public Task<GridResult<DataSubjectRequestDto>> Handle(ListDataSubjectRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DataSubjectRequestDto>> HandleCoreAsync(ListDataSubjectRequestsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var source = requests.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status;
            source = source.Where(r => r.Status == status);
        }

        if (request.Overdue)
        {
            var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
            source = source.Where(r => (r.Status == AssociationDataSubjectRequest.ReceivedStatus
                    || r.Status == AssociationDataSubjectRequest.InProgressStatus
                    || r.Status == AssociationDataSubjectRequest.ExtendedStatus)
                && (r.ExtendedDueOn ?? r.DueOn) < today);
        }

        var result = await grid.ExecuteAsync(source.OrderBy(r => r.DueOn).ThenBy(r => r.Id), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(presenter.Present);
    }
}
