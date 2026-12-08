// <copyright file="GenerateQrBillCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Banking;
using FluentValidation;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Validates the fields of <see cref="GenerateQrBillCommand"/>; the rules between fields are checked by <see cref="QrBillRules"/>.
/// </summary>
public sealed partial class GenerateQrBillCommandValidator : AbstractValidator<GenerateQrBillCommand>
{
    private static readonly string[] Currencies = ["CHF", "EUR"];
    private static readonly string[] ReferenceTypes = [QrBillReferenceTypes.QrReference, QrBillReferenceTypes.CreditorReference, QrBillReferenceTypes.None];
    private static readonly string[] Languages = ["it", "de", "fr", "en"];
    private static readonly string[] Formats = ["pdf", "json"];

    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateQrBillCommandValidator"/> class.
    /// </summary>
    public GenerateQrBillCommandValidator()
    {
        Required(c => c.Iban, "iban", "iban");
        Maximum(c => c.Iban, 34, "iban", "iban");
        Required(c => c.Currency, "currency", "currency");
        OneOf(c => c.Currency, Currencies, "currency", "currency");
        _ = RuleFor(c => c.Amount)
            .Must(amount => amount is null || DecimalAmount.IsMatch(amount))
            .WithMessage("The amount field format is invalid.")
            .OverridePropertyName("amount");
        Required(c => c.ReferenceType, "reference_type", "reference type");
        OneOf(c => c.ReferenceType, ReferenceTypes, "reference_type", "reference type");
        Maximum(c => c.Reference, 40, "reference", "reference");
        Maximum(c => c.Message, 140, "message", "message");
        Maximum(c => c.BillInformation, 140, "bill_information", "bill information");
        OneOf(c => c.Language, Languages, "language", "language");
        OneOf(c => c.Format, Formats, "format", "format");
        _ = RuleFor(c => c.Creditor).NotNull().WithMessage("The creditor field is required.").OverridePropertyName("creditor");
        _ = When(c => c.Creditor is not null, () => Party(c => c.Creditor!, "creditor"));
        _ = When(c => c.Debtor is not null, () => Party(c => c.Debtor!, "debtor"));
    }

    [GeneratedRegex(@"^[0-9]{1,9}(\.[0-9]{1,2})?\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DecimalAmount { get; }

    private static string TooLong(string label, int length) =>
        string.Create(CultureInfo.InvariantCulture, $"The {label} field must not be greater than {length} characters.");

    private void Required(Expression<Func<GenerateQrBillCommand, string?>> field, string name, string label) =>
        _ = RuleFor(field).NotEmpty().WithMessage($"The {label} field is required.").OverridePropertyName(name);

    private void Maximum(Expression<Func<GenerateQrBillCommand, string?>> field, int length, string name, string label) =>
        _ = RuleFor(field)
            .MaximumLength(length)
            .WithMessage(TooLong(label, length))
            .OverridePropertyName(name);

    private void OneOf(Expression<Func<GenerateQrBillCommand, string?>> field, string[] accepted, string name, string label) =>
        _ = RuleFor(field)
            .Must(value => string.IsNullOrEmpty(value) || accepted.Contains(value, StringComparer.Ordinal))
            .WithMessage($"The selected {label} is invalid.")
            .OverridePropertyName(name);

    private void Party(Func<GenerateQrBillCommand, QrBillParty> read, string prefix)
    {
        PartyField(c => read(c).Name, 70, required: true, prefix + ".name");
        PartyField(c => read(c).Street, 70, required: false, prefix + ".street");
        PartyField(c => read(c).BuildingNumber, 16, required: false, prefix + ".building_number");
        PartyField(c => read(c).PostalCode, 16, required: true, prefix + ".postal_code");
        PartyField(c => read(c).Town, 35, required: true, prefix + ".town");
        PartyField(c => read(c).Country, 2, required: true, prefix + ".country");
        _ = RuleFor(c => read(c).Country)
            .Must(country => string.IsNullOrEmpty(country) || country.Length == 2)
            .WithMessage($"The {prefix}.country field must be 2 characters.")
            .OverridePropertyName(prefix + ".country");
    }

    private void PartyField(Expression<Func<GenerateQrBillCommand, string?>> field, int length, bool required, string name)
    {
        if (required)
        {
            _ = RuleFor(field).NotEmpty().WithMessage($"The {name} field is required.").OverridePropertyName(name);
        }

        _ = RuleFor(field)
            .MaximumLength(length)
            .WithMessage(TooLong(name, length))
            .OverridePropertyName(name);
    }
}
