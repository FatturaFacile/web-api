// <copyright file="CreateMembershipCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Validates <see cref="CreateMembershipCommand"/>.</summary>
public sealed class CreateMembershipCommandValidator : AbstractValidator<CreateMembershipCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateMembershipCommandValidator"/> class.</summary>
    public CreateMembershipCommandValidator()
    {
        _ = RuleFor(x => x.Fields.MemberId).Must(value => AssociationInput.Id(value) is not null).WithMessage("A person is required.").OverridePropertyName("member_id");
        _ = RuleFor(x => x.Fields.YearId).Must(value => AssociationInput.Id(value) is not null).WithMessage("A year is required.").OverridePropertyName("year_id");
        _ = RuleFor(x => x.Fields.MembershipTypeId).Must(value => AssociationInput.Id(value) is not null).WithMessage("A membership type is required.").OverridePropertyName("membership_type_id");
    }
}
