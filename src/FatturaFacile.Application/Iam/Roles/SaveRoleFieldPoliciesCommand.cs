// <copyright file="SaveRoleFieldPoliciesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Replaces the field policies of a custom role.</summary>
/// <param name="Id">The role.</param>
/// <param name="Input">The body.</param>
public sealed record SaveRoleFieldPoliciesCommand(Guid Id, FieldPoliciesInput Input) : IRequest<bool>;
