// <copyright file="SimulateAdrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Simulates the ADR evaluation of a load; nothing is stored.</summary>
public sealed record SimulateAdrCommand : ICommand<AdrEvaluationDto>, ITransactionalRequest
{
    /// <summary>Gets the Items value.</summary>
    public IReadOnlyList<AdrLoadRow> Items { get; init; } = [];

    /// <summary>Gets the DriverCertificateId value.</summary>
    public Guid? DriverCertificateId { get; init; }

    /// <summary>Gets the VehicleProfileId value.</summary>
    public Guid? VehicleProfileId { get; init; }

    /// <summary>Gets the Date value.</summary>
    public DateOnly? Date { get; init; }

    /// <summary>Gets the Language value.</summary>
    public string? Language { get; init; }
}
