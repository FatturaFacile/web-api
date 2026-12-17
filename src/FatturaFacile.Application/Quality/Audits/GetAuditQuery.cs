// <copyright file="GetAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Reads an audit.</summary>
/// <param name="Id">The audit.</param>
public sealed record GetAuditQuery(Guid Id) : IRequest<AuditDto>;
