// <copyright file="TransmitIntrastatDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Handles <see cref="TransmitIntrastatDeclarationCommand"/>: only a validated declaration without issues is sent. A channel that
/// returns a protocol marks it as submitted; one that only drops the file leaves it validated until the protocol is recorded.
/// </summary>
/// <param name="store">The declarations.</param>
/// <param name="transmissions">The transmissions, to add one.</param>
/// <param name="channels">The transmission channels.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransmitIntrastatDeclarationCommandHandler(
    IntrastatDeclarationStore store,
    IRepository<IntrastatTransmission> transmissions,
    IEnumerable<IIntrastatTransmissionChannel> channels,
    IMapper mapper,
    IDateTimeProvider clock,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<TransmitIntrastatDeclarationCommand, IntrastatTransmissionDto>
{
    private const int DetailMax = 500;

    /// <inheritdoc/>
    public Task<IntrastatTransmissionDto> Handle(TransmitIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Truncate(string text) => text.Length > DetailMax ? text[..DetailMax] : text;

    private async Task<IntrastatTransmissionDto> HandleCoreAsync(TransmitIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(declaration.Status, IntrastatDeclarationStatuses.Validated, StringComparison.Ordinal))
        {
            throw IntrastatErrors.DeclarationNotValidated();
        }

        var lines = await store.LinesOfAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        var issues = IntrastatDeclarationValidator.Check(declaration, lines);
        if (issues.Count > 0)
        {
            throw IntrastatDeclarationValidator.ToException(issues);
        }

        var code = request.TransmissionChannel.Value ?? IntrastatTransmissionChannels.Sandbox;
        var channel = channels.FirstOrDefault(c => string.Equals(c.Code, code, StringComparison.Ordinal))
            ?? throw IntrastatErrors.ChannelUnavailable();
        var now = clock.UtcNow;
        var file = IntrastatFileBuilder.Build([new IntrastatFileDeclaration(declaration, lines)], request.File, DateOnly.FromDateTime(now));
        var attempt = new IntrastatTransmission
        {
            DeclarationId = declaration.Id,
            Channel = channel.Name,
            FileName = file.FileName,
            ContentSha256 = file.Sha256,
            AttemptedAt = now,
            AttemptedBy = currentUser.UserId,
        };

        IntrastatTransmissionReceipt receipt;
        try
        {
            receipt = await channel.TransmitAsync(file.FileName, file.Content, cancellationToken).ConfigureAwait(false);
        }
        catch (UpstreamFailureException exception)
        {
            attempt.Status = IntrastatTransmissionStatuses.Failed;
            attempt.Detail = Truncate(exception.Message);
            await transmissions.AddAsync(attempt, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw;
        }

        attempt.Status = receipt.ProtocolNumber is null ? IntrastatTransmissionStatuses.Delivered : IntrastatTransmissionStatuses.Sent;
        attempt.ProtocolNumber = receipt.ProtocolNumber;
        attempt.Detail = Truncate(receipt.Detail);
        declaration.LastExportFileName = file.FileName;
        declaration.LastExportedAt = now;
        if (receipt.ProtocolNumber is not null)
        {
            declaration.Status = IntrastatDeclarationStatuses.Submitted;
            declaration.ProtocolNumber = receipt.ProtocolNumber;
            declaration.SubmittedAt = now;
            declaration.SubmittedBy = currentUser.UserId;
        }

        await transmissions.AddAsync(attempt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntrastatTransmissionDto>(attempt);
    }
}
