// <copyright file="GetAcademyProgressQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using MediatR;

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// Handles <see cref="GetAcademyProgressQuery"/>.
/// </summary>
/// <param name="learner">The caller.</param>
/// <param name="reader">The progress reader.</param>
public sealed class GetAcademyProgressQueryHandler(AcademyLearner learner, AcademyProgressReader reader)
    : IRequestHandler<GetAcademyProgressQuery, AcademyProgressDto>
{
    /// <inheritdoc/>
    public Task<AcademyProgressDto> Handle(GetAcademyProgressQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.ReadAsync(learner.RequireTenantId(), learner.RequireUserId(), learner.Locale(request.Locale), cancellationToken);
    }
}
