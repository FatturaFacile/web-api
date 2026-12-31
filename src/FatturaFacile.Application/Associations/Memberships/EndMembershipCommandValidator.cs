// <copyright file="EndMembershipCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Validates <see cref="EndMembershipCommand"/>.</summary>
public sealed class EndMembershipCommandValidator : AbstractValidator<EndMembershipCommand>
{
    /// <summary>Initializes a new instance of the <see cref="EndMembershipCommandValidator"/> class.</summary>
    public EndMembershipCommandValidator()
    {
        _ = RuleFor(x => x.Reason).MaximumLength(500).OverridePropertyName("reason");
    }
}
