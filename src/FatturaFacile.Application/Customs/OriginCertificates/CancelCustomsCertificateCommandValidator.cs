// <copyright file="CancelCustomsCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Validates <see cref="CancelCustomsCertificateCommand"/>.</summary>
public sealed class CancelCustomsCertificateCommandValidator : AbstractValidator<CancelCustomsCertificateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelCustomsCertificateCommandValidator"/> class.</summary>
    public CancelCustomsCertificateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reason.Value))
            {
                CustomsChecks.Required(context, "reason");
            }

            CustomsChecks.Text(context, "reason", command.Reason, 2000);
        });
    }
}
