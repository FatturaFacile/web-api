// <copyright file="SaveDashboardLayoutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Dashboard.Widgets;
using FatturaFacile.Domain.Dashboard;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Handles <see cref="SaveDashboardLayoutCommand"/>: the layout of the user is created or replaced.
/// </summary>
/// <param name="presenter">The layout presenter.</param>
/// <param name="layouts">The saved layouts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveDashboardLayoutCommandHandler(
    DashboardLayoutPresenter presenter,
    IRepository<DashboardLayout> layouts,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveDashboardLayoutCommand, DashboardLayoutDto>
{
    private static readonly IReadOnlyDictionary<string, JsonElement> NoSettings = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public Task<DashboardLayoutDto> Handle(SaveDashboardLayoutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DashboardLayoutDto> HandleCoreAsync(SaveDashboardLayoutCommand command, CancellationToken cancellationToken)
    {
        var saved = await presenter.FindSavedAsync(cancellationToken).ConfigureAwait(false);
        var name = command.Name.Value ?? saved?.Name ?? DashboardLayout.DefaultName;
        var placements = command.WidgetsLayout.Value!
            .Select(p => new WidgetPlacementDto(p.WidgetId!, p.X!.Value, p.Y!.Value, p.W!.Value, p.H!.Value, p.Settings ?? NoSettings))
            .ToList();
        var json = DashboardLayoutPresenter.Serialize(placements);
        if (saved is null)
        {
            saved = new DashboardLayout(currentUser.UserId ?? Guid.Empty, name, json);
            await layouts.AddAsync(saved, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            saved.Replace(name, json);
            layouts.Update(saved);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(saved);
    }
}
