// <copyright file="UpdateRoutingPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Validates <see cref="UpdateRoutingPolicyCommand"/>.
/// </summary>
public sealed class UpdateRoutingPolicyCommandValidator : RoutingPolicyFieldsValidator<UpdateRoutingPolicyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRoutingPolicyCommandValidator"/> class.</summary>
    public UpdateRoutingPolicyCommandValidator()
        : base(isCreate: false)
    {
    }
}
