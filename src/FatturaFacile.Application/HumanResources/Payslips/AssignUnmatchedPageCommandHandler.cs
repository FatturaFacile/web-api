// <copyright file="AssignUnmatchedPageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Handles <see cref="AssignUnmatchedPageCommand"/>.</summary>
/// <param name="batches">The batches.</param>
/// <param name="payslips">The payslip access.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="splitter">The PDF splitter.</param>
/// <param name="store">The file store.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignUnmatchedPageCommandHandler(
    IRepository<PayslipSplitBatch> batches,
    PayslipAccess payslips,
    PayslipPublisher publisher,
    IPayslipPdfSplitter splitter,
    IHrDocumentFileStore store,
    HrAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<AssignUnmatchedPageCommand, DocumentDeliveryDto>
{
    /// <inheritdoc/>
    public Task<DocumentDeliveryDto> Handle(AssignUnmatchedPageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentDeliveryDto> HandleCoreAsync(AssignUnmatchedPageCommand request, CancellationToken cancellationToken)
    {
        await payslips.RequireSensitiveAsync(cancellationToken).ConfigureAwait(false);
        var batch = await payslips.BatchAsync(request.BatchId, cancellationToken).ConfigureAwait(false);
        var page = request.Page.Value!.Value;
        var pending = payslips.Unmatched(batch);
        if (!pending.Any(x => x.Page == page))
        {
            throw HrErrors.PayslipPageNotPending();
        }

        var source = await store.ReadAsync(batch.SourcePath, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.DocumentFileMissing();
        var content = splitter.ExtractPages(source, [page]);
        var employeeId = request.EmployeeId.Value!.Value;
        var stored = new List<string>();
        try
        {
            var delivery = await publisher.PublishAsync(batch, employeeId, "manual", content, stored, cancellationToken).ConfigureAwait(false);
            batch.MatchedPages++;
            payslips.SetUnmatched(batch, [.. pending.Where(x => x.Page != page)]);
            batches.Update(batch);
            var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_id"] = employeeId, ["page"] = page };
            await audit.AppendAsync("HR_PAYSLIP_PAGE_ASSIGNED", nameof(PayslipSplitBatch), batch.Id, details, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return mapper.Map<DocumentDeliveryDto>(delivery);
        }
        catch
        {
            await publisher.DiscardAsync(stored).ConfigureAwait(false);
            throw;
        }
    }
}
