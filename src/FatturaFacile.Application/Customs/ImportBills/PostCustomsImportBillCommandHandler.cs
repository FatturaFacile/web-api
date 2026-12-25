// <copyright file="PostCustomsImportBillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Assessments;
using FatturaFacile.Domain.Customs;
using MediatR;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Handles <see cref="PostCustomsImportBillCommand"/>.</summary>
/// <param name="store">The bills.</param>
/// <param name="gate">The finance gate.</param>
/// <param name="poster">The posting.</param>
/// <param name="user">The caller.</param>
public sealed class PostCustomsImportBillCommandHandler(CustomsImportBillStore store, CustomsFinanceGate gate, CustomsImportBillPoster poster, ICurrentUserService user)
    : IRequestHandler<PostCustomsImportBillCommand, CustomsImportBillDto>
{
    /// <inheritdoc/>
    public Task<CustomsImportBillDto> Handle(PostCustomsImportBillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsImportBillDto> HandleCoreAsync(PostCustomsImportBillCommand request, CancellationToken cancellationToken)
    {
        var bill = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await gate.RequireAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(bill.Status, CustomsImportBillStatuses.Posted, StringComparison.Ordinal))
        {
            bill.JournalEntryId = await poster.PostAsync(bill, user.UserId, cancellationToken).ConfigureAwait(false);
            bill.Status = CustomsImportBillStatuses.Posted;
        }

        return store.Present(bill);
    }
}
