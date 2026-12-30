// <copyright file="AssignAdrTransportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Assigns the driver certificate and vehicle of a delivery note.</summary>
public sealed record AssignAdrTransportCommand : ICommand<AdrEvaluationDto>, ITransactionalRequest
{
    /// <summary>Gets the DeliveryNoteId value.</summary>
    public Guid DeliveryNoteId { get; init; }

    /// <summary>Gets the DriverCertificateId value.</summary>
    public Guid? DriverCertificateId { get; init; }

    /// <summary>Gets the VehicleProfileId value.</summary>
    public Guid? VehicleProfileId { get; init; }
}
