// <copyright file="UnmaskPiiCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Pii;

/// <summary>
/// Handles <see cref="UnmaskPiiCommand"/>: an unknown record or field is a 404; every disclosure is audited with its
/// justification, never with the value.
/// </summary>
/// <param name="reader">The personal data reader.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnmaskPiiCommandHandler(IPiiFieldReader reader, ISecurityAuditWriter audit, IUnitOfWork unitOfWork)
    : IRequestHandler<UnmaskPiiCommand, UnmaskedPiiDto>
{
    /// <inheritdoc/>
    public Task<UnmaskedPiiDto> Handle(UnmaskPiiCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UnmaskedPiiDto> HandleCoreAsync(UnmaskPiiCommand request, CancellationToken cancellationToken)
    {
        var value = await reader.ReadAsync(request.EntityType!, request.EntityId!, request.Field!, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(request.EntityType!, request.EntityId!);
        var reason = $"{request.EntityType}/{request.EntityId}/{request.Field}: {request.Justification}";
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.PiiUnmasked, Reason = reason }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new UnmaskedPiiDto(value);
    }
}
