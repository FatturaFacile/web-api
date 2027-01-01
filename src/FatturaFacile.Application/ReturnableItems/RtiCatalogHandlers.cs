// <copyright file="RtiCatalogHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using MediatR;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Container types and demurrage rules.</summary>
/// <param name="types">Container types of the company.</param>
/// <param name="rules">Free-days rules to choose from.</param>
/// <param name="units">Serialized units of the company.</param>
/// <param name="movements">Custody movements of the company.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="calendar">Calendar of the company.</param>
public sealed class RtiCatalogHandlers(
    IRepository<RtiContainerType> types,
    IRepository<RtiDemurrageRule> rules,
    IRepository<RtiSerializedUnit> units,
    IRepository<RtiCustodyMovement> movements,
    RtiViews views,
    ITenantCalendar calendar)
    : IRequestHandler<ListRtiContainerTypesQuery, GridPagedResult<RtiContainerTypeDto>>,
    IRequestHandler<GetRtiContainerTypeQuery, RtiContainerTypeDto>,
    IRequestHandler<SaveRtiContainerTypeCommand, RtiContainerTypeDto>,
    IRequestHandler<DeleteRtiContainerTypeCommand, bool>,
    IRequestHandler<ListRtiRulesQuery, GridPagedResult<RtiRuleDto>>,
    IRequestHandler<GetRtiRuleQuery, RtiRuleDto>,
    IRequestHandler<ResolveRtiTermsQuery, DemurrageTerms>,
    IRequestHandler<SaveRtiRuleCommand, RtiRuleDto>,
    IRequestHandler<DeleteRtiRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<RtiContainerTypeDto>> Handle(ListRtiContainerTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = types.Query();
        if (!string.IsNullOrEmpty(request.Category))
        {
            query = query.Where(t => t.Category == request.Category);
        }

        if (!string.IsNullOrEmpty(request.TrackingMode))
        {
            query = query.Where(t => t.TrackingMode == request.TrackingMode);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(t => t.IsActive == active);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(t => t.Code.Contains(request.Search) || t.Name.Contains(request.Search));
        }

        return views.PageAsync(query.OrderBy(t => t.Code), request.Page, request.PerPage, RtiContainerTypeDto.From, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiContainerTypeDto> Handle(GetRtiContainerTypeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiContainerTypeDto> Handle(SaveRtiContainerTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRtiContainerTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<RtiRuleDto>> Handle(ListRtiRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = rules.Query();
        if (request.ContainerTypeId is { } typeId)
        {
            query = query.Where(r => r.ContainerTypeId == typeId);
        }

        if (!string.IsNullOrEmpty(request.CounterpartyType))
        {
            query = query.Where(r => r.CounterpartyType == request.CounterpartyType);
        }

        if (request.CounterpartyId is { } party)
        {
            query = query.Where(r => r.CounterpartyId == party);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(r => r.IsActive == active);
        }

        return views.PageAsync(query.OrderBy(r => r.CounterpartyType).ThenByDescending(r => r.ValidFrom), request.Page, request.PerPage, RtiRuleDto.From, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiRuleDto> Handle(GetRtiRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DemurrageTerms> Handle(ResolveRtiTermsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiRuleDto> Handle(SaveRtiRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRtiRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RtiDemurrageRule> RuleAsync(Guid id, CancellationToken cancellationToken) =>
        await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("RULE_NOT_FOUND");

    private async Task<bool> InUseAsync(Guid typeId, CancellationToken cancellationToken) =>
        await units.AnyAsync(u => u.ContainerTypeId == typeId, cancellationToken).ConfigureAwait(false)
        || await movements.AnyAsync(m => m.ContainerTypeId == typeId, cancellationToken).ConfigureAwait(false);

    private async Task<RtiContainerTypeDto> HandleCoreAsync(GetRtiContainerTypeQuery request, CancellationToken cancellationToken) =>
        RtiContainerTypeDto.From(await views.TypeAsync(request.Id, cancellationToken).ConfigureAwait(false));

    private async Task<RtiContainerTypeDto> HandleCoreAsync(SaveRtiContainerTypeCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var type = request.Id is { } id ? await views.TypeAsync(id, cancellationToken).ConfigureAwait(false) : new RtiContainerType();
        var code = input.Code ?? type.Code;
        if (await types.AnyAsync(t => t.Code == code && t.Id != type.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("code", "The code has already been taken.");
        }

        if (request.Id is not null && input.TrackingMode is { } mode && !string.Equals(mode, type.TrackingMode, StringComparison.Ordinal) && await InUseAsync(type.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RtiViolations.Rule("TYPE_IN_USE", ("container_type", type.Code));
        }

        type.Code = code;
        type.Name = input.Name ?? type.Name;
        type.Description = input.Description ?? type.Description;
        type.Category = input.Category ?? type.Category;
        type.TrackingMode = input.TrackingMode ?? type.TrackingMode;
        type.PoolProvider = input.PoolProvider?.ToUpperInvariant() ?? type.PoolProvider;
        type.TareWeightKg = input.TareWeightKg ?? type.TareWeightKg;
        type.CapacityLiters = input.CapacityLiters ?? type.CapacityLiters;
        type.DimensionsCm = input.DimensionsCm ?? type.DimensionsCm;
        type.ReplacementValue = input.ReplacementValue ?? type.ReplacementValue;
        type.DepositAmount = input.DepositAmount ?? type.DepositAmount;
        type.Currency = input.Currency?.ToUpperInvariant() ?? type.Currency;
        type.DefaultFreeDays = input.DefaultFreeDays ?? type.DefaultFreeDays;
        type.DefaultDailyDemurrageRate = input.DefaultDailyDemurrageRate ?? type.DefaultDailyDemurrageRate;
        type.BillingCycle = input.BillingCycle ?? type.BillingCycle;
        type.RequiresSanitationOnReturn = input.RequiresSanitationOnReturn ?? type.RequiresSanitationOnReturn;
        type.MaxUsesBeforeSanitation = input.MaxUsesBeforeSanitation ?? type.MaxUsesBeforeSanitation;
        type.RequiresPeriodicInspection = input.RequiresPeriodicInspection ?? type.RequiresPeriodicInspection;
        type.InspectionIntervalMonths = input.InspectionIntervalMonths ?? type.InspectionIntervalMonths;
        type.IsActive = input.IsActive ?? type.IsActive;
        if (type.RequiresPeriodicInspection && type.InspectionIntervalMonths is null)
        {
            throw RtiViolations.Rule("INSPECTION_INTERVAL_REQUIRED");
        }

        if (!type.RequiresPeriodicInspection)
        {
            type.InspectionIntervalMonths = null;
        }

        if (request.Id is null)
        {
            await types.AddAsync(type, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            types.Update(type);
        }

        return RtiContainerTypeDto.From(type);
    }

    private async Task<bool> HandleCoreAsync(DeleteRtiContainerTypeCommand request, CancellationToken cancellationToken)
    {
        var type = await views.TypeAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await InUseAsync(type.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RtiViolations.Rule("TYPE_IN_USE", ("container_type", type.Code));
        }

        foreach (var rule in await rules.ListAsync(r => r.ContainerTypeId == type.Id, cancellationToken).ConfigureAwait(false))
        {
            rules.Remove(rule);
        }

        types.Remove(type);
        return true;
    }

    private async Task<RtiRuleDto> HandleCoreAsync(GetRtiRuleQuery request, CancellationToken cancellationToken) =>
        RtiRuleDto.From(await RuleAsync(request.Id, cancellationToken).ConfigureAwait(false));

    private async Task<DemurrageTerms> HandleCoreAsync(ResolveRtiTermsQuery request, CancellationToken cancellationToken)
    {
        var type = await views.TypeAsync(request.ContainerTypeId, cancellationToken).ConfigureAwait(false);
        var on = request.On ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var set = await rules.ListAsync(r => r.CounterpartyType == request.CounterpartyType && r.IsActive, cancellationToken).ConfigureAwait(false);
        return DemurrageRuleResolver.Resolve(set, type, request.CounterpartyType, request.CounterpartyId, on);
    }

    private async Task<RtiRuleDto> HandleCoreAsync(SaveRtiRuleCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var rule = request.Id is { } id ? await RuleAsync(id, cancellationToken).ConfigureAwait(false) : new RtiDemurrageRule();
        if (input.RtiContainerTypeId is { } typeId)
        {
            _ = await views.TypeAsync(typeId, cancellationToken).ConfigureAwait(false);
        }

        _ = await views.ContactAsync(input.CounterpartyId, "counterparty_id", cancellationToken).ConfigureAwait(false);
        rule.ContainerTypeId = input.RtiContainerTypeId ?? rule.ContainerTypeId;
        rule.CounterpartyType = input.CounterpartyType ?? rule.CounterpartyType;
        rule.CounterpartyId = input.CounterpartyId ?? rule.CounterpartyId;
        rule.FreeDays = input.FreeDays ?? rule.FreeDays;
        rule.DailyDemurrageRate = input.DailyDemurrageRate ?? rule.DailyDemurrageRate;
        rule.GracePeriodDays = input.GracePeriodDays ?? rule.GracePeriodDays;
        rule.BuyoutThresholdDays = input.BuyoutThresholdDays ?? rule.BuyoutThresholdDays;
        rule.ReplacementUnitPrice = input.ReplacementUnitPrice ?? rule.ReplacementUnitPrice;
        rule.Currency = input.Currency?.ToUpperInvariant() ?? rule.Currency;
        rule.ValidFrom = input.ValidFrom ?? rule.ValidFrom;
        rule.ValidTo = input.ValidTo ?? rule.ValidTo;
        rule.IsActive = input.IsActive ?? rule.IsActive;
        if (rule.ValidTo < rule.ValidFrom)
        {
            throw RtiViolations.Rule("RULE_WINDOW_INVALID");
        }

        if (rule.BuyoutThresholdDays <= rule.FreeDays + rule.GracePeriodDays)
        {
            throw RtiViolations.Rule("BUYOUT_BEFORE_FREE_DAYS");
        }

        if (request.Id is null)
        {
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rules.Update(rule);
        }

        return RtiRuleDto.From(rule);
    }

    private async Task<bool> HandleCoreAsync(DeleteRtiRuleCommand request, CancellationToken cancellationToken)
    {
        rules.Remove(await RuleAsync(request.Id, cancellationToken).ConfigureAwait(false));
        return true;
    }
}
