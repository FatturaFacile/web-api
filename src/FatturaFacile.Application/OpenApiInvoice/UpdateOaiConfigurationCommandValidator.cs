// <copyright file="UpdateOaiConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="UpdateOaiConfigurationCommand"/> against the requirements of the country.</summary>
public sealed class UpdateOaiConfigurationCommandValidator : AbstractValidator<UpdateOaiConfigurationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOaiConfigurationCommandValidator"/> class.</summary>
    /// <param name="configurations">The configurations.</param>
    /// <param name="store">The rows of the company.</param>
    public UpdateOaiConfigurationCommandValidator(IRepository<OaiCompanyConfiguration> configurations, OaiStore store)
    {
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var company = store.CompanyId;
            var rows = await configurations.ListAsync(c => c.Id == command.Id && c.CompanyId == company, cancellationToken).ConfigureAwait(false);
            if (rows.Count == 0)
            {
                // The handler answers 404.
                return;
            }

            var country = rows[0].Country;
            var body = command.Body;
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            rules.Boolean(body, "customer_invoice");
            rules.Boolean(body, "supplier_invoice");
            rules.Addresses(body, country, creating: false);
            rules.Callbacks(body, country);
            if (string.Equals(country, OaiCountries.Italy, StringComparison.Ordinal))
            {
                rules.Italian(body, creating: false);
            }
        });
    }
}
