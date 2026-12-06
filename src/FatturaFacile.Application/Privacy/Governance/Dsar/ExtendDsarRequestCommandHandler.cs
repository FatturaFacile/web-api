// <copyright file="ExtendDsarRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Handles <see cref="ExtendDsarRequestCommand"/> (Laravel "DsarService::extend").
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class ExtendDsarRequestCommandHandler(IRepository<DsarRequest> requests, IUnitOfWork unitOfWork, DsarRequestAssembler assembler)
    : IRequestHandler<ExtendDsarRequestCommand, DsarRequestDto>
{
    /// <inheritdoc/>
    public Task<DsarRequestDto> Handle(ExtendDsarRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DsarRequestDto> HandleCoreAsync(ExtendDsarRequestCommand command, CancellationToken cancellationToken)
    {
        var dsar = await requests.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DsarRequest), command.Id);
        dsar.Extend(command.Days!.Value, command.Justification!);
        requests.Update(dsar);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Assemble(dsar);
    }
}
