// <copyright file="CheckIbanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.Treasury.Iban;

/// <summary>
/// Handles <see cref="CheckIbanQuery"/>.
/// </summary>
public sealed class CheckIbanQueryHandler : IRequestHandler<CheckIbanQuery, IbanCheckDto>
{
    /// <inheritdoc/>
    public Task<IbanCheckDto> Handle(CheckIbanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(IbanDiagnosis.Check(request.Iban.Value));
    }
}
