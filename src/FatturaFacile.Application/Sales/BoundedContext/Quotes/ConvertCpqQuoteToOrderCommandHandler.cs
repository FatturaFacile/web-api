// <copyright file="ConvertCpqQuoteToOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Handles <see cref="ConvertCpqQuoteToOrderCommand"/> (Laravel "SignAndConvertQuoteHandler::convert"): only a signed quote
/// converts; the order copies the quote lines and gross total and starts as reserved. As in Laravel, nothing stops a second
/// conversion of the same quote.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConvertCpqQuoteToOrderCommandHandler(
    IRepository<SbcCpqQuote> quotes,
    IRepository<SbcFrameworkOrder> orders,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ConvertCpqQuoteToOrderCommand, SbcCpqQuoteDto>
{
    /// <summary>
    /// The code of the refusal to convert a quote that is not signed.
    /// </summary>
    public const string NotSignedCode = "quote_not_signed";

    /// <inheritdoc/>
    public Task<SbcCpqQuoteDto> Handle(ConvertCpqQuoteToOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SbcCpqQuoteDto> HandleCoreAsync(ConvertCpqQuoteToOrderCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SbcCpqQuote), command.Id);
        if (!string.Equals(quote.SignatureStatus, SbcCpqQuote.SignatureSigned, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException(NotSignedCode, "Quote must be electronically signed (eIDAS/ZertES) before 1-click conversion.");
        }

        var order = new SbcFrameworkOrder
        {
            DossierId = quote.DossierId,
            QuoteId = quote.Id,
            OrderNumber = SbcCodes.Next("SO-", 6),
            OrderKind = "sales_order",
            Currency = quote.Currency,
            TotalAmount = quote.TotalGross,
            FulfillmentStatus = "reserved",
            Lines = quote.Lines,
        };
        order.AssignTenant(tenants.TenantId);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        quote.MarkConvertedToOrder(order.Id);
        quotes.Update(quote);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SbcCpqQuoteDto>(quote);
    }
}
