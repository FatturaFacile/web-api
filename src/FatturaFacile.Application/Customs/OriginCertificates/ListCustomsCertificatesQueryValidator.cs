// <copyright file="ListCustomsCertificatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Validates <see cref="ListCustomsCertificatesQuery"/>.</summary>
public sealed class ListCustomsCertificatesQueryValidator : AbstractValidator<ListCustomsCertificatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCustomsCertificatesQueryValidator"/> class.</summary>
    public ListCustomsCertificatesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Status is not null)
            {
                CustomsChecks.OneOf(context, "status", new Optional<string?>(query.Status), CustomsOriginCertificateStatuses.All);
            }

            if (query.CertificateType is not null)
            {
                CustomsChecks.OneOf(context, "certificate_type", new Optional<string?>(query.CertificateType), CustomsOriginCertificateTypes.All);
            }

            CustomsChecks.Text(context, "search", new Optional<string?>(query.Search), 100);
        });
    }
}
