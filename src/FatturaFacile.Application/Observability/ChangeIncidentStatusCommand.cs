// <copyright file="ChangeIncidentStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Acknowledges or resolves an incident by hand.</summary>
/// <param name="Id">The incident.</param>
/// <param name="Status">"acknowledged" or "resolved".</param>
public sealed record ChangeIncidentStatusCommand(Guid Id, string Status) : IRequest;
