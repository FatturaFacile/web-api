// <copyright file="CreateChildcareGroupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Creates a group.</summary>
/// <param name="Name">The name.</param>
/// <param name="Capacity">The capacity.</param>
public sealed record CreateChildcareGroupCommand(string? Name, int? Capacity) : IRequest<ChildcareGroupDto>;
