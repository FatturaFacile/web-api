// <copyright file="UpdateNumberingSeriesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Handles <see cref="UpdateNumberingSeriesCommand"/> (Laravel "NumberingSeriesService::update"): a series that already handed
/// out a number refuses a new prefix or padding and a next number lower than the current one (numbers are never reused);
/// moving the next number forward stays possible.
/// </summary>
/// <param name="series">The numbering series repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateNumberingSeriesCommandHandler(IRepository<DocumentSequence> series, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateNumberingSeriesCommand, NumberingSeriesDto>
{
    /// <inheritdoc/>
    public Task<NumberingSeriesDto> Handle(UpdateNumberingSeriesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NumberingSeriesDto> HandleCoreAsync(UpdateNumberingSeriesCommand command, CancellationToken cancellationToken)
    {
        var sequence = await series.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DocumentSequence), command.Id);
        var prefix = command.Prefix.Or(sequence.Prefix)!;
        var padding = command.Padding.Or(sequence.Padding) ?? sequence.Padding;
        var next = command.NextNumber.Or(sequence.NextNumber) ?? sequence.NextNumber;
        var reformatted = !string.Equals(prefix, sequence.Prefix, StringComparison.Ordinal) || padding != sequence.Padding;
        var changed = reformatted || next != sequence.NextNumber;
        if (sequence.InUse && (reformatted || next < sequence.NextNumber))
        {
            throw new BusinessRuleViolationException(
                "numbering_series_in_use",
                "A numbering series that already handed out a number cannot be changed.");
        }

        if (changed)
        {
            sequence.Configure(prefix, padding);
            sequence.StartAt(next);
            series.Update(sequence);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<NumberingSeriesDto>(sequence);
    }
}
