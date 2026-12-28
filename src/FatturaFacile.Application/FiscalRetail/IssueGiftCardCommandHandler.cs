// <copyright file="IssueGiftCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="IssueGiftCardCommand"/>.</summary>
/// <param name="cards">The cards.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueGiftCardCommandHandler(
    IRepository<RetailGiftCard> cards,
    GiftCardLedger ledger,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<IssueGiftCardCommand, GiftCardDto>
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <inheritdoc/>
    public Task<GiftCardDto> Handle(IssueGiftCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static FieldRuleViolationException Taken() => new("gift_card_code_taken", "code", "A card with this code already exists.");

    private async Task<GiftCardDto> HandleCoreAsync(IssueGiftCardCommand request, CancellationToken cancellationToken)
    {
        if (request.ContactId is { } contact && !await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("pos_reference_not_found", "contact_id", "The selected record does not exist.");
        }

        var code = request.Code is null ? await GenerateAsync(request.Type!, cancellationToken).ConfigureAwait(false) : GiftCardLedger.Normalize(request.Code);
        if (await cards.AnyAsync(c => c.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw Taken();
        }

        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
        var card = new RetailGiftCard
        {
            Code = code,
            Type = request.Type!,
            InitialAmount = request.Amount!.Value,
            Balance = request.Amount.Value,
            Currency = tenant?.DefaultCurrency ?? "EUR",
            ContactId = request.ContactId,
            ExpiresAt = request.ExpiresAt?.UtcDateTime,
        };
        await cards.AddAsync(card, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(card, "issue", card.Balance, posSaleId: null, note: null, cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            throw Taken();
        }

        return mapper.Map<GiftCardDto>(card);
    }

    private async Task<string> GenerateAsync(string type, CancellationToken cancellationToken)
    {
        var prefix = type switch
        {
            RetailGiftCardTypes.Voucher => "VC",
            RetailGiftCardTypes.StoreCredit => "SC",
            _ => "GC",
        };
        string code;
        do
        {
            code = $"{prefix}-{RandomNumberGenerator.GetString(Alphabet, 4)}-{RandomNumberGenerator.GetString(Alphabet, 4)}";
        }
        while (await cards.AnyAsync(c => c.Code == code, cancellationToken).ConfigureAwait(false));

        return code;
    }
}
