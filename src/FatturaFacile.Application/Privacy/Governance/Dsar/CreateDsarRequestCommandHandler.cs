// <copyright file="CreateDsarRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Handles <see cref="CreateDsarRequestCommand"/> (Laravel "DsarService::create"). The number counts the requests of the
/// tenant received in the same year, as Laravel does: two simultaneous requests can collide on the unique number.
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class CreateDsarRequestCommandHandler(IRepository<DsarRequest> requests, IDateTimeProvider clock, IUnitOfWork unitOfWork, DsarRequestAssembler assembler)
    : IRequestHandler<CreateDsarRequestCommand, DsarRequestDto>
{
    /// <inheritdoc/>
    public Task<DsarRequestDto> Handle(CreateDsarRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DsarRequestDto> HandleCoreAsync(CreateDsarRequestCommand command, CancellationToken cancellationToken)
    {
        var receivedAt = command.ReceivedAt ?? clock.UtcNow;
        var prefix = $"DSAR-{receivedAt.Year.ToString(CultureInfo.InvariantCulture)}-";
        var count = await requests.CountAsync(r => r.RequestNumber.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        var dsar = new DsarRequest(
            prefix + (count + 1).ToString("D4", CultureInfo.InvariantCulture),
            command.SubjectType!,
            command.SubjectEmail!,
            command.SubjectFullName!,
            command.RequestType!,
            receivedAt);
        dsar.LinkSubject(command.SubjectEntityId);
        dsar.SetAuditNotes(command.AuditNotes);
        await requests.AddAsync(dsar, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Assemble(dsar);
    }
}
