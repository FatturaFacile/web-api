// <copyright file="SaveRoleAbacRulesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Replaces the attribute-based rules of a custom role.</summary>
/// <param name="Id">The role.</param>
/// <param name="Input">The body.</param>
public sealed record SaveRoleAbacRulesCommand(Guid Id, AbacRulesInput Input) : IRequest<bool>;
