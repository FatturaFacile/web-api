// <copyright file="CreateSbcRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// Handles the creation commands of the sales bounded context: the builder applies the Laravel defaults and calculations, the
/// record is stamped with the active tenant and saved with the records the builder changed.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
/// <typeparam name="TEntity">The record the command creates.</typeparam>
/// <typeparam name="TDto">The response type.</typeparam>
/// <param name="builder">The record builder.</param>
/// <param name="records">The record repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateSbcRecordCommandHandler<TCommand, TEntity, TDto>(
    ISbcRecordBuilder<TCommand, TEntity> builder,
    IRepository<TEntity> records,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<TCommand, TDto>
    where TCommand : IRequest<TDto>
    where TEntity : class, IEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Task<TDto> Handle(TCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TDto> HandleCoreAsync(TCommand command, CancellationToken cancellationToken)
    {
        var record = await builder.BuildAsync(command, cancellationToken).ConfigureAwait(false);
        record.AssignTenant(tenants.TenantId);
        await records.AddAsync(record, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TDto>(record);
    }
}
