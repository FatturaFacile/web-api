// <copyright file="CreatePickingWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.PickingWaveRules;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Generates a draft picking wave ("POST /api/v1/wms/picking/waves").</summary>
/// <param name="Filters">The filters; an empty rule identifier means no rule.</param>
public sealed record CreatePickingWaveCommand(PreviewPickingWaveQuery Filters) : ICommand<PickingWaveDto>, ITransactionalRequest
{
    /// <summary>Gets the staging bin.</summary>
    public Guid? StagingBinId { get; init; }

    /// <summary>Gets the operator.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the planned start.</summary>
    public DateTime? PlannedStartAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets whether to release at once; the rule decides when not sent.</summary>
    public bool? AutoRelease { get; init; }
}
