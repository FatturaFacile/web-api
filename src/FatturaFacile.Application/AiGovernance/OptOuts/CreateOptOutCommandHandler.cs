// <copyright file="CreateOptOutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Handles <see cref="CreateOptOutCommand"/>: the registration is idempotent, an objection in force is returned as it is.
/// </summary>
/// <param name="service">The opt-out service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOptOutCommandHandler(OptOutService service, IUnitOfWork unitOfWork) : IRequestHandler<CreateOptOutCommand, OptOutDto>
{
    /// <inheritdoc/>
    public Task<OptOutDto> Handle(CreateOptOutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OptOutDto> HandleCoreAsync(CreateOptOutCommand command, CancellationToken cancellationToken)
    {
        var optOut = await service.RegisterAsync(command.SubjectType!, command.SubjectId!.Value, command.Reason, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OptOutDto.From(optOut);
    }
}
