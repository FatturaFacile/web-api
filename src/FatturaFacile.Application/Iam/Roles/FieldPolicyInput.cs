// <copyright file="FieldPolicyInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>One field policy to save.</summary>
/// <param name="Resource">The resource.</param>
/// <param name="Field">The field.</param>
/// <param name="Visibility">The visibility.</param>
/// <param name="Kind">The kind, "amount" when omitted.</param>
public sealed record FieldPolicyInput(string? Resource, string? Field, string? Visibility, string? Kind);
