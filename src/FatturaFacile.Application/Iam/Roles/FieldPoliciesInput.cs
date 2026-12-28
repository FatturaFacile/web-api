// <copyright file="FieldPoliciesInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The body of the field policies.</summary>
/// <param name="Policies">The policies that replace the current ones.</param>
public sealed record FieldPoliciesInput(IReadOnlyList<FieldPolicyInput>? Policies);
