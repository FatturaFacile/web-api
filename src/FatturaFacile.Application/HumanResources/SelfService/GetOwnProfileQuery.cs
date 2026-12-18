// <copyright file="GetOwnProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Reads the own employee record.</summary>
public sealed record GetOwnProfileQuery : IRequest<OwnProfileDto>;
