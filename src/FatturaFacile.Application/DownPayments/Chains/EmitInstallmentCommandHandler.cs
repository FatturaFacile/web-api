// <copyright file="EmitInstallmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DownPayments;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Handles <see cref="EmitInstallmentCommand"/> (Laravel "ChainService::emit"): a deposit installment issues its receipt, an advance
/// installment issues the advance invoice or the pro-forma request over the VAT rates still open of the order.
/// </summary>
/// <param name="loader">The loader of the records of the chain.</param>
/// <param name="advances">The emission of advance invoices and requests.</param>
/// <param name="deposits">The deposits.</param>
/// <param name="reader">The reader of the graph.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class EmitInstallmentCommandHandler(ChainLoader loader, AdvanceEmitter advances, DepositService deposits, ChainReader reader, ITenantCalendar calendar)
    : IRequestHandler<EmitInstallmentCommand, EmitResultDto>
{
    /// <inheritdoc/>
    public Task<EmitResultDto> Handle(EmitInstallmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmitResultDto> HandleCoreAsync(EmitInstallmentCommand command, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(command.ChainId, cancellationToken).ConfigureAwait(false);
        var installment = await loader.InstallmentAsync(chain, command.InstallmentId, cancellationToken).ConfigureAwait(false);
        if (ChainStatuses.IsClosed(chain.Status))
        {
            throw DownPaymentErrors.ChainClosed();
        }

        if (!string.Equals(installment.Status, InstallmentStatuses.Planned, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.InstallmentNotPlanned(installment.Status);
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var date = command.Date.Value ?? today;
        var instrument = installment.InstrumentType;
        Guid? linkId = null;
        Guid? documentId;
        Guid? depositId = null;
        if (InstrumentTypes.IsDeposit(instrument))
        {
            var type = string.Equals(instrument, InstrumentTypes.EarnestMoneyDeposit, StringComparison.Ordinal) ? DepositTypes.EarnestMoney : DepositTypes.SecurityDeposit;
            var deposit = await deposits.IssueReceiptAsync(chain, installment, new DepositReceiptRequest(type, installment.AmountGross, date, command.PaymentDate.Value, command.PaymentAccount.Value, Notes: null), today, cancellationToken).ConfigureAwait(false);
            documentId = deposit.Id;
            depositId = deposit.Id;
        }
        else
        {
            var slices = await advances.SlicesForAsync(chain, installment, cancellationToken).ConfigureAwait(false);
            var options = new AdvanceOptions(date, command.DueDate.Value ?? installment.DueDate, Label: null);
            var link = string.Equals(instrument, InstrumentTypes.AdvanceProformaRequest, StringComparison.Ordinal)
                ? await advances.RequestProformaAsync(chain, installment, slices, options, cancellationToken).ConfigureAwait(false)
                : await advances.IssueAdvanceAsync(chain, installment, slices, options, proforma: null, cancellationToken).ConfigureAwait(false);
            linkId = link.Id;
            documentId = link.DocumentId;
        }

        return new EmitResultDto(instrument, linkId, documentId, depositId, await reader.DetailAsync(chain, cancellationToken).ConfigureAwait(false));
    }
}
