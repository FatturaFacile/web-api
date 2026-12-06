// <copyright file="SaveCustomsTaricCodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.CustomsTaric;

/// <summary>
/// Handles <see cref="SaveCustomsTaricCodeCommand"/>.
/// </summary>
/// <param name="codes">The tariff code repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCustomsTaricCodeCommandHandler(IRepository<CustomsTaricCode> codes, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveCustomsTaricCodeCommand, CustomsTaricCodeDto>
{
    /// <inheritdoc/>
    public Task<CustomsTaricCodeDto> Handle(SaveCustomsTaricCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CustomsTaricCode code, SaveCustomsTaricCodeCommand command)
    {
        if (command.Description.HasValue)
        {
            code.Describe(command.Description.Value!);
        }

        if (command.Level.HasValue)
        {
            code.SetLevel(command.Level.Value!);
        }

        if (command.Chapter.HasValue)
        {
            code.SetChapter(command.Chapter.Value!);
        }

        if (command.SupplementaryUnit.HasValue)
        {
            code.SetSupplementaryUnit(command.SupplementaryUnit.Value);
        }

        if (command.DutyRateNotes.HasValue)
        {
            code.SetDutyRateNotes(command.DutyRateNotes.Value);
        }

        if (command.IsActive.HasValue)
        {
            code.SetActive(command.IsActive.Value ?? true);
        }

        if (command.ValidFrom.HasValue || command.ValidTo.HasValue)
        {
            code.SetValidity(command.ValidFrom.Or(code.ValidFrom), command.ValidTo.Or(code.ValidTo));
        }

        if (command.DutyRatePercent.HasValue)
        {
            code.SetDutyRatePercent(command.DutyRatePercent.Value);
        }

        if (command.DutySpecificAmount.HasValue || command.DutySpecificCurrency.HasValue || command.DutySpecificUnit.HasValue)
        {
            code.SetSpecificDuty(
                command.DutySpecificAmount.Or(code.DutySpecificAmount),
                command.DutySpecificCurrency.Or(code.DutySpecificCurrency),
                command.DutySpecificUnit.Or(code.DutySpecificUnit));
        }

        if (command.Measures.HasValue)
        {
            code.SetMeasures((command.Measures.Value ?? []).Select(m =>
                new TaricMeasure(m.Type!, m.GeographicalArea, m.RatePercent, m.ValidFrom, m.ValidTo, m.LegalBase)));
        }
    }

    private async Task<CustomsTaricCodeDto> HandleCoreAsync(SaveCustomsTaricCodeCommand command, CancellationToken cancellationToken)
    {
        CustomsTaricCode code;
        if (command.Id is { } id)
        {
            code = await codes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(CustomsTaricCode), id);
            if (command.Code.HasValue)
            {
                code.Recode(command.Code.Value!);
            }
        }
        else
        {
            code = new CustomsTaricCode(command.Code.Value!);
            await codes.AddAsync(code, cancellationToken).ConfigureAwait(false);
        }

        Apply(code, command);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomsTaricCodeDto>(code);
    }
}
