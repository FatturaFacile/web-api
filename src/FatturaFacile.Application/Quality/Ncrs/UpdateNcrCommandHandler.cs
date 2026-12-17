// <copyright file="UpdateNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Handles <see cref="UpdateNcrCommand"/>.</summary>
/// <param name="book">The NCR book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateNcrCommandHandler(NcrBook book, IUnitOfWork unitOfWork) : IRequestHandler<UpdateNcrCommand, NcrDto>
{
    /// <inheritdoc />
    public Task<NcrDto> Handle(UpdateNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NcrDto> HandleCoreAsync(UpdateNcrCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        record.Title = request.Title.Value ?? record.Title;
        record.Description = request.Description.HasValue ? request.Description.Value : record.Description;
        record.Severity = request.Severity.Value ?? record.Severity;
        record.AffectedQuantity = request.Quantity.Value ?? record.AffectedQuantity;
        record.Unit = request.Unit.HasValue ? request.Unit.Value : record.Unit;
        record.UnitCost = request.UnitCost.Value ?? record.UnitCost;
        record.CostCurrency = request.Currency.Value?.ToUpperInvariant() ?? record.CostCurrency;
        record.SupplierId = request.SupplierId.HasValue ? request.SupplierId.Value : record.SupplierId;
        record.CustomerId = request.CustomerId.HasValue ? request.CustomerId.Value : record.CustomerId;
        NcrBook.ApplyCosts(record, request);
        await book.RecordAsync(record, "updated", "QI_NCR_UPDATED", cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(record);
    }
}
