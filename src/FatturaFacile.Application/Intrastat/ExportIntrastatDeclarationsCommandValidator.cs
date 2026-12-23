// <copyright file="ExportIntrastatDeclarationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Validates <see cref="ExportIntrastatDeclarationsCommand"/>.</summary>
public sealed class ExportIntrastatDeclarationsCommandValidator : AbstractValidator<ExportIntrastatDeclarationsCommand>
{
    /// <summary>The most declarations one file can hold.</summary>
    public const int MaxDeclarations = 1000;

    /// <summary>Initializes a new instance of the <see cref="ExportIntrastatDeclarationsCommandValidator"/> class.</summary>
    public ExportIntrastatDeclarationsCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(ExportIntrastatDeclarationsCommand command, ValidationContext<ExportIntrastatDeclarationsCommand> context)
    {
        CheckIds(context, command.DeclarationIds);
        IntrastatFileRequestChecks.Check(context, command.File, "channel");
    }

    private static void CheckIds(ValidationContext<ExportIntrastatDeclarationsCommand> context, Optional<IReadOnlyList<string>?> ids)
    {
        if (!ids.HasValue || ids.Value is not { } list)
        {
            context.AddFailure("declaration_ids", "The declaration ids field is required.");
            return;
        }

        if (list.Count == 0)
        {
            context.AddFailure("declaration_ids", "The declaration ids field must have at least 1 items.");
        }
        else if (list.Count > MaxDeclarations)
        {
            context.AddFailure("declaration_ids", string.Create(CultureInfo.InvariantCulture, $"The declaration ids field must not have more than {MaxDeclarations} items."));
        }

        var seen = new HashSet<Guid>();
        for (var index = 0; index < list.Count; index++)
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"declaration_ids.{index}");
            if (!Guid.TryParse(list[index], out var id))
            {
                context.AddFailure(field, $"The {field} field must be a valid UUID.");
            }
            else if (!seen.Add(id))
            {
                context.AddFailure(field, $"The {field} field has a duplicate value.");
            }
        }
    }
}
