// <copyright file="SettleGdoRebateCreditNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.GdoRebates;

/// <summary>
/// Handles <see cref="SettleGdoRebateCreditNoteCommand"/> (Laravel "CalculateGdoRebateAndAccrualHandler::settleWithCreditNote"):
/// issues a TD04 credit note for the provisioned accrual plus 22% VAT and settles the agreement with it. An agreement that was
/// already settled is returned unchanged.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="documents">The document repository.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SettleGdoRebateCreditNoteCommandHandler(
    IRepository<SbcGdoRebateAgreement> agreements,
    IRepository<SbcDdtInvoice> documents,
    ITenantCalendar calendar,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SettleGdoRebateCreditNoteCommand, SbcGdoRebateAgreementDto>
{
    private const decimal VatRate = 22m;

    /// <inheritdoc/>
    public Task<SbcGdoRebateAgreementDto> Handle(SettleGdoRebateCreditNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SbcGdoRebateAgreementDto> HandleCoreAsync(SettleGdoRebateCreditNoteCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SbcGdoRebateAgreement), command.Id);
        if (agreement.SettlementCreditNoteId is null)
        {
            var net = agreement.TotalProvisionedAccrual;
            var tax = SbcMoney.ToCents(SbcMoney.Percentage(net, VatRate));
            var note = new SbcDdtInvoice
            {
                DossierId = agreement.DossierId,
                DocumentKind = "credit_note",
                DocumentNumber = SbcCodes.From("NC-PFA-", agreement.Id, 6),
                SdiDocType = "TD04",
                Currency = agreement.Currency,
                TotalNet = SbcMoney.ToCents(net),
                TotalTax = tax,
                TotalGross = SbcMoney.ToCents(net + tax),
                IssueDate = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false),
                Status = "issued",
            };
            note.AssignTenant(tenants.TenantId);
            await documents.AddAsync(note, cancellationToken).ConfigureAwait(false);
            agreement.SettleWithCreditNote(note.Id);
            agreements.Update(agreement);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<SbcGdoRebateAgreementDto>(agreement);
    }
}
