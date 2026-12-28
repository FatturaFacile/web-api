// <copyright file="GetGovControlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Gets a control with its risks.</summary>
/// <param name="Id">The record.</param>
public sealed record GetGovControlQuery(Guid Id) : IRequest<GovControlDto>;
