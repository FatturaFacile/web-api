// <copyright file="VerifyDsarIdentityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Handles <see cref="VerifyDsarIdentityCommand"/> (Laravel "DsarService::verifyIdentity").
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class VerifyDsarIdentityCommandHandler(IRepository<DsarRequest> requests, IDateTimeProvider clock, IUnitOfWork unitOfWork, DsarRequestAssembler assembler)
    : IRequestHandler<VerifyDsarIdentityCommand, DsarRequestDto>
{
    /// <inheritdoc/>
    public Task<DsarRequestDto> Handle(VerifyDsarIdentityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DsarRequestDto> HandleCoreAsync(VerifyDsarIdentityCommand command, CancellationToken cancellationToken)
    {
        var dsar = await requests.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DsarRequest), command.Id);
        dsar.VerifyIdentity(command.Method!, clock.UtcNow);
        requests.Update(dsar);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Assemble(dsar);
    }
}
