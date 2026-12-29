// <copyright file="CalculateQrContentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.QrGenerator;

/// <summary>Handles <see cref="CalculateQrContentQuery"/>.</summary>
public sealed class CalculateQrContentQueryHandler : IRequestHandler<CalculateQrContentQuery, QrContentDto>
{
    /// <inheritdoc/>
    public Task<QrContentDto> Handle(CalculateQrContentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(QrContentBuilder.Build(request.Input));
    }
}
