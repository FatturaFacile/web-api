// <copyright file="CreateRoutingPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Validates <see cref="CreateRoutingPolicyCommand"/>.
/// </summary>
public sealed class CreateRoutingPolicyCommandValidator : RoutingPolicyFieldsValidator<CreateRoutingPolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRoutingPolicyCommandValidator"/> class.</summary>
    public CreateRoutingPolicyCommandValidator()
        : base(isCreate: true)
    {
    }
}
