// <copyright file="CreateSafetyDataSheetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Handles <see cref="CreateSafetyDataSheetCommand"/> (the legacy "SafetyDataSheetController::store").
/// </summary>
/// <param name="sheets">The safety data sheets.</param>
public sealed class CreateSafetyDataSheetCommandHandler(IRepository<SafetyDataSheet> sheets)
    : IRequestHandler<CreateSafetyDataSheetCommand, SafetyDataSheetDto>
{
    /// <inheritdoc/>
    public Task<SafetyDataSheetDto> Handle(CreateSafetyDataSheetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SafetyDataSheetDto> HandleCoreAsync(CreateSafetyDataSheetCommand command, CancellationToken cancellationToken)
    {
        var sheet = new SafetyDataSheet(command.ProductId.Value!.Value, command.Language.Value!, command.Title.Value!);
        await sheets.AddAsync(sheet, cancellationToken).ConfigureAwait(false);
        return SafetyDataSheetDto.From(sheet, current: null);
    }
}
