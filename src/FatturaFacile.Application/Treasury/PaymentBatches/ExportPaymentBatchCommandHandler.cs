// <copyright file="ExportPaymentBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="ExportPaymentBatchCommand"/> (Laravel "PaymentFactoryService::exportBatch"): an approved credit transfer batch gets its
/// pain.001 file, which never changes afterwards, and an export record. Nothing is sent to the bank.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="executions">The exports.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="renderer">The pain.001 renderer.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportPaymentBatchCommandHandler(
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> lines,
    IRepository<PaymentExecution> executions,
    IRepository<BankAccount> bankAccounts,
    PaymentBatchXmlRenderer renderer,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportPaymentBatchCommand, PaymentBatchExportDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchExportDto> Handle(ExportPaymentBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchExportDto> HandleCoreAsync(ExportPaymentBatchCommand command, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(command.BatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        if (batch.HasBeenExported)
        {
            throw TreasuryErrors.BatchAlreadyExported(batch.BatchReference);
        }

        if (batch.IsRiba)
        {
            throw TreasuryErrors.BatchIsRiba(batch.BatchReference);
        }

        if (!batch.IsIn(PaymentBatchStatuses.Approved))
        {
            throw TreasuryErrors.BatchNotApproved(batch.BatchReference);
        }

        var account = await bankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var payments = await lines.ListAsync(l => l.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var messageId = PaymentBatchXmlRenderer.NewMessageId(batch.Id, now);
        var xml = await renderer.RenderAsync(batch, [.. payments.OrderBy(l => l.LineNumber)], account, messageId, cancellationToken).ConfigureAwait(false);
        batch.Export(xml, messageId, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml))), now, currentUser.UserId);
        batches.Update(batch);
        var execution = new PaymentExecution(batch.Id, command.Protocol.Value ?? PaymentExecution.SepaProtocol);
        await executions.AddAsync(execution, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PaymentBatchExportDto(execution.Id, PaymentBatchStatuses.Exported);
    }
}
