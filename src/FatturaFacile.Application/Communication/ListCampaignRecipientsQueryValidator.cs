// <copyright file="ListCampaignRecipientsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ListCampaignRecipientsQuery"/>.</summary>
public sealed class ListCampaignRecipientsQueryValidator : AbstractValidator<ListCampaignRecipientsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCampaignRecipientsQueryValidator"/> class.</summary>
    public ListCampaignRecipientsQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => string.IsNullOrEmpty(v) || CampaignRecipientStatuses.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("status").WithMessage("Unsupported status.");
    }
}
