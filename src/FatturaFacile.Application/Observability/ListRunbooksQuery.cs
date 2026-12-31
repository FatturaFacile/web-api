// <copyright file="ListRunbooksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Every runbook, by title.</summary>
public sealed record ListRunbooksQuery : IRequest<IReadOnlyList<RunbookDto>>;
