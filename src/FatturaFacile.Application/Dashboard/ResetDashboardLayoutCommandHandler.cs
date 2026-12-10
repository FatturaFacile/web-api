// <copyright file="ResetDashboardLayoutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Dashboard;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Handles <see cref="ResetDashboardLayoutCommand"/>.
/// </summary>
/// <param name="presenter">The layout presenter.</param>
/// <param name="layouts">The saved layouts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResetDashboardLayoutCommandHandler(
    DashboardLayoutPresenter presenter,
    IRepository<DashboardLayout> layouts,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<ResetDashboardLayoutCommand, DashboardLayoutDto>
{
    /// <inheritdoc/>
    public Task<DashboardLayoutDto> Handle(ResetDashboardLayoutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DashboardLayoutDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? Guid.Empty;
        foreach (var layout in await layouts.ListAsync(l => l.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            layouts.Remove(layout);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(layout: null);
    }
}
