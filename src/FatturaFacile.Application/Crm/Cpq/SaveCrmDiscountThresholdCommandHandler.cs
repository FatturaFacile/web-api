// <copyright file="SaveCrmDiscountThresholdCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="SaveCrmDiscountThresholdCommand"/>.</summary>
/// <param name="thresholds">The thresholds.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmDiscountThresholdCommandHandler(
    IRepository<CrmDiscountThreshold> thresholds,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmDiscountThresholdCommand, CrmDiscountThresholdDto>
{
    /// <inheritdoc/>
    public Task<CrmDiscountThresholdDto> Handle(SaveCrmDiscountThresholdCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmDiscountThresholdDto> HandleCoreAsync(SaveCrmDiscountThresholdCommand request, CancellationToken cancellationToken)
    {
        var threshold = request.Id is { } id
            ? await thresholds.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmDiscountThreshold), id)
            : new CrmDiscountThreshold();
        threshold.FromDiscountPercent = request.FromDiscountPercent ?? threshold.FromDiscountPercent;
        threshold.ApproverRole = request.ApproverRole ?? threshold.ApproverRole;
        var key = threshold.Id;
        var from = threshold.FromDiscountPercent;
        if (await thresholds.AnyAsync(t => t.Id != key && t.FromDiscountPercent == from, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("crm_threshold_exists", "from_discount_percent", "A threshold already starts at this discount.");
        }

        if (request.Id is null)
        {
            await thresholds.AddAsync(threshold, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            thresholds.Update(threshold);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmDiscountThresholdDto.From(threshold);
    }
}
