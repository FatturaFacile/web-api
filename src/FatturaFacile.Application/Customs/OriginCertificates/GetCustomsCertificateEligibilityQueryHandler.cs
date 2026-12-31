// <copyright file="GetCustomsCertificateEligibilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using MediatR;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Handles <see cref="GetCustomsCertificateEligibilityQuery"/>.</summary>
/// <param name="evaluator">The origin evaluation.</param>
public sealed class GetCustomsCertificateEligibilityQueryHandler(CustomsCertificateEvaluator evaluator)
    : IRequestHandler<GetCustomsCertificateEligibilityQuery, CustomsCertificateEligibilityDto>
{
    /// <inheritdoc/>
    public Task<CustomsCertificateEligibilityDto> Handle(GetCustomsCertificateEligibilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsCertificateEligibilityDto> HandleCoreAsync(GetCustomsCertificateEligibilityQuery request, CancellationToken cancellationToken)
    {
        var source = await evaluator.EvaluateAsync(request.InvoiceId!.Value, cancellationToken).ConfigureAwait(false);
        var lines = CustomsCertificateRules.Propose(source.Items, source.Evaluation.ExporterCountry, new Dictionary<Guid, CustomsCertificateLineInput>());
        return new CustomsCertificateEligibilityDto(
            CustomsCertificateEvaluator.Present(source.Evaluation),
            [.. CustomsOriginCertificateTypes.All.Where(t => CustomsCertificateRules.Allows(t, source.Evaluation))],
            lines,
            lines.Count(l => l.HsCode is null));
    }
}
