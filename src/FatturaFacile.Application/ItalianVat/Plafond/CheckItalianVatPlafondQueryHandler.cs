// <copyright file="CheckItalianVatPlafondQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Handles <see cref="CheckItalianVatPlafondQuery"/>.
/// </summary>
/// <param name="guard">The guard.</param>
public sealed class CheckItalianVatPlafondQueryHandler(ItalianVatPlafondGuard guard) : IRequestHandler<CheckItalianVatPlafondQuery, ItalianVatPlafondCheckDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatPlafondCheckDto> Handle(CheckItalianVatPlafondQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return guard.AssessAsync(request.ContactId!.Value, request.Date!.Value, request.Amount!.Value, request.DeclarationId, cancellationToken);
    }
}
