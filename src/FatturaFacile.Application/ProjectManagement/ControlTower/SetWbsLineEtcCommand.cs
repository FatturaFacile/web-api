// <copyright file="SetWbsLineEtcCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Sets or clears the manual estimate to complete of a baseline cost line.</summary>
public sealed record SetWbsLineEtcCommand : ICommand<BaselineLineDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the baseline cost line.</summary>
    public Guid LineId { get; init; }

    /// <summary>Gets the manual estimate to complete; null clears it. The field must be sent.</summary>
    public Optional<decimal?> ManualEtcOverride { get; init; }
}
