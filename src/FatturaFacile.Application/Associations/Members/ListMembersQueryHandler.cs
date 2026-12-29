// <copyright file="ListMembersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="ListMembersQuery"/>.</summary>
/// <remarks>One page of the registry.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="queries">The registry filter.</param>
/// <param name="presenter">The record presenter.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListMembersQueryHandler(
    AssociationCapabilityGate gate,
    MemberQueries queries,
    MemberPresenter presenter,
    IGridQuery grid)
    : IRequestHandler<ListMembersQuery, GridResult<MemberDto>>
{
    private static readonly GridColumnMap<AssociationMember> Columns = new GridColumnMap<AssociationMember>()
        .Add("status", x => x.Status)
        .Add("joined_on", x => x.JoinedOn)
        .Add("left_on", x => x.LeftOn)
        .Add("family_id", x => x.FamilyId)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<MemberDto>> Handle(ListMembersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MemberDto>> HandleCoreAsync(ListMembersQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var result = await grid.ExecuteAsync(queries.Filtered(request.Filter), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var records = (await presenter.PresentAsync([.. result.Page?.Items ?? []], cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.Id);
        return result.Map(m => records[m.Id]);
    }
}
