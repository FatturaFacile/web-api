// <copyright file="DeleteSignatureProviderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Handles <see cref="DeleteSignatureProviderCommand"/>. The templates that pointed to the configuration fall back to the default
/// one (the reference is cleared), and the stored certificate is removed.
/// </summary>
/// <param name="configs">The provider configurations.</param>
/// <param name="envelopes">The envelopes.</param>
/// <param name="templates">The templates.</param>
/// <param name="storage">The file storage.</param>
public sealed class DeleteSignatureProviderCommandHandler(
    IRepository<SignatureProviderConfig> configs,
    IRepository<SignatureEnvelope> envelopes,
    IRepository<SignatureTemplate> templates,
    SignatureStorage storage)
    : IRequestHandler<DeleteSignatureProviderCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSignatureProviderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSignatureProviderCommand request, CancellationToken cancellationToken)
    {
        var config = await configs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.ProviderConfigNotFound();
        var id = config.Id;
        string[] openStatuses = [SignatureEnvelopeStatuses.Draft, SignatureEnvelopeStatuses.Pending, SignatureEnvelopeStatuses.PartiallySigned];
        if (await envelopes.AnyAsync(e => e.ProviderConfigId == id && openStatuses.Contains(e.Status), cancellationToken).ConfigureAwait(false))
        {
            throw SignatureErrors.ProviderInUse();
        }

        foreach (var template in await templates.ListAsync(t => t.ProviderConfigId == id, cancellationToken).ConfigureAwait(false))
        {
            template.ProviderConfigId = null;
            templates.Update(template);
        }

        await storage.DeleteAsync(config.CertificatePath).ConfigureAwait(false);
        configs.Remove(config);
        return Unit.Value;
    }
}
