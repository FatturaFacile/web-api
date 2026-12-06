// <copyright file="CreateCommissionStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="CreateCommissionStatementCommand"/> (Laravel "SalesCommissionService::createStatement"): gathers the
/// accrued commissions of the representative on the invoices issued in the period that no statement holds yet.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="invoiceReader">The invoice reader of the commissions.</param>
/// <param name="representatives">The sales representatives.</param>
/// <param name="commissions">The commission repository.</param>
/// <param name="statements">The statement repository.</param>
/// <param name="settings">The receivables settings, for the accounting currency.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCommissionStatementCommandHandler(
    CommissionAccessGuard guard,
    CommissionInvoices invoiceReader,
    IRepository<SalesRepresentative> representatives,
    IRepository<SalesCommission> commissions,
    IRepository<SalesCommissionStatement> statements,
    ReceivablesSettings settings,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateCommissionStatementCommand, CommissionStatementDto>
{
    /// <summary>
    /// The code of the refusal to create a statement without commissions.
    /// </summary>
    public const string EmptyCode = "commission_statement_empty";

    /// <inheritdoc/>
    public Task<CommissionStatementDto> Handle(CreateCommissionStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Total(IEnumerable<decimal> amounts) =>
        Math.Round(amounts.Sum(), 2, MidpointRounding.AwayFromZero);

    private async Task<CommissionStatementDto> HandleCoreAsync(CreateCommissionStatementCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var representativeId = command.SalesRepresentativeId.Value ?? throw EntityNotFoundException.For(nameof(SalesRepresentative), "null");
        var representative = await representatives.GetByIdAsync(representativeId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesRepresentative), representativeId);
        var from = command.From.Value!.Value;
        var to = command.To.Value!.Value;
        var issued = await invoiceReader.IssuedAsync(from, to, currency: null, cancellationToken).ConfigureAwait(false);
        var invoiceIds = issued.Select(i => (Guid?)i.Id).ToList();
        var accrued = await commissions.ListAsync(
            c => c.SalesRepresentativeId == representative.Id
                && c.CommissionStatementId == null
                && c.Status == SalesCommission.StatusAccrued
                && invoiceIds.Contains(c.InvoiceId),
            cancellationToken).ConfigureAwait(false);
        if (accrued.Count == 0)
        {
            throw new BusinessRuleViolationException(EmptyCode, "There are no accrued commissions to put in the statement of the period.");
        }

        var currency = (await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
        var statement = new SalesCommissionStatement(representative.Id, from, to, currency, Total(accrued.Select(c => c.BaseAmount)), Total(accrued.Select(c => c.CommissionAmount)));
        statement.AssignTenant(tenants.TenantId);
        await statements.AddAsync(statement, cancellationToken).ConfigureAwait(false);
        foreach (var commission in accrued)
        {
            commission.JoinStatement(statement.Id);
            commissions.Update(commission);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CommissionStatementDto>(statement) with { Commissions = mapper.Map<IReadOnlyList<SalesCommissionDto>>(accrued) };
    }
}
