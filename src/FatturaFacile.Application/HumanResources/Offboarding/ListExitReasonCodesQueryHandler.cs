// <copyright file="ListExitReasonCodesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="ListExitReasonCodesQuery"/>.</summary>
public sealed class ListExitReasonCodesQueryHandler : IRequestHandler<ListExitReasonCodesQuery, IReadOnlyList<ExitReasonCodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ExitReasonCodeDto>> Handle(ListExitReasonCodesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        IReadOnlyList<ExitReasonCodeDto> codes = [.. ExitReasonCodes.All.Select(x => new ExitReasonCodeDto(x, ExitReasonCodes.IsVoluntary(x)))];
        return Task.FromResult(codes);
    }
}
