// <copyright file="CreateWorkingCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Creates a working calendar.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="writer">The writer.</param>
public sealed class CreateWorkingCalendarCommandHandler(IRepository<ManufacturingWorkingCalendar> calendars, WorkingCalendarWriter writer)
    : IRequestHandler<CreateWorkingCalendarCommand, WorkingCalendarDto>
{
    /// <inheritdoc/>
    public Task<WorkingCalendarDto> Handle(CreateWorkingCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkingCalendarDto> HandleCoreAsync(CreateWorkingCalendarCommand request, CancellationToken cancellationToken)
    {
        var calendar = new ManufacturingWorkingCalendar();
        await calendars.AddAsync(calendar, cancellationToken).ConfigureAwait(false);
        return await writer.SaveAsync(calendar, request, cancellationToken).ConfigureAwait(false);
    }
}
