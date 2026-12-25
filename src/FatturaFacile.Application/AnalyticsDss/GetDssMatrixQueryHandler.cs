// <copyright file="GetDssMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="GetDssMatrixQuery"/>.</summary>
/// <param name="builder">The builder.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDssMatrixQueryHandler(DssMatrixBuilder builder, IDateTimeProvider clock) : IRequestHandler<GetDssMatrixQuery, DssMatrixDto>
{
    /// <inheritdoc/>
    public Task<DssMatrixDto> Handle(GetDssMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var filter = DssPeriodResolver.Resolve(request.Filter, DateOnly.FromDateTime(clock.UtcNow));
        return builder.BuildAsync(filter, request.Dimension ?? DssVocabulary.Customer, request.Limit ?? DssVocabulary.MaxRows, cancellationToken);
    }
}
