// <copyright file="ListJournalQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;
using FluentValidation;

namespace FatturaFacile.Application.Siem;

/// <summary>Validates <see cref="ListJournalQuery"/>.</summary>
public sealed class ListJournalQueryValidator : AbstractValidator<ListJournalQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListJournalQueryValidator"/> class.</summary>
    public ListJournalQueryValidator()
    {
        this.RangeRules(r => r.From, r => r.To);
        this.PagingRules(r => r.Paging);
        _ = RuleFor(r => r.EntityType).MaximumLength(120).OverridePropertyName("entity_type");
        _ = RuleFor(r => r.ActorUserId).Identifier().OverridePropertyName("actor_user_id");
        _ = RuleFor(r => r.Action).OneOf(DataAccessActions.All).OverridePropertyName("action");
    }
}
