// <copyright file="LinkCustomsInvoicesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Handles <see cref="LinkCustomsInvoicesCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceLinks">The linked invoices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LinkCustomsInvoicesCommandHandler(
    CustomsDeclarationStore store,
    IRepository<Invoice> invoices,
    CustomsInvoiceLinks invoiceLinks,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LinkCustomsInvoicesCommand, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(LinkCustomsInvoicesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDeclarationDto> HandleCoreAsync(LinkCustomsInvoicesCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var ids = request.InvoiceIds!.OfType<Guid>().Distinct().ToList();
        if (await invoices.CountAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false) != ids.Count)
        {
            throw CustomsErrors.InvalidReference("invoice_ids");
        }

        _ = await invoiceLinks.AddAsync(declaration.Id, ids, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var linked = await invoiceLinks.LinkedAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(declaration, lines: null).WithInvoices([.. linked.Select(i => new CustomsLinkedInvoiceDto(i.Id, i.InvoiceNumber))]);
    }
}
