// <copyright file="UpdateOmniTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="UpdateOmniTemplateCommand"/>.</summary>
public sealed class UpdateOmniTemplateCommandValidator : OmniTemplateValidator<UpdateOmniTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOmniTemplateCommandValidator"/> class.</summary>
    public UpdateOmniTemplateCommandValidator()
        : base(c => c.Input)
    {
    }
}
