// <copyright file="GetApprovalRequestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetApprovalRequestQuery"/>.</summary>
/// <param name="finder">The approval finder.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetApprovalRequestQueryHandler(DmsApprovalFinder finder, DmsAccess access, DmsApprovalPresenter presenter)
    : IRequestHandler<GetApprovalRequestQuery, DmsApprovalRequestDto>
{
    /// <inheritdoc/>
    public Task<DmsApprovalRequestDto> Handle(GetApprovalRequestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsApprovalRequestDto> HandleCoreAsync(GetApprovalRequestQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var approval = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);

        return (await presenter.PresentAsync([approval], withDecisions: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
