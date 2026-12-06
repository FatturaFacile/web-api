// <copyright file="PreviewInvitationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// Validates <see cref="PreviewInvitationQuery"/>.
/// </summary>
public sealed class PreviewInvitationQueryValidator : AbstractValidator<PreviewInvitationQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewInvitationQueryValidator"/> class.
    /// </summary>
    public PreviewInvitationQueryValidator()
    {
        _ = RuleFor(r => r.Token).NotEmpty().MaximumLength(255).OverridePropertyName("token");
    }
}
