// <copyright file="UpdateReasonCodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Handles <see cref="UpdateReasonCodeCommand"/> (Laravel "ReturnsSettingsService::updateReason").
/// </summary>
/// <param name="reasons">The reason codes.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateReasonCodeCommandHandler(IRepository<ReturnReasonCode> reasons, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateReasonCodeCommand, ReasonCodeDto>
{
    /// <inheritdoc/>
    public Task<ReasonCodeDto> Handle(UpdateReasonCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReasonCodeDto> HandleCoreAsync(UpdateReasonCodeCommand command, CancellationToken cancellationToken)
    {
        var reason = await reasons.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.Reason();
        reason.Set(command.Label.Value ?? reason.Label, command.IsDefect.Value ?? reason.IsDefect, command.IsActive.Value ?? reason.IsActive);
        reasons.Update(reason);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReasonCodeDto.From(reason);
    }
}
