// <copyright file="EvaluateItalianVatExporterPlafondCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Handles <see cref="EvaluateItalianVatExporterPlafondCommand"/>.
/// </summary>
/// <param name="service">The plafond service.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="publisher">The publisher of the splafonamento notification.</param>
public sealed class EvaluateItalianVatExporterPlafondCommandHandler(ItalianVatExporterPlafondService service, ITenantProvider tenant, IPublisher publisher)
    : IRequestHandler<EvaluateItalianVatExporterPlafondCommand, ItalianVatExporterPlafondDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatExporterPlafondDto> Handle(EvaluateItalianVatExporterPlafondCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatExporterPlafondDto> HandleCoreAsync(EvaluateItalianVatExporterPlafondCommand command, CancellationToken cancellationToken)
    {
        var assessment = await service.AssessAsync(command.Mode, command.AsOf, cancellationToken).ConfigureAwait(false);
        if (assessment.Exceeded)
        {
            await publisher.Publish(new ItalianVatPlafondExceededNotification(tenant.TenantId, assessment), cancellationToken).ConfigureAwait(false);
        }

        return assessment;
    }
}
