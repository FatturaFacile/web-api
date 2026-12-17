// <copyright file="OpenNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Handles <see cref="OpenNcrCommand"/>.</summary>
/// <param name="book">The NCR book.</param>
/// <param name="register">The non-conformity register.</param>
/// <param name="holds">The quarantine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OpenNcrCommandHandler(NcrBook book, NonconformityBook register, NcrHolds holds, IUnitOfWork unitOfWork) : IRequestHandler<OpenNcrCommand, NcrDto>
{
    private const string DefaultCurrency = "CHF";

    /// <inheritdoc />
    public Task<NcrDto> Handle(OpenNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NcrDto> HandleCoreAsync(OpenNcrCommand request, CancellationToken cancellationToken)
    {
        var record = new QualityNonconformity
        {
            Title = request.Title.Value!,
            Description = request.Description.Value,
            Source = NcrVocabulary.SourceOf(request.SourceType.Value!),
            Severity = request.Severity.Value!,
            InspectionId = request.InspectionId.Value,
            ProductId = request.ProductId.Value,
            StockLotId = request.LotId.Value,
            LotNumber = request.LotCode.Value,
            SerialNumber = request.SerialNumber.Value,
            SupplierId = request.SupplierId.Value,
            CustomerId = request.CustomerId.Value,
            ContactId = request.SupplierId.Value ?? request.CustomerId.Value,
            AffectedQuantity = request.Quantity.Value,
            Unit = request.Unit.Value,
            OriginLocationId = request.OriginLocationId.Value,
            UnitCost = request.UnitCost.Value ?? 0m,
            CostCurrency = request.Currency.Value?.ToUpperInvariant() ?? DefaultCurrency,
            DetectedAt = await register.TodayAsync(cancellationToken).ConfigureAwait(false),
            DetectedBy = register.UserId,
        };
        record.EnsureIdentity();
        await register.RegisterAsync(record, cancellationToken).ConfigureAwait(false);
        await holds.QuarantineAsync(record, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(record);
    }
}
