// <copyright file="GetDashboardLayoutQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Handles <see cref="GetDashboardLayoutQuery"/>.
/// </summary>
/// <param name="presenter">The layout presenter.</param>
public sealed class GetDashboardLayoutQueryHandler(DashboardLayoutPresenter presenter) : IRequestHandler<GetDashboardLayoutQuery, DashboardLayoutDto>
{
    /// <inheritdoc/>
    public Task<DashboardLayoutDto> Handle(GetDashboardLayoutQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DashboardLayoutDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        presenter.Present(await presenter.FindSavedAsync(cancellationToken).ConfigureAwait(false));
}
