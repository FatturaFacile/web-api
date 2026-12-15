// <copyright file="CreateFinancingBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Validates <see cref="CreateFinancingBatchCommand"/>: a financing type, and the factor of a factoring.</summary>
public sealed class CreateFinancingBatchCommandValidator : AbstractValidator<CreateFinancingBatchCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateFinancingBatchCommandValidator"/> class.</summary>
    public CreateFinancingBatchCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new RemittanceInputValidator()).OverridePropertyName(string.Empty);
        _ = RuleFor(c => c.Input.BatchType)
            .Must(t => t.IsAnyOf(CollectionBatchTypes.InvoiceAdvance, CollectionBatchTypes.FactoringProSoluto, CollectionBatchTypes.FactoringProSolvendo))
            .WithMessage("The selected batch type is invalid.").OverridePropertyName("batch_type");
        _ = RuleFor(c => c.Input.FactorName).NotEmpty()
            .When(c => c.Input.BatchType.IsAnyOf(CollectionBatchTypes.FactoringProSoluto, CollectionBatchTypes.FactoringProSolvendo))
            .OverridePropertyName("factor_name");
    }
}
