// <copyright file="CreateDisputeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>
/// Handles <see cref="CreateDisputeCommand"/> (Laravel "DisputeService::create"): the disputed amount cannot exceed what is still
/// due on the invoice, and a dispute on an invoice under collection joins that case and makes it disputed.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="caseInvoices">The invoices of the cases.</param>
/// <param name="disputes">The disputes.</param>
/// <param name="source">The customer reader.</param>
/// <param name="receivables">The open invoices.</param>
/// <param name="engine">The case engine.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one handler, injected.")]
public sealed class CreateDisputeCommandHandler(
    IRepository<CreditCollectionCase> cases,
    IRepository<CreditCaseInvoice> caseInvoices,
    IRepository<CreditDispute> disputes,
    CustomerScoringSource source,
    CollectionReceivables receivables,
    CollectionCaseEngine engine,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork,
    DisputePresenter presenter) : IRequestHandler<CreateDisputeCommand, DisputeDto>
{
    /// <inheritdoc/>
    public Task<DisputeDto> Handle(CreateDisputeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DisputeDto> HandleCoreAsync(CreateDisputeCommand command, CancellationToken cancellationToken)
    {
        var customerId = command.CustomerId.Value!.Value;
        await source.EnsureCustomerAsync(customerId, cancellationToken).ConfigureAwait(false);
        var explicitCase = command.CaseId.Value is { } wanted
            ? await cases.GetByIdAsync(wanted, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseUnknown()
            : null;
        var amount = ReceivablesMath.Round(command.DisputedAmount.Value!.Value);
        var invoiceId = command.InvoiceId.Value;
        if (invoiceId is { } disputedInvoice)
        {
            var open = (await receivables.OpenInvoicesAsync(customerId, cancellationToken).ConfigureAwait(false)).FirstOrDefault(i => i.InvoiceId == disputedInvoice)
                ?? throw CreditManagementErrors.DisputeInvoiceNotOpen();
            if (amount > open.Outstanding)
            {
                throw CreditManagementErrors.DisputeAmountExceeds(open.Outstanding.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

        var owner = explicitCase ?? await CaseOfInvoiceAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        if (owner is not null && (owner.IsClosed || owner.CustomerId != customerId))
        {
            throw CreditManagementErrors.DisputeCaseMismatch();
        }

        var dispute = new CreditDispute
        {
            CustomerId = customerId,
            CaseId = owner?.Id,
            InvoiceId = invoiceId,
            DisputedAmount = amount,
            ReasonCode = command.ReasonCode.Value!,
            Status = CreditDisputeStatuses.Open,
            OpenedOn = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false),
            Description = command.Description.Value,
        };
        await disputes.AddAsync(dispute, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (owner is not null)
        {
            _ = await engine.SettleAsync(owner, cancellationToken).ConfigureAwait(false);
        }

        return await presenter.PresentAsync(dispute, cancellationToken).ConfigureAwait(false);
    }

    private async Task<CreditCollectionCase?> CaseOfInvoiceAsync(Guid? invoiceId, CancellationToken cancellationToken)
    {
        if (invoiceId is not { } invoice)
        {
            return null;
        }

        var caseIds = (await caseInvoices.ListAsync(i => i.InvoiceId == invoice, cancellationToken).ConfigureAwait(false)).Select(i => i.CaseId).Distinct().ToList();
        return caseIds.Count == 0
            ? null
            : (await cases.ListAsync(c => caseIds.Contains(c.Id) && c.Status != CreditCaseStatuses.Resolved && c.Status != CreditCaseStatuses.WrittenOff, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
    }
}
