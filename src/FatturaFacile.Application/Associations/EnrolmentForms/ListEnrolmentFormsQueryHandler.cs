// <copyright file="ListEnrolmentFormsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Handles <see cref="ListEnrolmentFormsQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="forms">The forms.</param>
/// <param name="documents">The documents.</param>
/// <param name="grid">The grid.</param>
public sealed class ListEnrolmentFormsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentForm> forms,
    IRepository<AssociationEnrolmentFormDocument> documents,
    IGridQuery grid)
    : IRequestHandler<ListEnrolmentFormsQuery, GridResult<EnrolmentFormDto>>
{
    private static readonly GridColumnMap<AssociationEnrolmentForm> Columns = new GridColumnMap<AssociationEnrolmentForm>()
        .Add("created_at", x => x.CreatedAt)
        .Add("title", x => x.Title)
        .Add("is_active", x => x.IsActive)
        .Add("opens_at", x => x.OpensAt)
        .Add("closes_at", x => x.ClosesAt)
        .Add("year_id", x => x.YearId);

    /// <inheritdoc/>
    public Task<GridResult<EnrolmentFormDto>> Handle(ListEnrolmentFormsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EnrolmentFormDto>> HandleCoreAsync(ListEnrolmentFormsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var result = await grid.ExecuteAsync(
            forms.Query().OrderByDescending(f => f.CreatedAt).ThenByDescending(f => f.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(f => f.Id).ToList() ?? [];
        var rows = ids.Count == 0 ? [] : await documents.ListAsync(d => ids.Contains(d.FormId), cancellationToken).ConfigureAwait(false);
        var byForm = rows.ToLookup(d => d.FormId);
        return result.Map(f => EnrolmentFormMapping.ToDto(f) with { Documents = EnrolmentFormMapping.ToDtos(byForm[f.Id]) });
    }
}
