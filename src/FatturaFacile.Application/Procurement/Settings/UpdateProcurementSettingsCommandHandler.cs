// <copyright file="UpdateProcurementSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// Applies the fields that were sent to the settings of the tenant (Laravel "ProcurementSettingsService::update").
/// </summary>
/// <param name="service">The settings service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateProcurementSettingsCommandHandler(ProcurementSettingsService service, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProcurementSettingsCommand, ProcurementSettingsDto>
{
    /// <inheritdoc />
    public Task<ProcurementSettingsDto> Handle(UpdateProcurementSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ProcurementSettingsChange Change(ProcurementSettingsInput input) => new()
    {
        OverReceiptTolerancePercent = input.OverReceiptTolerancePercent.Value,
        UnderReceiptTolerancePercent = input.UnderReceiptTolerancePercent.Value,
        PriceTolerancePercent = input.PriceTolerancePercent.Value,
        PriceToleranceAmount = input.PriceToleranceAmount.Value,
        BlockInvoiceOnMismatch = input.BlockInvoiceOnMismatch.Value,
        LandedCostClearingAccountCode = ProcurementInputs.Text(input.LandedCostClearingAccountCode.Value),
        BudgetEnforcementPolicy = ProcurementInputs.Text(input.BudgetEnforcementPolicy.Value),
        AutoGeneratePurchaseSuggestions = input.AutoGeneratePurchaseSuggestions.Value,
        AutoConvertSuggestionsToDraftPo = input.AutoConvertSuggestionsToDraftPo.Value,
        UseForecastDemand = input.UseForecastDemand.Value,
        ForecastExtraCoverDays = input.ForecastExtraCoverDays.Value,
        NcrPenaltyMinor = input.NcrPenaltyMinor.Value,
        NcrPenaltyMajor = input.NcrPenaltyMajor.Value,
        NcrPenaltyCritical = input.NcrPenaltyCritical.Value,
    };

    private async Task<ProcurementSettingsDto> HandleCoreAsync(UpdateProcurementSettingsCommand request, CancellationToken cancellationToken)
    {
        var current = await service.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        current.Apply(Change(request.Input));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ProcurementSettingsPresenter.Map(current);
    }
}
