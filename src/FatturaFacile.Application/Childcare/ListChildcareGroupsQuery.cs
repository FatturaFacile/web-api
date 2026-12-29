// <copyright file="ListChildcareGroupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the groups with their occupancy.</summary>
public sealed record ListChildcareGroupsQuery : IRequest<IReadOnlyList<ChildcareGroupDto>>;
