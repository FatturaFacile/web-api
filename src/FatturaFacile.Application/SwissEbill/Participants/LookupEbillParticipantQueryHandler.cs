// <copyright file="LookupEbillParticipantQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Participants;

/// <summary>
/// Handles <see cref="LookupEbillParticipantQuery"/>. A gateway failure is answered with 502.
/// </summary>
/// <param name="directory">The participant directory.</param>
public sealed class LookupEbillParticipantQueryHandler(ParticipantDirectory directory)
    : IRequestHandler<LookupEbillParticipantQuery, ParticipantRecord?>
{
    /// <inheritdoc />
    public Task<ParticipantRecord?> Handle(LookupEbillParticipantQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ParticipantRecord?> HandleCoreAsync(LookupEbillParticipantQuery request, CancellationToken cancellationToken)
    {
        var criteria = ParticipantLookupCriteria.Create(request.LookupType ?? string.Empty, request.LookupValue ?? string.Empty)
            ?? throw RequestValidationException.ForField("lookup_value", "The identifier is not valid.");
        try
        {
            return await directory.LookupAsync(criteria, request.ForceRefresh, cancellationToken).ConfigureAwait(false);
        }
        catch (EbillGatewayException exception)
        {
            var code = exception.IsTransient ? EbillErrors.GatewayUnavailable : EbillErrors.GatewayError;
            throw new UpstreamFailureException(code, exception.Message);
        }
    }
}
