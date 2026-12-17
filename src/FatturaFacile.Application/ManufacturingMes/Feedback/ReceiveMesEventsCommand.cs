// <copyright file="ReceiveMesEventsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>A batch of outbox messages of the MES Core relay.</summary>
/// <param name="Credentials">The signed caller.</param>
public sealed record ReceiveMesEventsCommand(MesCredentials Credentials) : ICommand<MesWireResultsDto>;
