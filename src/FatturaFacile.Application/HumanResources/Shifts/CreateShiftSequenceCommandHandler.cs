// <copyright file="CreateShiftSequenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="CreateShiftSequenceCommand"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateShiftSequenceCommandHandler(IRepository<ShiftSequence> sequences, IUnitOfWork unitOfWork) : IRequestHandler<CreateShiftSequenceCommand, ShiftSequenceDto>
{
    /// <inheritdoc/>
    public Task<ShiftSequenceDto> Handle(CreateShiftSequenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftSequenceDto> HandleCoreAsync(CreateShiftSequenceCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Value!.Trim();
        if (await sequences.AnyAsync(x => x.Name == name, cancellationToken).ConfigureAwait(false))
        {
            throw ShiftErrors.SequenceNameExists();
        }

        var sequence = new ShiftSequence
        {
            Name = name,
            Pattern = request.Pattern.Value!,
            Steps = ShiftSteps.Write(request.Steps.Value!),
            SkipHolidays = request.SkipHolidays.Or(fallback: null) ?? false,
            IsActive = request.IsActive.Or(fallback: null) ?? true,
        };
        await sequences.AddAsync(sequence, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftViews.SequenceOf(sequence, []);
    }
}
