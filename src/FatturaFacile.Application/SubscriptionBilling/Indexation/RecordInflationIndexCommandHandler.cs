// <copyright file="RecordInflationIndexCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Handles <see cref="RecordInflationIndexCommand"/> (Laravel "IndexationService::recordIndex"): one value per index and month, the
/// latest recording wins.
/// </summary>
/// <param name="indices">The index values.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordInflationIndexCommandHandler(IRepository<InflationIndex> indices, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordInflationIndexCommand, InflationIndexDto>
{
    /// <inheritdoc/>
    public Task<InflationIndexDto> Handle(RecordInflationIndexCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InflationIndexDto> HandleCoreAsync(RecordInflationIndexCommand command, CancellationToken cancellationToken)
    {
        var type = command.IndexType.Value!;
        var month = DateOnly.ParseExact(command.ReferenceMonth.Value! + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var stored = (await indices.ListAsync(i => i.IndexType == type && i.ReferenceMonth == month, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var index = stored is null ? null : await indices.GetByIdAsync(stored.Id, cancellationToken).ConfigureAwait(false);
        if (index is null)
        {
            index = new InflationIndex(type, month, command.IndexValue.Value!.Value);
            index.AssignTenant(tenants.TenantId);
            await indices.AddAsync(index, cancellationToken).ConfigureAwait(false);
        }

        index.Record(command.IndexValue.Value!.Value, command.BasePeriod.Value, command.Source.Value);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return InflationIndexDto.From(index);
    }
}
