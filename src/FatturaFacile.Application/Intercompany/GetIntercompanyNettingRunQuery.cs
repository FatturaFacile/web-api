// <copyright file="GetIntercompanyNettingRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a netting run.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record GetIntercompanyNettingRunQuery(Guid Id) : IRequest<IntercompanyNettingRunDto>;
