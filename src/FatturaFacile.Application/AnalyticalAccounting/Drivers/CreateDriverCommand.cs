// <copyright file="CreateDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Creates an allocation driver.</summary>
public sealed record CreateDriverCommand : DriverFields, ICommand<DriverDto>, ITransactionalRequest;
