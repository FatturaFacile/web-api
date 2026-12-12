// <copyright file="ScanOverdueCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Handles <see cref="ScanOverdueCommand"/> (Laravel "AdvanceReplacementService::processOverdueForTenant"): every pending replacement
/// past its due date is invoiced, one invoice at a time so the numbers of the series follow each other.
/// </summary>
/// <param name="replacements">The advance replacements.</param>
/// <param name="biller">The biller of the penalties.</param>
/// <param name="issuer">The service that numbers and issues a sales document.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScanOverdueCommandHandler(IRepository<AdvanceReplacement> replacements, AdvanceReplacementBiller biller, InvoiceIssuer issuer, IUnitOfWork unitOfWork)
    : IRequestHandler<ScanOverdueCommand, ScanOverdueResultDto>
{
    /// <inheritdoc/>
    public Task<ScanOverdueResultDto> Handle(ScanOverdueCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ScanOverdueResultDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var (today, _) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        var late = await replacements.ListAsync(
            r => r.Status == AdvanceReplacementStatuses.PendingDefectiveReturn && r.ReturnDueOn < today,
            cancellationToken).ConfigureAwait(false);
        var billed = 0;
        foreach (var replacement in late.OrderBy(r => r.ReturnDueOn).ThenBy(r => r.ReplacementNumber, StringComparer.Ordinal))
        {
            await biller.BillAsync(replacement, force: false, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            billed++;
        }

        return new ScanOverdueResultDto(billed);
    }
}
