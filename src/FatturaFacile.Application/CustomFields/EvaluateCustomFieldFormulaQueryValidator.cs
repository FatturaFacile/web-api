// <copyright file="EvaluateCustomFieldFormulaQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields.Formula;
using FatturaFacile.Domain.CustomFields;
using FluentValidation;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Validates <see cref="EvaluateCustomFieldFormulaQuery"/>.</summary>
public sealed class EvaluateCustomFieldFormulaQueryValidator : CustomFieldValidator<EvaluateCustomFieldFormulaQuery>
{
    /// <summary>Initializes a new instance of the <see cref="EvaluateCustomFieldFormulaQueryValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public EvaluateCustomFieldFormulaQueryValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("entity_type", c => c.EntityType switch
        {
            null => "required",
            var entity => CustomFieldEntities.IsKnown(entity) ? null : "in",
        });
        Check("expression", c => RequiredText(c.Expression, FormulaParser.MaxLength));
        Check("context", c => CustomFieldJson.IsObjectOrEmpty(c.Context) ? null : "array");
        _ = RuleFor(c => c.Expression).CustomAsync(async (expression, context, cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(expression) || expression.Length > FormulaParser.MaxLength)
            {
                return;
            }

            try
            {
                _ = FormulaParser.Parse(expression);
            }
            catch (FormulaException exception)
            {
                var problem = new CustomFieldProblem("expression", "formula_" + exception.Reason);
                context.AddFailure(problem.Field, await texts.ErrorAsync(problem, cancellationToken).ConfigureAwait(false));
            }
        });
    }
}
