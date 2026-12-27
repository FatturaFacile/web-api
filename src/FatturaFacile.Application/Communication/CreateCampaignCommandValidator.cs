// <copyright file="CreateCampaignCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="CreateCampaignCommand"/>.</summary>
public sealed class CreateCampaignCommandValidator : CampaignValidator<CreateCampaignCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCampaignCommandValidator"/> class.</summary>
    public CreateCampaignCommandValidator()
        : base(c => c.Input, partial: false)
    {
    }
}
