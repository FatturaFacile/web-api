// <copyright file="UpdateRetailPromotionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="UpdateRetailPromotionCommand"/>.</summary>
/// <param name="promotions">The promotions.</param>
/// <param name="writer">The writer.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateRetailPromotionCommandHandler(IRepository<RetailPromotion> promotions, RetailPromotionWriter writer, IMapper mapper)
    : IRequestHandler<UpdateRetailPromotionCommand, RetailPromotionDto>
{
    /// <inheritdoc/>
    public Task<RetailPromotionDto> Handle(UpdateRetailPromotionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RetailPromotionInput Merge(RetailPromotion stored, RetailPromotionInput input, IReadOnlySet<string> sent) => new()
    {
        Code = sent.Contains("code") ? input.Code : stored.Code,
        Name = sent.Contains("name") ? input.Name : stored.Name,
        Type = sent.Contains("type") ? input.Type : stored.Type,
        Value = sent.Contains("value") ? input.Value : Positive(stored.Value),
        ProductId = sent.Contains("product_id") ? input.ProductId : stored.ProductId,
        BuyQuantity = sent.Contains("buy_quantity") ? input.BuyQuantity : stored.BuyQuantity,
        GetQuantity = sent.Contains("get_quantity") ? input.GetQuantity : stored.GetQuantity,
        MinSubtotal = sent.Contains("min_subtotal") ? input.MinSubtotal : stored.MinSubtotal,
        StartsAt = sent.Contains("starts_at") ? input.StartsAt : Utc(stored.StartsAt),
        EndsAt = sent.Contains("ends_at") ? input.EndsAt : Utc(stored.EndsAt),
        Weekdays = sent.Contains("weekdays") ? input.Weekdays : RetailPromotionWeekdays.Parse(stored.Weekdays),
        TimeFrom = sent.Contains("time_from") ? input.TimeFrom : stored.TimeFrom,
        TimeTo = sent.Contains("time_to") ? input.TimeTo : stored.TimeTo,
        Priority = sent.Contains("priority") ? input.Priority : stored.Priority,
        IsStackable = sent.Contains("is_stackable") ? input.IsStackable : stored.IsStackable,
        IsActive = sent.Contains("is_active") ? input.IsActive : stored.IsActive,
    };

    private static decimal? Positive(decimal value) => value > 0m ? value : null;

    private static DateTimeOffset? Utc(DateTime? value) =>
        value is { } at ? new DateTimeOffset(DateTime.SpecifyKind(at, DateTimeKind.Utc)) : null;

    private async Task<RetailPromotionDto> HandleCoreAsync(UpdateRetailPromotionCommand request, CancellationToken cancellationToken)
    {
        var promotion = await promotions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RetailPromotion), request.Id);
        await writer.SaveAsync(promotion, Merge(promotion, request.Input, request.Sent), isNew: false, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RetailPromotionDto>(promotion);
    }
}
