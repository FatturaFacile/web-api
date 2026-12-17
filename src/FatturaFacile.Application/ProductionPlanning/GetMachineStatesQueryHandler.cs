// <copyright file="GetMachineStatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>
/// Handles <see cref="GetMachineStatesQuery"/>. The state comes from the machine status and the last telemetry; setup
/// is never reported until the edge signals are ported.
/// </summary>
/// <param name="machines">The machines.</param>
public sealed class GetMachineStatesQueryHandler(IRepository<ManufacturingMachine> machines)
    : IRequestHandler<GetMachineStatesQuery, MachineStatesDto>
{
    private const string Fault = "FAULT";

    private const string Maintenance = "MAINTENANCE";

    /// <inheritdoc/>
    public Task<MachineStatesDto> Handle(GetMachineStatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static string State(ManufacturingMachine machine) => (machine.Status, machine.TelemetryStatus) switch
    {
        ("maintenance", _) => Maintenance,
        (_, "fault") => Fault,
        (_, "online") => "RUNNING",
        _ => "IDLE",
    };

    private async Task<MachineStatesDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = (await machines.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .OrderBy(m => m.MachineCode, StringComparer.Ordinal)
            .Select(m => (Machine: m, State: State(m)))
            .ToList();
        var byState = new[] { "RUNNING", "SETUP", "IDLE", Fault, Maintenance }.ToDictionary(s => s, s => rows.Count(r => string.Equals(r.State, s, StringComparison.Ordinal)), StringComparer.Ordinal);
        var alerts = rows.Where(r => string.Equals(r.State, Fault, StringComparison.Ordinal) || string.Equals(r.State, Maintenance, StringComparison.Ordinal))
            .Select(r => new MachineAlertDto(r.Machine.Id, r.Machine.MachineCode, r.State, r.Machine.TelemetryLastSeenAt))
            .ToList();
        return new(byState, alerts);
    }
}
