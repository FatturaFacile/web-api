// <copyright file="GenerateRemittanceFileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Files;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="GenerateRemittanceFileCommand"/>; the references and bank data of the creation are kept.</summary>
/// <param name="presenter">The presenter.</param>
/// <param name="items">The receivables.</param>
/// <param name="batches">The remittances.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="installments">The installments.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="debtors">The debtor data.</param>
/// <param name="files">The files.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateRemittanceFileCommandHandler(
    RemittancePresenter presenter,
    IRepository<CollectionRemittanceItem> items,
    IRepository<CollectionRemittanceBatch> batches,
    IRepository<BankAccount> accounts,
    IRepository<InvoiceInstallment> installments,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    IRepository<DirectDebitMandate> mandates,
    DebtorReader debtors,
    RemittanceFileWriter files,
    IUnitOfWork unitOfWork) : IRequestHandler<GenerateRemittanceFileCommand, RemittanceBatchDto>
{
    /// <inheritdoc/>
    public Task<RemittanceBatchDto> Handle(GenerateRemittanceFileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RemittanceBatchDto> HandleCoreAsync(GenerateRemittanceFileCommand request, CancellationToken cancellationToken)
    {
        var batch = await presenter.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var account = await accounts.GetByIdAsync(batch.CompanyBankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw CollectionErrors.BankAccountNotFound();
        var id = batch.Id;
        var rows = (await items.ListAsync(i => i.BatchId == id, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.EndToEndId, StringComparer.Ordinal).ToList();
        var customerIds = rows.Select(r => r.CustomerId).Distinct().ToList();
        var installmentIds = rows.ConvertAll(r => r.InstallmentId);
        var scheduled = (await installments.ListAsync(i => installmentIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var invoiceIds = scheduled.Values.Select(i => i.InvoiceId).ToHashSet();
        var billed = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var customers = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var used = (await mandates.ListAsync(m => customerIds.Contains(m.CustomerId), cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.Id);
        var addresses = await debtors.AddressesAsync(customerIds, cancellationToken).ConfigureAwait(false);

        List<RemittanceLine> lines = [];
        foreach (var row in rows)
        {
            var mandate = row.MandateId is { } mandateId ? used.GetValueOrDefault(mandateId) : null;
            var line = DebtorReader.Line(billed[scheduled[row.InstallmentId].InvoiceId], customers.GetValueOrDefault(row.CustomerId), addresses.GetValueOrDefault(row.CustomerId), mandate, row.Amount, row.DueDate, row.EndToEndId!);
            lines.Add(line with
            {
                DebtorIban = row.DebtorIban ?? line.DebtorIban,
                DebtorAbi = row.DebtorAbi ?? line.DebtorAbi,
                DebtorCab = row.DebtorCab ?? line.DebtorCab,
                MandateReference = row.MandateReference ?? line.MandateReference,
                SequenceType = row.SequenceType ?? line.SequenceType,
                QrrReference = row.QrrReference,
            });
        }

        await files.WriteAsync(batch, account, lines, cancellationToken).ConfigureAwait(false);
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
