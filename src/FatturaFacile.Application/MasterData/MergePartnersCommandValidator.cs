// <copyright file="MergePartnersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MasterData;

/// <summary>Validates <see cref="MergePartnersCommand"/>.</summary>
public sealed class MergePartnersCommandValidator : AbstractValidator<MergePartnersCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MergePartnersCommandValidator"/> class.</summary>
    public MergePartnersCommandValidator()
    {
        _ = RuleFor(c => c.SurvivorPartnerId).NotNull().When(c => c.AbsorbedPartnerIds is not null).OverridePropertyName("survivor_partner_id");
        _ = RuleFor(c => c)
            .Must(c => c.AllPartnerIds() is var ids && ids.Count is >= 2 and <= 6 && new HashSet<Guid>(ids).Count == ids.Count)
            .OverridePropertyName("partner_ids")
            .WithMessage("Between 2 and 6 distinct partners are required.");
    }
}
