// <copyright file="GetOptOutStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Handles <see cref="GetOptOutStatusQuery"/>.
/// </summary>
/// <param name="service">The opt-out service.</param>
public sealed class GetOptOutStatusQueryHandler(OptOutService service) : IRequestHandler<GetOptOutStatusQuery, OptOutStatusDto>
{
    /// <inheritdoc/>
    public Task<OptOutStatusDto> Handle(GetOptOutStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OptOutStatusDto> HandleCoreAsync(GetOptOutStatusQuery request, CancellationToken cancellationToken)
    {
        var known = request.SubjectType is not null && OptOutSubjectTypes.All.Contains(request.SubjectType, StringComparer.Ordinal) && Guid.TryParse(request.SubjectId, out _);
        var active = known ? await service.FindActiveAsync(request.SubjectType!, Guid.Parse(request.SubjectId!), cancellationToken).ConfigureAwait(false) : null;
        return OptOutStatusDto.From(active);
    }
}
