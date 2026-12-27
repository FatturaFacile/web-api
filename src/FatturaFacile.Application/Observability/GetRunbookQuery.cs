// <copyright file="GetRunbookQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>One runbook.</summary>
/// <param name="Id">The runbook.</param>
public sealed record GetRunbookQuery(Guid Id) : IRequest<RunbookDto>;
