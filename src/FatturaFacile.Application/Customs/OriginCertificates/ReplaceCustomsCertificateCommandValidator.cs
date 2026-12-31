// <copyright file="ReplaceCustomsCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Validates <see cref="ReplaceCustomsCertificateCommand"/>.</summary>
public sealed class ReplaceCustomsCertificateCommandValidator : AbstractValidator<ReplaceCustomsCertificateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReplaceCustomsCertificateCommandValidator"/> class.</summary>
    public ReplaceCustomsCertificateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reason.Value))
            {
                CustomsChecks.Required(context, "reason");
            }

            CustomsChecks.Text(context, "reason", command.Reason, 2000);
            CustomsChecks.Text(context, "issuing_authority", command.IssuingAuthority, 160, notNull: true);
            CustomsChecks.Text(context, "issuing_place", command.IssuingPlace, 120);
            CustomsChecks.Text(context, "transport_details", command.TransportDetails, 2000);
            CustomsChecks.Text(context, "remarks", command.Remarks, 2000);
        });
    }
}
