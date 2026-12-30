// <copyright file="UpdateOaiAnnuaireCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="UpdateOaiAnnuaireCommand"/>.</summary>
public sealed class UpdateOaiAnnuaireCommandValidator : AbstractValidator<UpdateOaiAnnuaireCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOaiAnnuaireCommandValidator"/> class.</summary>
    public UpdateOaiAnnuaireCommandValidator()
    {
        _ = RuleFor(c => c.Body).Custom((body, context) =>
        {
            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            rules.Text(body, "proof_of_authority", "proof_of_authority", 15_000_000, required: true);
            rules.Text(body, "place", "place", 120, required: false);
            if (body["start_date"] is not null
                && !DateOnly.TryParseExact(OaiText.Read(body, "start_date"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                context.AddFailure("start_date", "The start_date field must be a date in the format yyyy-MM-dd.");
            }

            if (Group(body, "company", required: true, context) is { } company)
            {
                rules.Text(company, "name", "company.name", 255, required: true);
                rules.Text(company, "legal_form", "company.legal_form", 120, required: true);
                rules.Text(company, "registered_address", "company.registered_address", 500, required: true);
            }

            if (Group(body, "signatory", required: true, context) is { } signatory)
            {
                rules.Text(signatory, "name", "signatory.name", 120, required: true);
                rules.Text(signatory, "surname", "signatory.surname", 120, required: true);
                rules.Text(signatory, "title", "signatory.title", 120, required: true);
                rules.Text(signatory, "email", "signatory.email", 255, required: true);
                var email = OaiText.Read(signatory, "email");
                if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@', StringComparison.Ordinal))
                {
                    context.AddFailure("signatory.email", "The signatory.email field must be a valid email address.");
                }
            }

            if (Group(body, "previous_platform", required: false, context) is { } previous)
            {
                rules.Text(previous, "name", "previous_platform.name", 120, required: true);
                rules.Text(previous, "siren", "previous_platform.siren", 20, required: true);
            }
        });
    }

    private static JsonObject? Group(JsonObject body, string name, bool required, ValidationContext<UpdateOaiAnnuaireCommand> context)
    {
        var node = body[name];
        if (node is JsonObject group)
        {
            return group;
        }

        if (node is not null || required)
        {
            context.AddFailure(name, $"The {name} field must be an object.");
        }

        return null;
    }
}
