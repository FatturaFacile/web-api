// <copyright file="CreateSalesTeamCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Validates <see cref="CreateSalesTeamCommand"/> with the rules of Laravel "SaveSalesTeamRequest": the name is required, and
/// every listed representative must be the identifier of a representative of the tenant.
/// </summary>
public sealed class CreateSalesTeamCommandValidator : AbstractValidator<CreateSalesTeamCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSalesTeamCommandValidator"/> class.
    /// </summary>
    /// <param name="representatives">The sales representatives of the tenant.</param>
    public CreateSalesTeamCommandValidator(IRepository<SalesRepresentative> representatives)
    {
        ArgumentNullException.ThrowIfNull(representatives);
        _ = RuleFor(c => c.Name.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The name field is required.")
            .MaximumLength(SalesTeam.NameMaxLength)
            .WithMessage("The name field must not be greater than 120 characters.")
            .OverridePropertyName("name");

        _ = RuleFor(c => c.SalesRepresentativeIds.Value)
            .CustomAsync(async (ids, context, cancellationToken) =>
            {
                for (var index = 0; index < (ids?.Count ?? 0); index++)
                {
                    var key = "sales_representative_ids." + index.ToString(CultureInfo.InvariantCulture);
                    if (!Guid.TryParse(ids![index], out var id))
                    {
                        context.AddFailure(key, "The sales_representative_ids." + index.ToString(CultureInfo.InvariantCulture) + " field must be a valid UUID.");
                    }
                    else if (!await representatives.AnyAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false))
                    {
                        context.AddFailure(key, "The selected sales_representative_ids." + index.ToString(CultureInfo.InvariantCulture) + " is invalid.");
                    }
                }
            });
    }
}
