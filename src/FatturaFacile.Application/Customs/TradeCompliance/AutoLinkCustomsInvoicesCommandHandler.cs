// <copyright file="AutoLinkCustomsInvoicesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Handles <see cref="AutoLinkCustomsInvoicesCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceLinks">The linked invoices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AutoLinkCustomsInvoicesCommandHandler(
    CustomsDeclarationStore store,
    IRepository<Invoice> invoices,
    CustomsInvoiceLinks invoiceLinks,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AutoLinkCustomsInvoicesCommand, CustomsAutoLinkDto>
{
    /// <inheritdoc/>
    public Task<CustomsAutoLinkDto> Handle(AutoLinkCustomsInvoicesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsAutoLinkDto> HandleCoreAsync(AutoLinkCustomsInvoicesCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var references = new[] { declaration.TraderReference, declaration.TraderDeclarationNumber }.Where(r => !string.IsNullOrEmpty(r)).ToList();
        var found = await invoices.ListAsync(i => references.Contains(i.InvoiceNumber), cancellationToken).ConfigureAwait(false);
        var added = await invoiceLinks.AddAsync(declaration.Id, [.. found.Select(i => i.Id)], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CustomsAutoLinkDto(added);
    }
}
