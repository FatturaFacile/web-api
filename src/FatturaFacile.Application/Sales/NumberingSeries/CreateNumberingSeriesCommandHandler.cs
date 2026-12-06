// <copyright file="CreateNumberingSeriesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Handles <see cref="CreateNumberingSeriesCommand"/> (Laravel "NumberingSeriesService::create").
/// </summary>
/// <param name="series">The numbering series repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateNumberingSeriesCommandHandler(
    IRepository<DocumentSequence> series,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateNumberingSeriesCommand, NumberingSeriesDto>
{
    /// <inheritdoc/>
    public Task<NumberingSeriesDto> Handle(CreateNumberingSeriesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NumberingSeriesDto> HandleCoreAsync(CreateNumberingSeriesCommand command, CancellationToken cancellationToken)
    {
        var type = command.DocumentType.Value!;
        var prefix = command.Prefix.IsFilled() ? command.Prefix.Value! : DocumentTypes.DefaultPrefix(type);
        var sequence = new DocumentSequence(type, command.FiscalYear.Value!.Value, prefix, command.Padding.Value ?? DocumentSequence.DefaultPadding);
        sequence.AssignTenant(tenants.TenantId);
        if (command.NextNumber.Value is { } next)
        {
            sequence.StartAt(next);
        }

        await series.AddAsync(sequence, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<NumberingSeriesDto>(sequence);
    }
}
