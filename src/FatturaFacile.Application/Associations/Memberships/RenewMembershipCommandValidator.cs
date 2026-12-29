// <copyright file="RenewMembershipCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Validates <see cref="RenewMembershipCommand"/>.</summary>
public sealed class RenewMembershipCommandValidator : AbstractValidator<RenewMembershipCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RenewMembershipCommandValidator"/> class.</summary>
    public RenewMembershipCommandValidator()
    {
        _ = RuleFor(x => x.Fields.YearId).Must(value => AssociationInput.Id(value) is not null).WithMessage("A year is required.").OverridePropertyName("year_id");
        _ = RuleFor(x => x.Fields.MembershipTypeId)
            .Must(value => AssociationInput.Id(value) is not null)
            .WithMessage("The selected value does not exist.")
            .When(x => !string.IsNullOrWhiteSpace(x.Fields.MembershipTypeId))
            .OverridePropertyName("membership_type_id");
    }
}
