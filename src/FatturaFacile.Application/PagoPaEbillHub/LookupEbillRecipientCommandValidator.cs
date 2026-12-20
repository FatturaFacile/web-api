// <copyright file="LookupEbillRecipientCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Mail;
using FluentValidation;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Validates <see cref="LookupEbillRecipientCommand"/>.</summary>
public sealed class LookupEbillRecipientCommandValidator : AbstractValidator<LookupEbillRecipientCommand>
{
    private const int EmailMax = 190;
    private const int UidMax = 20;
    private const int AccountMax = 40;

    /// <summary>Initializes a new instance of the <see cref="LookupEbillRecipientCommandValidator"/> class.</summary>
    public LookupEbillRecipientCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.BillerProfileId is null)
            {
                context.AddFailure("biller_profile_id", "The biller profile id field is required.");
            }

            if (command.CustomerId is null && command.Email is null && command.Uid is null && command.EbillAccountId is null)
            {
                context.AddFailure("customer_id", "The customer id field is required when email / uid / ebill account id is not present.");
            }

            if (command.Email is { } email && (email.Length > EmailMax || !IsEmail(email)))
            {
                context.AddFailure("email", email.Length > EmailMax ? "The email field must not be greater than 190 characters." : "The email field must be a valid email address.");
            }

            if (command.Uid is { Length: > UidMax })
            {
                context.AddFailure("uid", "The uid field must not be greater than 20 characters.");
            }

            if (command.EbillAccountId is { Length: > AccountMax })
            {
                context.AddFailure("ebill_account_id", "The ebill account id field must not be greater than 40 characters.");
            }
        });
    }

    private static bool IsEmail(string value) =>
        MailAddress.TryCreate(value, out var address) && string.Equals(address.Address, value, StringComparison.Ordinal) && address.Host.Contains('.', StringComparison.Ordinal);
}
