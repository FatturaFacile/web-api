// <copyright file="GetOwnTrainingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Reads the own training records and certifications.</summary>
public sealed record GetOwnTrainingQuery : IRequest<OwnTrainingDto>;
