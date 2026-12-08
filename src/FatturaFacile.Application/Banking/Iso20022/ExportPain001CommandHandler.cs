// <copyright file="ExportPain001CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Handles <see cref="ExportPain001Command"/>: plans the transfers of the invoices and renders the pain.001 file. Nothing is stored
/// (the treasury payment batches are not ported); the file is the answer.
/// </summary>
/// <param name="planner">The payment planner.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The tenant repository, source of the debtor name.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class ExportPain001CommandHandler(
    Pain001PaymentPlanner planner,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
    : IRequestHandler<ExportPain001Command, Pain001ExportDto>
{
    /// <inheritdoc/>
    public Task<Pain001ExportDto> Handle(ExportPain001Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Pain001ExportDto> HandleCoreAsync(ExportPain001Command command, CancellationToken cancellationToken)
    {
        var ids = command.InvoiceIds!.Select(Guid.Parse).ToList();
        var plan = await planner.PlanAsync(ids, command.BankAccountId, cancellationToken).ConfigureAwait(false);
        var version = command.Version ?? Pain001Builder.Version03;
        var scheme = command.Scheme ?? Pain001Builder.SchemeIt;
        var executionDate = command.ExecutionDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var messageId = string.Create(CultureInfo.InvariantCulture, $"FF{now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N")[..12]}");
        var tenant = tenantProvider.TenantId is { } tenantId
            ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            : null;
        var document = new Pain001Document(messageId, now, version, scheme, tenant?.LegalName ?? string.Empty, plan.Debtor.Iban, plan.Currency, executionDate, plan.Payments);
        var xml = Pain001Builder.Build(document);
        return new Pain001ExportDto(
            messageId,
            version,
            scheme,
            plan.Currency,
            executionDate,
            plan.Debtor.Iban,
            plan.Payments.Sum(static p => p.Amount),
            plan.Payments.Count,
            Pain001Builder.IsConsistent(xml),
            $"pain.001.001.{version}-{messageId}.xml",
            xml);
    }
}
