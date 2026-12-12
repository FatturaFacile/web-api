// <copyright file="CreateRibaBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Handles <see cref="CreateRibaBatchCommand"/> (Laravel "RibaService::createBatch"): a draft payment batch with method "riba" whose payments
/// mirror the receipts, and the presentation that holds the SIA code and, later, the CBI file.
/// </summary>
/// <param name="repositories">The repositories.</param>
/// <param name="preparer">The preparer of the receipts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRibaBatchCommandHandler(
    RibaRepositories repositories,
    RibaReceiptPreparer preparer,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRibaBatchCommand, RibaPresentationDto>
{
    /// <summary>The currency of a Ri.Ba. batch.</summary>
    public const string Currency = "EUR";

    /// <summary>The payment file format of a Ri.Ba. batch.</summary>
    public const string Format = "cbi_riba";

    private const string UnknownIban = "-";
    private const int IbanMaxLength = 34;

    /// <inheritdoc/>
    public Task<RibaPresentationDto> Handle(CreateRibaBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string RandomText(int length) => Guid.NewGuid().ToString("N")[..length].ToUpperInvariant();

    private static string IbanOf(string iban) => iban.Length == 0 ? UnknownIban : iban[..Math.Min(iban.Length, IbanMaxLength)];

    private static string RemittanceOf(PreparedRibaReceipt receipt)
    {
        var text = "Ri.Ba. " + receipt.Invoice.InvoiceNumber;
        return text.Length <= PaymentLine.RemittanceMaxLength ? text : text[..PaymentLine.RemittanceMaxLength];
    }

    private async Task<RibaPresentationDto> HandleCoreAsync(CreateRibaBatchCommand command, CancellationToken cancellationToken)
    {
        var account = await repositories.BankAccounts.GetByIdAsync(command.BankAccountId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        _ = RibaBankCoordinates.From(account.Iban) ?? throw RibaErrors.BankNotItalian();
        var prepared = await preparer.PrepareAsync(command.Receipts.Value!, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var reference = command.BatchReference.Value ?? string.Create(CultureInfo.InvariantCulture, $"PAY-{now:yyyyMMdd}-{RandomText(6)}");
        if (await repositories.Batches.AnyAsync(b => b.BatchReference == reference, cancellationToken).ConfigureAwait(false))
        {
            throw TreasuryErrors.BatchReferenceTaken();
        }

        var batch = new PaymentBatch(account.Id, reference, PaymentBatchMethods.Riba, Format, PaymentBatchFactory.DefaultPainVersion, DateOnly.FromDateTime(now), Currency, currentUser.UserId);
        var presentation = new RibaPresentation(batch.Id, command.SiaCode.Value!);
        var payments = new List<PaymentLine>(prepared.Count);
        var created = new List<RibaReceipt>(prepared.Count);
        foreach (var receipt in prepared)
        {
            var number = payments.Count + 1;
            var line = new PaymentLine(batch.Id, number, receipt.DebtorName, IbanOf(receipt.Iban), receipt.Amount, Currency, "INSTR-" + RandomText(10), "E2E-" + RandomText(12), batch.ExecutionDate);
            line.SetReferences("customer", receipt.ContactId, recipientBic: null, RemittanceOf(receipt), structuredCreditorRef: null, receipt.Invoice.Id);
            payments.Add(line);
            var stored = new RibaReceipt(presentation.Id, batch.Id, line.Id, receipt.Invoice.Id, number, receipt.DueDate, receipt.Amount);
            stored.SetDebtor(receipt.DebtorName, receipt.DebtorTaxCode, receipt.DebtorAddress, receipt.DebtorPostalCode, receipt.DebtorCity, receipt.DebtorAbi, receipt.DebtorCab);
            created.Add(stored);
        }

        batch.SetTotals(payments.Sum(l => l.Amount), payments.Count);
        await repositories.Batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        await repositories.Presentations.AddAsync(presentation, cancellationToken).ConfigureAwait(false);
        foreach (var line in payments)
        {
            await repositories.Lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        foreach (var receipt in created)
        {
            await repositories.Receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RibaPresenter.Present(presentation, created, batch: null);
    }
}
