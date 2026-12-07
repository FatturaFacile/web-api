// <copyright file="OverrideCostAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Handles <see cref="OverrideCostAccountCommand"/> (Laravel "ReclassifyPassiveInvoiceCostAction"): the chosen lines, or every
/// line and the document itself, get the account as a manual assignment. A document that is already in the ledger gets a
/// reclassification entry (<see cref="PassiveInvoiceJournalPoster.ReclassifyAsync"/>).
/// </summary>
/// <param name="invoices">The document repository.</param>
/// <param name="lines">The line repository.</param>
/// <param name="journal">The ledger entry of the reclassification.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OverrideCostAccountCommandHandler(
    IRepository<PassiveInvoice> invoices,
    IRepository<PassiveInvoiceLine> lines,
    IPassiveInvoiceJournalPoster journal,
    PassiveInvoiceAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<OverrideCostAccountCommand, PassiveInvoiceDto>
{
    /// <inheritdoc/>
    public Task<PassiveInvoiceDto> Handle(OverrideCostAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PassiveInvoiceDto> HandleCoreAsync(OverrideCostAccountCommand command, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PassiveInvoice), command.Id);
        var accountId = command.CostAccountId!.Value;
        var chosen = (command.LineIds ?? []).Select(id => Guid.Parse(id, CultureInfo.InvariantCulture)).ToHashSet();
        var stored = await lines.ListAsync(l => l.PassiveInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var changes = new List<(PassiveInvoiceLine Line, Guid? OldAccountId)>();
        foreach (var line in stored.Where(l => chosen.Count == 0 || chosen.Contains(l.Id)))
        {
            changes.Add((line, line.CostAccountId ?? invoice.CostAccountId));
            line.SetCostAccount(accountId, PassiveInvoiceStatuses.CostSourceManual);
            lines.Update(line);
        }

        if (chosen.Count == 0)
        {
            invoice.SetCostAccount(accountId, PassiveInvoiceStatuses.CostSourceManual);
        }

        _ = await journal.ReclassifyAsync(invoice, changes, accountId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
