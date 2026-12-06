// <copyright file="VerifyContactFiscalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// Handles <see cref="VerifyContactFiscalCommand"/>: Italian contacts are verified by VAT number, Swiss contacts by
/// UID number (falling back to the VAT number).
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="lookup">The fiscal registry lookup.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyContactFiscalCommandHandler(
    IRepository<Contact> contacts,
    IFiscalRegistryLookup lookup,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyContactFiscalCommand, ContactFiscalVerificationDto>
{
    /// <summary>
    /// The code of a contact whose country cannot be verified.
    /// </summary>
    public const string UnsupportedCountryCode = "fiscal_country_unsupported";

    /// <summary>
    /// The code of a contact without an identifier to verify.
    /// </summary>
    public const string MissingIdentifierCode = "fiscal_identifier_missing";

    /// <inheritdoc/>
    public Task<ContactFiscalVerificationDto> Handle(VerifyContactFiscalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.ContactId, cancellationToken);
    }

    private static (string Type, string? Value) SelectIdentifier(Contact contact)
    {
        var usesVat = string.Equals(contact.Country, FiscalIdentifiers.Italy, StringComparison.Ordinal) || string.IsNullOrWhiteSpace(contact.UidNumber);
        return usesVat
            ? (FiscalLookupQueryHandler.VatType, contact.VatNumber)
            : (FiscalLookupQueryHandler.UidType, contact.UidNumber);
    }

    private async Task<ContactFiscalVerificationDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), id);
        if (!FiscalIdentifiers.IsSupportedCountry(contact.Country))
        {
            throw new BusinessRuleViolationException(UnsupportedCountryCode, "Only Italian and Swiss contacts can be verified.");
        }

        var (type, value) = SelectIdentifier(contact);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BusinessRuleViolationException(MissingIdentifierCode, "The contact has no fiscal identifier to verify.");
        }

        var result = await lookup.LookupAsync(contact.Country, type, value, cancellationToken).ConfigureAwait(false);
        if (result.ValidFormat)
        {
            contact.MarkFiscalVerified(clock.UtcNow, result.Source);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new ContactFiscalVerificationDto(contact.Id, result, contact.FiscalVerifiedAt, contact.FiscalVerificationSource);
    }
}
