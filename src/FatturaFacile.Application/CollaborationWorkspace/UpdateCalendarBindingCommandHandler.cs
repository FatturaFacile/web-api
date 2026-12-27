// <copyright file="UpdateCalendarBindingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="UpdateCalendarBindingCommand"/>.</summary>
/// <param name="own">The own bindings.</param>
/// <param name="bindings">The bindings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateCalendarBindingCommandHandler(CalendarBindings own, IRepository<CalendarSyncBinding> bindings, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCalendarBindingCommand, CalendarBindingDto>
{
    /// <inheritdoc/>
    public Task<CalendarBindingDto> Handle(UpdateCalendarBindingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CalendarBindingDto> HandleCoreAsync(UpdateCalendarBindingCommand request, CancellationToken cancellationToken)
    {
        var binding = await own.RequireOwnAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        binding.SyncDirection = input.SyncDirection ?? binding.SyncDirection;
        binding.SyncCrmMeetings = input.SyncCrmMeetings ?? binding.SyncCrmMeetings;
        binding.SyncFieldServiceVisits = input.SyncFieldServiceVisits ?? binding.SyncFieldServiceVisits;
        binding.SyncApprovedLeaves = input.SyncApprovedLeaves ?? binding.SyncApprovedLeaves;
        binding.SyncTaxDeadlines = input.SyncTaxDeadlines ?? binding.SyncTaxDeadlines;

        // A binding that stops reading forgets the token: a later switch back starts from a full listing.
        if (string.Equals(binding.SyncDirection, CalendarSyncDirections.ErpToCalendarOnly, StringComparison.Ordinal))
        {
            binding.ProtectedDeltaToken = null;
        }

        bindings.Update(binding);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CalendarBindingDto>(binding);
    }
}
