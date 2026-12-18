// <copyright file="DeleteTimeEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Handles <see cref="DeleteTimeEventCommand"/>.</summary>
/// <param name="events">The clock events.</param>
/// <param name="actors">The actors.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTimeEventCommandHandler(IRepository<ClockEvent> events, TimeActors actors, TimeRecorder recorder, TimeViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTimeEventCommand, ClockEventDto>
{
    /// <inheritdoc/>
    public Task<ClockEventDto> Handle(DeleteTimeEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClockEventDto> HandleCoreAsync(DeleteTimeEventCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var target = await events.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);

        // A deleted or replaced event is gone for the caller, as a soft deleted record is.
        if (target is not { IsVoided: false })
        {
            throw HrErrors.TimeEventNotFound();
        }

        await recorder.DeleteAsync(target, request.Reason.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.View(target);
    }
}
