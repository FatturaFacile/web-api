// <copyright file="RecordOmniConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="RecordOmniConsentCommand"/>.</summary>
/// <param name="register">The consent register.</param>
/// <param name="country">The company country.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordOmniConsentCommandHandler(OmniConsents register, OmniTenantCountry country, IRepository<Contact> contacts, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordOmniConsentCommand, OmniConsentDto>
{
    /// <inheritdoc/>
    public Task<OmniConsentDto> Handle(RecordOmniConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniConsentDto> HandleCoreAsync(RecordOmniConsentCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var phone = OmniPhoneNumbers.Normalize(input.PhoneE164, await country.GetAsync(cancellationToken).ConfigureAwait(false))
            ?? throw OmniErrors.InvalidPhone();
        if (input.ContactId is { } contact && !await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
        {
            throw OmniErrors.UnknownContact();
        }

        var consent = await register.RecordAsync(input, phone, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return register.Present(consent);
    }
}
