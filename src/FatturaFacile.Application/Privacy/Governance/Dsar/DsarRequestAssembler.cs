// <copyright file="DsarRequestAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Builds the <see cref="DsarRequestDto"/> of a request, with the deadline figures of the current instant.
/// </summary>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class DsarRequestAssembler(IMapper mapper, IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the DTO.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The DTO.</returns>
    public DsarRequestDto Assemble(DsarRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = clock.UtcNow;
        return mapper.Map<DsarRequestDto>(request) with { DaysRemaining = request.DaysRemaining(now), IsOverdue = request.IsOverdue(now) };
    }
}
