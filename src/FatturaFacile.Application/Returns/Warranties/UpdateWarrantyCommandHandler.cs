// <copyright file="UpdateWarrantyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Handles <see cref="UpdateWarrantyCommand"/> (Laravel "WarrantyService::update"): a void warranty cannot change and the period
/// cannot end before it starts.
/// </summary>
/// <param name="warranties">The warranties.</param>
/// <param name="assembler">The view builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWarrantyCommandHandler(IRepository<Warranty> warranties, WarrantyAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWarrantyCommand, WarrantyDto>
{
    /// <inheritdoc/>
    public Task<WarrantyDto> Handle(UpdateWarrantyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarrantyDto> HandleCoreAsync(UpdateWarrantyCommand command, CancellationToken cancellationToken)
    {
        var warranty = await warranties.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.Warranty();
        if (warranty.IsVoid)
        {
            throw ReturnsErrors.VoidLocked();
        }

        var startsOn = command.StartsOn.Value ?? warranty.StartsOn;
        var endsOn = command.EndsOn.Value ?? warranty.EndsOn;
        if (endsOn < startsOn)
        {
            throw ReturnsErrors.PeriodInvalid();
        }

        warranty.Reschedule(startsOn, endsOn);
        warranty.SetCoverage(
            command.CoverageType.Value ?? warranty.CoverageType,
            command.CoverageTerms.HasValue ? command.CoverageTerms.Value : warranty.CoverageTerms);
        warranties.Update(warranty);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await assembler.BuildAsync([warranty], cancellationToken).ConfigureAwait(false))[0];
    }
}
