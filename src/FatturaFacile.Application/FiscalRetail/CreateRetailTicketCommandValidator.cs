// <copyright file="CreateRetailTicketCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of <see cref="CreateRetailTicketCommand"/>.</summary>
public sealed class CreateRetailTicketCommandValidator : AbstractValidator<CreateRetailTicketCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRetailTicketCommandValidator"/> class.</summary>
    public CreateRetailTicketCommandValidator()
    {
        Include(new RetailSaleInputValidator());
    }
}
