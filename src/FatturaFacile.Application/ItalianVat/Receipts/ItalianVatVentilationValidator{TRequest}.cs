// <copyright file="ItalianVatVentilationValidator{TRequest}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ItalianVat.Registers;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// The rules of a ventilation body.
/// </summary>
/// <typeparam name="TRequest">The request.</typeparam>
public abstract class ItalianVatVentilationValidator<TRequest> : AbstractValidator<TRequest>
    where TRequest : IItalianVatVentilationRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatVentilationValidator{TRequest}"/> class.
    /// </summary>
    protected ItalianVatVentilationValidator()
    {
        _ = RuleFor(r => r.EntryDate).NotNull().WithMessage("The entry date field is required.").OverridePropertyName("entry_date");
        _ = RuleFor(r => r.GrossTakings)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The gross takings field is required.")
            .GreaterThan(0m).WithMessage("The gross takings field must be greater than 0.")
            .LessThanOrEqualTo(RecordItalianVatEntryCommandValidator.MaxAmount).WithMessage("The gross takings field is too large.")
            .OverridePropertyName("gross_takings");
        _ = RuleFor(r => r.PurchaseBasis).Custom((basis, context) =>
        {
            if (basis is null || basis.Count == 0)
            {
                context.AddFailure("purchase_basis", "The purchase basis field is required.");
                return;
            }

            for (var index = 0; index < basis.Count; index++)
            {
                var item = basis[index];
                var prefix = string.Create(CultureInfo.InvariantCulture, $"purchase_basis.{index}.");
                if (item.Rate is not (>= 0m and <= 100m))
                {
                    context.AddFailure(prefix + "rate", "The rate field is required and must be between 0 and 100.");
                }

                if (item.Amount is not (>= 0m and <= RecordItalianVatEntryCommandValidator.MaxAmount))
                {
                    context.AddFailure(prefix + "amount", "The amount field is required and must be at least 0.");
                }

                if (item.Nature is { Length: > 6 })
                {
                    context.AddFailure(prefix + "nature", "The nature field must not be greater than 6 characters.");
                }
            }
        });
    }
}
