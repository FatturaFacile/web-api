// <copyright file="TestPreservationConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Tests the connection to the conservator of the configuration.</summary>
public sealed record TestPreservationConnectionCommand : IRequest<PreservationConnectionDto>;
