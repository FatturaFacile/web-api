// <copyright file="ListCampaignsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ListCampaignsQuery"/>.</summary>
public sealed class ListCampaignsQueryValidator : AbstractValidator<ListCampaignsQuery>
{
    private const int MaxChannelLength = 20;

    /// <summary>Initializes a new instance of the <see cref="ListCampaignsQueryValidator"/> class.</summary>
    public ListCampaignsQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => string.IsNullOrEmpty(v) || CampaignStatuses.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("status").WithMessage("Unsupported status.");
        _ = RuleFor(q => q.Channel).MaximumLength(MaxChannelLength).OverridePropertyName("channel").WithMessage("Unsupported channel.");
    }
}
