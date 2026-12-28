// <copyright file="LookupPosLoyaltyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="LookupPosLoyaltyCommand"/>. The platform keeps no loyalty cards, so no customer has one.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="terminals">The tills.</param>
public sealed class LookupPosLoyaltyCommandHandler(IRepository<Contact> contacts, IRepository<PosTerminal> terminals) : IRequestHandler<LookupPosLoyaltyCommand, PosLoyaltyDto>
{
    /// <inheritdoc/>
    public Task<PosLoyaltyDto> Handle(LookupPosLoyaltyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static FieldRuleViolationException Missing(string field) =>
        new("pos_reference_not_found", field, "The selected record does not exist.");

    private async Task<PosLoyaltyDto> HandleCoreAsync(LookupPosLoyaltyCommand request, CancellationToken cancellationToken)
    {
        var customerId = request.CustomerId!.Value;
        if (!await contacts.AnyAsync(c => c.Id == customerId, cancellationToken).ConfigureAwait(false))
        {
            throw Missing("customer_id");
        }

        if (request.PosTerminalId is { } terminalId && !await terminals.AnyAsync(t => t.Id == terminalId, cancellationToken).ConfigureAwait(false))
        {
            throw Missing("pos_terminal_id");
        }

        throw new EntityNotFoundException("pos_loyalty_card_not_found", "The customer has no loyalty card.", parameters: null);
    }
}
