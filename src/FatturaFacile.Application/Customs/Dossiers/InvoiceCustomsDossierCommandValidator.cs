// <copyright file="InvoiceCustomsDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Validates <see cref="InvoiceCustomsDossierCommand"/>.</summary>
public sealed class InvoiceCustomsDossierCommandValidator : AbstractValidator<InvoiceCustomsDossierCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InvoiceCustomsDossierCommandValidator"/> class.</summary>
    public InvoiceCustomsDossierCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Date.Value is null)
            {
                CustomsChecks.Required(context, "date");
            }
        });
    }
}
