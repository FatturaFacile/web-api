// <copyright file="CreateWorkshopCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Handles <see cref="CreateWorkshopCommand"/>. The code of a standard workshop may be used to override it.
/// </summary>
/// <param name="workshops">The workshops.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWorkshopCommandHandler(IRepository<EducationalWorkshop> workshops, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWorkshopCommand, WorkshopDto>
{
    /// <inheritdoc/>
    public Task<WorkshopDto> Handle(CreateWorkshopCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkshopDto> HandleCoreAsync(CreateWorkshopCommand command, CancellationToken cancellationToken)
    {
        var code = command.Code.Value!.ToUpperInvariant();
        if (await workshops.AnyAsync(w => w.Code == code && w.TenantId != null, cancellationToken).ConfigureAwait(false))
        {
            throw AdventureParksErrors.CodeTaken(code);
        }

        var workshop = new EducationalWorkshop(code);
        command.ApplyTo(workshop);
        await workshops.AddAsync(workshop, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return WorkshopDto.From(workshop);
    }
}
