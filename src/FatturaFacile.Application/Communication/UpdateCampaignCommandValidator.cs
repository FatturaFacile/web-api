// <copyright file="UpdateCampaignCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="UpdateCampaignCommand"/>.</summary>
public sealed class UpdateCampaignCommandValidator : CampaignValidator<UpdateCampaignCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCampaignCommandValidator"/> class.</summary>
    public UpdateCampaignCommandValidator()
        : base(c => c.Input, partial: true)
    {
    }
}
