// <copyright file="SaveCausalMappingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="SaveCausalMappingsCommand"/>.</summary>
public sealed class SaveCausalMappingsCommandValidator : AbstractValidator<SaveCausalMappingsCommand>
{
    private const int ExternalCodeLength = 24;

    /// <summary>Initializes a new instance of the <see cref="SaveCausalMappingsCommandValidator"/> class.</summary>
    public SaveCausalMappingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            ItalianPayrollRules.RequiredIn(context, command.ConsultantFormat, "consultant_format", ItalianPayrollConsultantFormats.All);
            if (!ItalianPayrollRules.RequiredList(context, command.Mappings, "mappings"))
            {
                return;
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < command.Mappings!.Count; index++)
            {
                var item = command.Mappings[index];
                var causalKey = ItalianPayrollRules.ItemKey("mappings", index, "causal_code");
                ItalianPayrollRules.RequiredIn(context, item.CausalCode, causalKey, ItalianPayrollCausalCodes.All);
                if (!string.IsNullOrEmpty(item.CausalCode) && !seen.Add(item.CausalCode))
                {
                    context.AddFailure(causalKey, $"The {ItalianPayrollRules.Label(causalKey)} field has a duplicate value.");
                }

                var externalKey = ItalianPayrollRules.ItemKey("mappings", index, "external_code");
                if (string.IsNullOrEmpty(item.ExternalCode))
                {
                    context.AddFailure(externalKey, $"The {ItalianPayrollRules.Label(externalKey)} field is required.");
                }
                else if (item.ExternalCode.Length > ExternalCodeLength)
                {
                    context.AddFailure(externalKey, $"The {ItalianPayrollRules.Label(externalKey)} field must not be greater than 24 characters.");
                }
            }
        });
    }
}
