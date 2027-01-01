// <copyright file="InviteConsortiumMemberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The invite consortium member command validator.</summary>
public sealed class InviteConsortiumMemberCommandValidator : AbstractValidator<InviteConsortiumMemberCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InviteConsortiumMemberCommandValidator"/> class.</summary>
    public InviteConsortiumMemberCommandValidator()
    {
        _ = RuleFor(c => c.MemberTenantId).NotEmpty();
        _ = RuleFor(c => c.SharePct).InclusiveBetween(0m, 100m);
    }
}
