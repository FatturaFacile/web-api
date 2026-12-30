// <copyright file="GetIntercompanyLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the codes of the module.
/// </summary>
public sealed record GetIntercompanyLookupsQuery : IRequest<IntercompanyLookupsDto>;
