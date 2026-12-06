// <copyright file="RegisterTenantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Registration;

/// <summary>
/// Self-service registration: creates a tenant for the company, its owner account (the e-mail address must be
/// verified before the first sign-in) and sends the verification message. The answer never reveals whether the e-mail
/// address was already registered.
/// </summary>
/// <param name="FirstName">The first name of the owner.</param>
/// <param name="LastName">The last name of the owner.</param>
/// <param name="Email">The e-mail address of the owner.</param>
/// <param name="Password">The password.</param>
/// <param name="PasswordConfirmation">The confirmation of the password.</param>
/// <param name="CompanyName">The name of the company (and of the tenant).</param>
/// <param name="Country">The ISO code of the country of the company.</param>
/// <param name="TaxId">The tax identifier of the company (VAT number or UID).</param>
/// <param name="TermsAccepted">Whether the terms were accepted.</param>
/// <param name="PrivacyAccepted">Whether the privacy notice was accepted.</param>
public sealed record RegisterTenantCommand(
    string? FirstName,
    string? LastName,
    string? Email,
    string? Password,
    string? PasswordConfirmation,
    string? CompanyName,
    string? Country,
    string? TaxId,
    bool? TermsAccepted,
    bool? PrivacyAccepted) : ICommand<bool>, ITransactionalRequest;
