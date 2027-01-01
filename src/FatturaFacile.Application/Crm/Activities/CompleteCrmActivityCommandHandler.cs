// <copyright file="CompleteCrmActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="CompleteCrmActivityCommand"/>.</summary>
public sealed class CompleteCrmActivityCommandHandler(
    IRepository<CrmActivity> activities,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CompleteCrmActivityCommand, CrmActivityDto>
{
    /// <inheritdoc/>
    public Task<CrmActivityDto> Handle(CompleteCrmActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmActivityDto> HandleCoreAsync(CompleteCrmActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await activities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmActivity), request.Id);
        activity.Status = CrmActivityStatuses.Completed;
        activity.CompletedAt = clock.UtcNow;
        activity.Outcome = request.Outcome;
        activities.Update(activity);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CrmActivityDto>(activity);
    }
}
