// <copyright file="UpdateWorkshopCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Handles <see cref="UpdateWorkshopCommand"/> without ever touching the standard catalogue.
/// </summary>
/// <param name="catalogue">The catalogue.</param>
/// <param name="workshops">The workshops.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWorkshopCommandHandler(
    WorkshopCatalogue catalogue,
    IRepository<EducationalWorkshop> workshops,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWorkshopCommand, WorkshopDto>
{
    /// <inheritdoc/>
    public Task<WorkshopDto> Handle(UpdateWorkshopCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkshopDto> HandleCoreAsync(UpdateWorkshopCommand command, CancellationToken cancellationToken)
    {
        var workshop = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (workshop.TenantId is null)
        {
            workshop = await OwnCopyAsync(workshop, cancellationToken).ConfigureAwait(false);
        }

        command.ApplyTo(workshop);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return WorkshopDto.From(workshop);
    }

    private async Task<EducationalWorkshop> OwnCopyAsync(EducationalWorkshop standard, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new ForbiddenAccessException("tenant_context_required", "A tenant is required.");
        var code = standard.Code;
        var own = await workshops.ListAsync(w => w.Code == code && w.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        if (own.Count > 0)
        {
            return await catalogue.RequireAsync(own[0].Id, cancellationToken).ConfigureAwait(false);
        }

        var copy = standard.CopyFor(tenantId);
        await workshops.AddAsync(copy, cancellationToken).ConfigureAwait(false);
        return copy;
    }
}
