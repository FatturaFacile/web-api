// <copyright file="ListEnrolmentApplicationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Handles <see cref="ListEnrolmentApplicationsQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="applications">The applications.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListEnrolmentApplicationsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentApplication> applications,
    IGridQuery grid)
    : IRequestHandler<ListEnrolmentApplicationsQuery, GridResult<EnrolmentApplicationDto>>
{
    private static readonly GridColumnMap<AssociationEnrolmentApplication> Columns = new GridColumnMap<AssociationEnrolmentApplication>()
        .Add("created_at", x => x.CreatedAt)
        .Add("status", x => x.Status)
        .Add("form_id", x => x.FormId)
        .Add("decided_at", x => x.DecidedAt);

    /// <inheritdoc/>
    public Task<GridResult<EnrolmentApplicationDto>> Handle(ListEnrolmentApplicationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EnrolmentApplicationDto>> HandleCoreAsync(ListEnrolmentApplicationsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var source = applications.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            source = source.Where(a => a.Status == request.Status);
        }

        if (request.FormId is { } formId)
        {
            source = source.Where(a => a.FormId == formId);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(EnrolmentApplicationMapping.ToDto);
    }
}
