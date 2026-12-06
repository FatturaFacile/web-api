// <copyright file="SaveDeclarationOfIntentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Validates <see cref="SaveDeclarationOfIntentCommand"/> with the rules of Laravel "SaveDeclarationOfIntentRequest".
/// </summary>
public sealed partial class SaveDeclarationOfIntentCommandValidator : AbstractValidator<SaveDeclarationOfIntentCommand>
{
    private readonly IRepository<DeclarationOfIntent> _declarations;
    private readonly IRepository<Contact> _contacts;
    private readonly ITenantProvider _tenants;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveDeclarationOfIntentCommandValidator"/> class.
    /// </summary>
    /// <param name="declarations">The declaration repository.</param>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    public SaveDeclarationOfIntentCommandValidator(
        IRepository<DeclarationOfIntent> declarations,
        IRepository<Contact> contacts,
        ITenantProvider tenants)
    {
        _declarations = declarations;
        _contacts = contacts;
        _tenants = tenants;

        _ = RuleFor(c => c.ContactId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The contact id field is required.")
            .MustAsync(async (contact, cancellationToken) => await _contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected contact id is invalid.")
            .OverridePropertyName("contact_id");

        _ = When(c => c.Direction.IsFilled(), () =>
            RuleFor(c => c.Direction.Value)
                .Must(DeclarationDirections.IsValid)
                .WithMessage("The selected direction is invalid.")
                .OverridePropertyName("direction"));

        _ = RuleFor(c => c.ProtocolNumber.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The protocol number field is required.")
            .Must(value => ProtocolPattern.IsMatch(value!))
            .WithMessage("The protocol number field format is invalid.")
            .MustAsync(IsProtocolAvailableAsync)
            .WithMessage("The protocol number has already been taken.")
            .OverridePropertyName("protocol_number");

        _ = RuleFor(c => c.ReceiptDate.Value)
            .NotNull()
            .WithMessage("The receipt date field is required.")
            .OverridePropertyName("receipt_date");

        _ = RuleFor(c => c.Year.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The year field is required.")
            .InclusiveBetween(DeclarationOfIntent.MinYear, DeclarationOfIntent.MaxYear)
            .WithMessage("The year field must be between 2000 and 2100.")
            .OverridePropertyName("year");

        _ = RuleFor(c => c.PlafondAmount.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The plafond amount field is required.")
            .GreaterThan(0m)
            .WithMessage("The plafond amount field must be greater than 0.")
            .Must(value => decimal.Round(value!.Value, 2, MidpointRounding.AwayFromZero) == value)
            .WithMessage("The plafond amount field must have 0-2 decimal places.")
            .OverridePropertyName("plafond_amount");

        _ = RuleFor(c => c.ValidFrom.Value)
            .NotNull()
            .WithMessage("The valid from field is required.")
            .OverridePropertyName("valid_from");

        _ = RuleFor(c => c.ValidTo.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The valid to field is required.")
            .Must((command, validTo) => command.ValidFrom.Value is not { } validFrom || validTo >= validFrom)
            .WithMessage("The valid to field must be a date after or equal to valid from.")
            .OverridePropertyName("valid_to");

        _ = When(c => c.Notes.Value is not null, () =>
            RuleFor(c => c.Notes.Value)
                .MaximumLength(DeclarationOfIntent.NotesMaxLength)
                .WithMessage("The notes field must not be greater than 2000 characters.")
                .OverridePropertyName("notes"));
    }

    [GeneratedRegex("^[0-9]{17}[-/][0-9]{6}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex ProtocolPattern { get; }

    private async Task<bool> IsProtocolAvailableAsync(SaveDeclarationOfIntentCommand command, string? protocol, CancellationToken cancellationToken)
    {
        var tenant = _tenants.TenantId;
        var direction = command.Direction.IsFilled() ? command.Direction.Value : DeclarationDirections.Received;
        var ignore = command.Id;
        return !await _declarations
            .AnyAsync(d => d.TenantId == tenant && d.Direction == direction && d.ProtocolNumber == protocol && d.Id != ignore, cancellationToken)
            .ConfigureAwait(false);
    }
}
