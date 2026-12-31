// <copyright file="DeleteRunbookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Deletes a runbook and detaches it from the rules and incidents.</summary>
/// <param name="Id">The runbook.</param>
public sealed record DeleteRunbookCommand(Guid Id) : IRequest;
