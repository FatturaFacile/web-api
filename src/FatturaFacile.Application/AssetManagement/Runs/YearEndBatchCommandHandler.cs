// <copyright file="YearEndBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>
/// Handles <see cref="YearEndBatchCommand"/> (Laravel "DepreciationEngineService::executeYearEndBatch"): the yearly statutory run and the
/// yearly tax run in one transaction; the tax run is never posted to the general ledger.
/// </summary>
/// <param name="engine">The depreciation engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class YearEndBatchCommandHandler(DepreciationEngine engine, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<YearEndBatchCommand, YearEndBatchDto>
{
    /// <inheritdoc/>
    public Task<YearEndBatchDto> Handle(YearEndBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<YearEndBatchDto> HandleCoreAsync(YearEndBatchCommand request, CancellationToken cancellationToken)
    {
        var year = request.Year.Value!.Value;
        var code = year.ToString("D4", CultureInfo.InvariantCulture);
        var statutory = await engine.ExecuteAsync(
            new DepreciationRunRequest(code, "yearly", AssetLedgers.Statutory, SingleAssetId: null, CategoryId: null, new Dictionary<Guid, decimal>(), request.AutoPostToGl.Value ?? true),
            cancellationToken).ConfigureAwait(false);
        var tax = await engine.ExecuteAsync(
            new DepreciationRunRequest(code, "yearly", AssetLedgers.Tax, SingleAssetId: null, CategoryId: null, new Dictionary<Guid, decimal>(), AutoPostToGl: false),
            cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            throw AssetManagementErrors.DepreciationRunExists(code, AssetLedgers.Statutory);
        }

        var civil = AssetFormat.Round2(statutory.Run.TotalDepreciationAmount);
        var fiscal = AssetFormat.Round2(tax.Run.TotalDepreciationAmount);
        return new YearEndBatchDto
        {
            Year = year,
            StatutoryRun = mapper.Map<DepreciationRunDto>(statutory.Run),
            TaxRun = mapper.Map<DepreciationRunDto>(tax.Run),
            CivilTotal = AssetFormat.Money(civil),
            FiscalTotal = AssetFormat.Money(fiscal),
            TemporaryDifference = AssetFormat.Money(fiscal - civil),
            JournalEntryIds = statutory.JournalEntryIds,
        };
    }
}
