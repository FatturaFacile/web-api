// <copyright file="GetFivePerMilleCsvQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Exports the expenses of an allocation as CSV.</summary>
/// <param name="AllocationId">The allocation.</param>
public sealed record GetFivePerMilleCsvQuery(Guid AllocationId) : IRequest<AssociationFileDto>;
