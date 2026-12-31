// <copyright file="CampaignValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>The rules shared by creating and updating a campaign.</summary>
/// <typeparam name="T">The command.</typeparam>
public abstract class CampaignValidator<T> : AbstractValidator<T>
{
    private const int MaxNameLength = 160;

    private const int MaxSubjectLength = 255;

    private const int MaxBodyLength = 50_000;

    /// <summary>Initializes a new instance of the <see cref="CampaignValidator{T}"/> class.</summary>
    /// <param name="input">Gets the members of the command.</param>
    /// <param name="partial">Whether members that were not sent are accepted.</param>
    protected CampaignValidator(Func<T, CampaignInput> input, bool partial)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ = RuleFor(c => input(c).Name).Must(v => !string.IsNullOrWhiteSpace(v) && v.Length <= MaxNameLength)
            .When(c => !partial || input(c).HasName).OverridePropertyName("name").WithMessage("Enter a name of at most 160 characters.");
        _ = RuleFor(c => input(c).Channel).Must(v => CommunicationChannelCodes.All.Contains(v, StringComparer.Ordinal))
            .When(c => !partial || input(c).HasChannel).OverridePropertyName("channel").WithMessage("Unsupported channel.");
        _ = RuleFor(c => input(c).Purpose).Must(v => CampaignPurposes.All.Contains(v, StringComparer.Ordinal))
            .When(c => input(c).HasPurpose).OverridePropertyName("purpose").WithMessage("Unsupported purpose.");
        _ = RuleFor(c => input(c).Subject).MaximumLength(MaxSubjectLength).OverridePropertyName("subject").WithMessage("The subject is too long.");
        _ = RuleFor(c => input(c).Body).Must(v => !string.IsNullOrWhiteSpace(v) && v.Length <= MaxBodyLength)
            .When(c => !partial || input(c).HasBody).OverridePropertyName("body").WithMessage("Enter a text of at most 50000 characters.");
    }
}
