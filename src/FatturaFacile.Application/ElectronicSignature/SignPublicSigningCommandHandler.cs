// <copyright file="SignPublicSigningCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Handles <see cref="SignPublicSigningCommand"/>. The request is not transactional: a wrong one-time code, which counts an attempt
/// and goes to the audit trail, is saved before the error is raised.
/// </summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="engine">The signing engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignPublicSigningCommandHandler(SigningGate gate, SigningEngine engine, IUnitOfWork unitOfWork)
    : IRequestHandler<SignPublicSigningCommand, SignatureSignResultDto>
{
    /// <inheritdoc/>
    public Task<SignatureSignResultDto> Handle(SignPublicSigningCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureSignResultDto> HandleCoreAsync(SignPublicSigningCommand request, CancellationToken cancellationToken)
    {
        var link = await gate.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var data = request.SignatureData;
        if (string.Equals(request.SignatureMethod, "drawn", StringComparison.Ordinal) && !string.IsNullOrEmpty(data)
            && !data.StartsWith(SignatureDefaults.PngDataUriPrefix, StringComparison.Ordinal))
        {
            data = SignatureDefaults.PngDataUriPrefix + data;
        }

        var identity = request.Identity?
            .Where(pair => !string.IsNullOrEmpty(pair.Value))
            .ToDictionary(pair => pair.Key, pair => pair.Value!, StringComparer.Ordinal);
        var input = new SigningInput(request.ConsentTerms == true, request.ConsentLegal == true, request.SignatureMethod ?? string.Empty, data, request.Otp, identity);
        var result = await engine.SignAsync(link, input, request.Ip, request.UserAgent, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
