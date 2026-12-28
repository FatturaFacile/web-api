// <copyright file="UpdateSloObjectiveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="UpdateSloObjectiveCommand"/>.</summary>
/// <param name="objectives">The objectives.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="calculator">The calculator.</param>
/// <param name="clock">The clock.</param>
public sealed class UpdateSloObjectiveCommandHandler(IRepository<SloObjective> objectives, IUnitOfWork unitOfWork, SloCalculator calculator, IDateTimeProvider clock)
    : IRequestHandler<UpdateSloObjectiveCommand, SloReportDto>
{
    /// <inheritdoc/>
    public Task<SloReportDto> Handle(UpdateSloObjectiveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SloReportDto> HandleCoreAsync(UpdateSloObjectiveCommand request, CancellationToken cancellationToken)
    {
        if (!StatusComponents.All.Contains(request.Component, StringComparer.Ordinal))
        {
            throw EntityNotFoundException.For("StatusComponent", request.Component);
        }

        var rows = await objectives.ListAsync(o => o.Component == request.Component, cancellationToken).ConfigureAwait(false);
        var row = rows.Count > 0 ? rows[0] : new SloObjective { Component = request.Component };
        row.AvailabilityTarget = request.AvailabilityTarget!.Value;
        row.LatencyTargetMs = request.LatencyTargetMs!.Value;
        row.LatencyComplianceTarget = request.LatencyComplianceTarget!.Value;
        row.WindowDays = request.WindowDays!.Value;
        row.UpdatedAt = clock.UtcNow;
        if (rows.Count > 0)
        {
            objectives.Update(row);
        }
        else
        {
            await objectives.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await calculator.ReportAsync([request.Component], cancellationToken).ConfigureAwait(false))[0];
    }
}
