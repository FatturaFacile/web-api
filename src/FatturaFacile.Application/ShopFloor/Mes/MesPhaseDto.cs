// <copyright file="MesPhaseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>A phase, or an operation nobody took over yet, as the operator board shows it.</summary>
public sealed record MesPhaseDto
{
    /// <summary>Gets the phase; nothing for an available operation.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the actions allowed in the status.</summary>
    public IReadOnlyList<string> AllowedActions { get; init; } = [];

    /// <summary>Gets the status a suspended phase resumes to.</summary>
    public string? ResumeTo { get; init; }

    /// <summary>Gets the machine mode.</summary>
    public string MachineMode { get; init; } = string.Empty;

    /// <summary>Gets the operator.</summary>
    public Guid? OperatorId { get; init; }

    /// <summary>Gets the machine.</summary>
    public Guid? MachineId { get; init; }

    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the production order.</summary>
    public MesOrderDto ProductionOrder { get; init; } = new();

    /// <summary>Gets the operation.</summary>
    public MesOperationDto Operation { get; init; } = new();

    /// <summary>Gets the engineering drawing of the item.</summary>
    public MesDrawingDto? EngineeringDrawing { get; init; }

    /// <summary>Gets the running interval.</summary>
    public MesOpenIntervalDto? OpenInterval { get; init; }

    /// <summary>Gets the times up to the server time.</summary>
    public MesTimesDto Times { get; init; } = new();

    /// <summary>Gets the declared pieces.</summary>
    public MesDeclaredDto Declared { get; init; } = new();

    /// <summary>Gets the number of registered consumptions.</summary>
    public int ConsumptionsCount { get; init; }

    /// <summary>Gets the components of the order.</summary>
    public IReadOnlyList<MesComponentDto> Components { get; init; } = [];

    /// <summary>Gets the take-over instant.</summary>
    public DateTime? TakenOverAt { get; init; }

    /// <summary>Gets the closing instant.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the server time the answer was computed at.</summary>
    public DateTime ServerTime { get; init; }
}
