// <copyright file="UpdateDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Changes an allocation driver; the code and the type of a system driver are kept.</summary>
public sealed record UpdateDriverCommand : DriverFields, ICommand<DriverDto>, ITransactionalRequest
{
    /// <summary>Gets the driver.</summary>
    public Guid Id { get; init; }
}
