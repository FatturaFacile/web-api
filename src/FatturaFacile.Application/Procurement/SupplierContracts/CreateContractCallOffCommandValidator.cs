// <copyright file="CreateContractCallOffCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Validates a call-off request (Laravel "StoreCallOffRequest").
/// </summary>
public sealed class CreateContractCallOffCommandValidator : AbstractValidator<CreateContractCallOffCommand>
{
    /// <summary>
    /// The longest notes of a call-off.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateContractCallOffCommandValidator"/> class.
    /// </summary>
    public CreateContractCallOffCommandValidator()
    {
        _ = RuleFor(c => c.Input.ExpectedDeliveryDate.Value)
            .NotNull()
            .WithMessage("The expected delivery date field is required.")
            .OverridePropertyName("expected_delivery_date");
        _ = RuleFor(c => c.Input.Notes.Value)
            .MaximumLength(NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
        _ = RuleFor(c => c.Input.Lines.Value)
            .NotNull()
            .WithMessage("The lines field is required.")
            .OverridePropertyName("lines");
        _ = RuleFor(c => c.Input.Lines.Value)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(c => c.Input.Lines.Value is not null)
            .OverridePropertyName("lines");
        _ = When(c => c.Input.Lines.Value is { Count: > 0 }, () =>
            RuleFor(c => c.Input.Lines.Value).Custom((lines, context) => ValidateLines(lines!, context)));
    }

    private static string Label(string key) => key.Replace('_', ' ');

    private static void ValidateLines(IReadOnlyList<ContractCallOffLineInput> lines, ValidationContext<CreateContractCallOffCommand> context)
    {
        for (var index = 0; index < lines.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
            var line = lines[index];
            if (line.SupplierContractLineId is null)
            {
                context.AddFailure(key + ".supplier_contract_line_id", $"The {Label(key + ".supplier_contract_line_id")} field is required.");
            }

            if (line.QuantityOrdered is not { } quantity)
            {
                context.AddFailure(key + ".quantity_ordered", $"The {Label(key + ".quantity_ordered")} field is required.");
            }
            else if (quantity <= 0m)
            {
                context.AddFailure(key + ".quantity_ordered", $"The {Label(key + ".quantity_ordered")} field must be greater than 0.");
            }
            else if (!ProcurementInputs.HasAtMostDecimals(quantity, SupplierContractLine.Scale))
            {
                context.AddFailure(key + ".quantity_ordered", $"The {Label(key + ".quantity_ordered")} field must have 0-4 decimal places.");
            }
        }
    }
}
