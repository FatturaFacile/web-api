// <copyright file="UploadExpenseReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="UploadExpenseReceiptCommand"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="items">The line repository.</param>
/// <param name="store">The receipts.</param>
/// <param name="tenants">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UploadExpenseReceiptCommandHandler(
    ExpenseReportBook book,
    ExpenseReportAccess access,
    IRepository<PrjExpenseItem> items,
    IExpenseReceiptStore store,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UploadExpenseReceiptCommand, ExpenseItemDto>
{
    /// <inheritdoc/>
    public Task<ExpenseItemDto> Handle(UploadExpenseReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseItemDto> HandleCoreAsync(UploadExpenseReceiptCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.ReportId, cancellationToken).ConfigureAwait(false);
        access.EnsureCanChange(report);
        var line = (await book.ItemsAsync(report.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault(i => i.Id == request.ItemId) ?? throw ExpenseErrors.ItemNotFound();
        var file = request.File!;
        var previous = line.ReceiptPath;
        var path = $"{tenants.TenantId ?? Guid.Empty:N}/{report.Id:N}/{Guid.CreateVersion7():N}.{ReceiptRules.ExtensionOf(file.FileName)}";
        await store.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);
        line.ReceiptPath = path;
        line.ReceiptOriginalName = ReceiptRules.NameOf(file.FileName);
        items.Update(line);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await store.DeleteAsync(path).ConfigureAwait(false);
            throw;
        }

        if (previous is not null)
        {
            await store.DeleteAsync(previous).ConfigureAwait(false);
        }

        return mapper.Map<ExpenseItemDto>(line);
    }
}
