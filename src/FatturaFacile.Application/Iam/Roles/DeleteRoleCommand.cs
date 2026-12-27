// <copyright file="DeleteRoleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Deletes an unassigned custom role.</summary>
/// <param name="Id">The role.</param>
public sealed record DeleteRoleCommand(Guid Id) : IRequest<bool>;
