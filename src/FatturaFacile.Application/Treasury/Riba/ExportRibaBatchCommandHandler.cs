// <copyright file="ExportRibaBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Handles <see cref="ExportRibaBatchCommand"/> (Laravel "RibaService::export"): an approved batch gets its CBI flat file, which never
/// changes afterwards; the batch is exported and its receipts presented.
/// </summary>
/// <param name="repositories">The repositories.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed partial class ExportRibaBatchCommandHandler(
    RibaRepositories repositories,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportRibaBatchCommand, RibaPresentationDto>
{
    [GeneratedRegex(@"^IT", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ItalianPrefix { get; }

    /// <inheritdoc/>
    public Task<RibaPresentationDto> Handle(ExportRibaBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.BatchId, cancellationToken);
    }

    private async Task<RibaCreditor> CreditorAsync(PaymentBatch batch, CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var raw = string.IsNullOrWhiteSpace(tenant?.VatNumber) ? tenant?.FiscalCode : tenant.VatNumber;
        var taxCode = ItalianPrefix.Replace(raw ?? string.Empty, string.Empty);
        if (taxCode.Length == 0)
        {
            throw RibaErrors.CreditorTaxCode();
        }

        var account = await repositories.BankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var bank = RibaBankCoordinates.From(account.Iban) ?? throw RibaErrors.BankNotItalian();
        return new RibaCreditor(string.IsNullOrWhiteSpace(tenant!.LegalName) ? tenant.Name : tenant.LegalName, taxCode, bank);
    }

    private async Task<RibaPresentationDto> HandleCoreAsync(Guid batchId, CancellationToken cancellationToken)
    {
        var presentation = (await repositories.Presentations.ListAsync(p => p.PaymentBatchId == batchId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw RibaErrors.BatchNotFound();
        var batch = await repositories.Batches.GetByIdAsync(batchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        if (!batch.IsIn(PaymentBatchStatuses.Approved))
        {
            throw TreasuryErrors.BatchNotApproved(batch.BatchReference);
        }

        var creditor = await CreditorAsync(batch, cancellationToken).ConfigureAwait(false);
        var stored = (await repositories.Receipts.ListAsync(r => r.RibaPresentationId == presentation.Id, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.ReceiptNumber).ToList();
        var invoiceIds = stored.ConvertAll(r => r.InvoiceId);
        var invoices = (await repositories.Invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var now = clock.UtcNow;
        var file = RibaFlatFileBuilder.Build(
            presentation.SiaCode,
            [.. stored.Select(r => new RibaFileReceipt(r, invoices.GetValueOrDefault(r.InvoiceId)?.InvoiceNumber, invoices.GetValueOrDefault(r.InvoiceId)?.Date))],
            creditor,
            batch.BatchReference,
            now);
        var sha256 = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(file)));
        presentation.Export(batch.BatchReference + ".txt", file, sha256, now);
        batch.ExportFlatFile(sha256, now, currentUser.UserId);
        repositories.Presentations.Update(presentation);
        repositories.Batches.Update(batch);
        foreach (var receipt in stored)
        {
            receipt.Present();
            repositories.Receipts.Update(receipt);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RibaPresenter.Present(presentation, stored, batch: null);
    }
}
