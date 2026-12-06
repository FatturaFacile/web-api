// <copyright file="CreateOpenItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Registers a manual supplier open item (Laravel "OpenItemService::createManual"): the amount is kept to the cent, the
/// currency in upper case and the IBAN without spaces.
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="reader">The item reader.</param>
/// <param name="log">The audit history of the items.</param>
/// <param name="presenter">The open item presenter.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOpenItemCommandHandler(
    IRepository<PayableOpenItem> items,
    PayableItemReader reader,
    PayableEventLog log,
    OpenItemPresenter presenter,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOpenItemCommand, OpenItemDto>
{
    /// <inheritdoc />
    public Task<OpenItemDto> Handle(CreateOpenItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? NormalizeIban(string? iban) =>
        string.IsNullOrEmpty(iban) ? null : iban.Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();

    private async Task<OpenItemDto> HandleCoreAsync(CreateOpenItemCommand request, CancellationToken cancellationToken)
    {
        var amount = PayableMoney.Round(request.Amount.Value!.Value);
        var documentDate = PayableInputs.Day(request.DocumentDate.Value)!.Value;
        var item = new PayableOpenItem(request.SupplierId.Value!.Value, passiveInvoiceId: null);
        item.AssignTenant(tenants.TenantId);
        item.Describe(
            item.SupplierId,
            PayableSources.Manual,
            string.IsNullOrEmpty(request.Kind.Value) ? PayableKinds.Invoice : request.Kind.Value,
            request.DocumentNumber.Value!,
            documentDate,
            PayableInputs.Day(request.DueDate.Value)!.Value,
            request.Currency.Value!.Trim().ToUpperInvariant());
        item.ApplyLedger(amount, paid: 0m, discount: 0m, open: amount, PayableItemStatuses.Open);
        item.SetCreditorIban(NormalizeIban(request.CreditorIban.Value));
        item.SetTerms(
            request.SkontoPercentage.Value is { } percentage ? PayableMoney.Round(percentage) : null,
            request.SkontoDays.Value,
            string.IsNullOrEmpty(request.Notes.Value) ? null : request.Notes.Value);
        await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["source"] = PayableSources.Manual };
        await log.RecordAsync(item, PayableOpenItemEvent.Created, from: null, PayableItemStatuses.Open, reason: null, currentUser.UserId, context, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var row = await reader.FindAsync(item.Id, today, cancellationToken).ConfigureAwait(false);
        return await presenter.MapOneAsync(row, today, cancellationToken).ConfigureAwait(false);
    }
}
