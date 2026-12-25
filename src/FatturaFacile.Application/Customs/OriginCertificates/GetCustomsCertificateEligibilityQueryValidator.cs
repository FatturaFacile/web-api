// <copyright file="GetCustomsCertificateEligibilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Validates <see cref="GetCustomsCertificateEligibilityQuery"/>.</summary>
public sealed class GetCustomsCertificateEligibilityQueryValidator : AbstractValidator<GetCustomsCertificateEligibilityQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCustomsCertificateEligibilityQueryValidator"/> class.</summary>
    public GetCustomsCertificateEligibilityQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.InvoiceId is null)
            {
                CustomsChecks.Required(context, "invoice_id");
            }
        });
    }
}
