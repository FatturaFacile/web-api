// <copyright file="SaveMaintenanceWindowCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="SaveMaintenanceWindowCommand"/>.</summary>
/// <param name="windows">The windows.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="cache">The status page cache.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveMaintenanceWindowCommandHandler(
    IRepository<MaintenanceWindow> windows,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    PublicStatusCache cache,
    IMapper mapper)
    : IRequestHandler<SaveMaintenanceWindowCommand, MaintenanceWindowDto>
{
    /// <inheritdoc/>
    public Task<MaintenanceWindowDto> Handle(SaveMaintenanceWindowCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenanceWindowDto> HandleCoreAsync(SaveMaintenanceWindowCommand request, CancellationToken cancellationToken)
    {
        MaintenanceWindow window;
        if (request.Id is { } id)
        {
            window = await windows.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For("MaintenanceWindow", id);
            windows.Update(window);
        }
        else
        {
            window = new MaintenanceWindow { CreatedAt = clock.UtcNow };
            await windows.AddAsync(window, cancellationToken).ConfigureAwait(false);
        }

        window.Title = request.Title!.Trim();
        window.Message = request.Message ?? window.Message;
        window.ComponentsJson = request.Components is null ? window.ComponentsJson : JsonSerializer.Serialize(request.Components.Distinct(StringComparer.Ordinal));
        window.StartsAt = request.StartsAt!.Value.UtcDateTime;
        window.EndsAt = request.EndsAt!.Value.UtcDateTime;
        window.UpdatedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        cache.Clear();
        return mapper.Map<MaintenanceWindowDto>(window);
    }
}
