// <copyright file="CreateOaiConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="CreateOaiConfigurationCommand"/> against the requirements of the country.</summary>
public sealed class CreateOaiConfigurationCommandValidator : AbstractValidator<CreateOaiConfigurationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOaiConfigurationCommandValidator"/> class.</summary>
    /// <param name="configurations">The configurations.</param>
    /// <param name="store">The rows of the company.</param>
    public CreateOaiConfigurationCommandValidator(IRepository<OaiCompanyConfiguration> configurations, OaiStore store)
    {
        _ = RuleFor(c => c.Body).CustomAsync(async (body, context, cancellationToken) =>
        {
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            var country = OaiText.Read(body, "country") ?? string.Empty;
            if (!OaiCountries.Configurable.Contains(country, StringComparer.Ordinal))
            {
                context.AddFailure("country", "The selected country is invalid.");
                return;
            }

            rules.Text(body, "fiscal_id", "fiscal_id", 40, required: true);
            rules.Text(body, "vat_id", "vat_id", 40, required: false);
            rules.Text(body, "name", "name", 255, required: true);
            rules.Text(body, "email", "email", 255, required: true);
            var email = OaiText.Read(body, "email");
            if (email is { Length: > 0 } && (email.IndexOf('@', StringComparison.Ordinal) < 1 || email[^1] == '@'))
            {
                context.AddFailure("email", "The email field must be a valid email address.");
            }

            rules.Boolean(body, "customer_invoice");
            rules.Boolean(body, "supplier_invoice");
            rules.Boolean(body, "bind_callbacks");
            rules.Addresses(body, country, creating: true);
            rules.Callbacks(body, country);
            if (string.Equals(country, OaiCountries.Italy, StringComparison.Ordinal))
            {
                rules.Italian(body, creating: true);
            }

            var fiscalId = OaiText.Read(body, "fiscal_id");
            var company = store.CompanyId;
            if (!string.IsNullOrEmpty(fiscalId)
                && await configurations.AnyAsync(c => c.CompanyId == company && c.Country == country && c.FiscalId == fiscalId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure("fiscal_id", "The fiscal id has already been taken.");
            }
        });
    }
}
