// <copyright file="CreateCrmOpportunityQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="CreateCrmOpportunityQuoteCommand"/>.</summary>
/// <param name="opportunities">The opportunities.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="lines">The lines.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="sender">The sender.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCrmOpportunityQuoteCommandHandler(
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmAccount> accounts,
    IRepository<CrmOpportunityLineItem> lines,
    IRepository<Quote> quotes,
    ISender sender,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCrmOpportunityQuoteCommand, CrmQuoteLinkDto>
{
    /// <summary>The VAT rate Laravel puts on every line of a quote drafted from a deal; the user can edit the draft.</summary>
    private const decimal StandardVatRate = 22m;

    /// <inheritdoc/>
    public Task<CrmQuoteLinkDto> Handle(CreateCrmOpportunityQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static QuoteLineInput Line(Guid? productId, string description, decimal quantity, decimal unitPrice, decimal discount) =>
        new(productId, description, quantity, unitPrice, StandardVatRate, discount, CostPrice: null, LaborCost: null, ConfigurationSnapshot: null, IsOptional: null, IsSelected: null);

    private async Task<CrmQuoteLinkDto> HandleCoreAsync(CreateCrmOpportunityQuoteCommand request, CancellationToken cancellationToken)
    {
        var deal = await opportunities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmOpportunity), request.Id);
        if (deal.SalesQuoteId is { } existingId && await quotes.GetByIdAsync(existingId, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            return new CrmQuoteLinkDto { SalesQuoteId = existing.Id, QuoteNumber = existing.QuoteNumber, Status = existing.Status };
        }

        var contactId = deal.ContactId ?? (await accounts.GetByIdAsync(deal.AccountId, cancellationToken).ConfigureAwait(false))?.ContactId
            ?? throw new FieldRuleViolationException("crm_account_without_contact", "contact_id", "The account has no contact to address the quote to.");
        var own = await lines.ListAsync(l => l.OpportunityId == deal.Id, cancellationToken).ConfigureAwait(false);
        List<QuoteLineInput> items =
        [
            .. own.OrderBy(l => l.SortOrder).Select(l => Line(l.ProductId, l.Description, l.Quantity, l.UnitPrice, l.DiscountPercent)),
        ];
        if (items.Count == 0)
        {
            items.Add(Line(productId: null, "Quote for Opportunity: " + deal.Name, 1m, deal.Amount, 0m));
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var quote = await sender.Send(
            new SaveQuoteCommand
            {
                ContactId = new Optional<Guid?>(contactId),
                Date = new Optional<DateOnly?>(today),
                ValidUntil = new Optional<DateOnly?>(deal.ExpectedCloseDate >= today ? deal.ExpectedCloseDate : today.AddDays(30)),
                Currency = new Optional<string?>(deal.Currency),
                Items = new Optional<IReadOnlyList<QuoteLineInput>?>(items),
            },
            cancellationToken).ConfigureAwait(false);
        deal.SalesQuoteId = quote.Id;
        opportunities.Update(deal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var saved = await quotes.GetByIdAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        return new CrmQuoteLinkDto { SalesQuoteId = quote.Id, QuoteNumber = saved!.QuoteNumber, Status = saved.Status };
    }
}
