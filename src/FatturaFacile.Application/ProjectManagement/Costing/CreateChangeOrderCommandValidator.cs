// <copyright file="CreateChangeOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Validates <see cref="CreateChangeOrderCommand"/>.</summary>
public sealed class CreateChangeOrderCommandValidator : AbstractValidator<CreateChangeOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChangeOrderCommandValidator"/> class.</summary>
    public CreateChangeOrderCommandValidator()
    {
        this.Check((command, failures) => CostingRules.ChangeOrder(failures, command));
    }
}
