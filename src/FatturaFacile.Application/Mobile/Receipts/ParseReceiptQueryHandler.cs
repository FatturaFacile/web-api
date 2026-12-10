// <copyright file="ParseReceiptQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Mobile.Receipts;

/// <summary>
/// Handles <see cref="ParseReceiptQuery"/>.
/// </summary>
public sealed class ParseReceiptQueryHandler : IRequestHandler<ParseReceiptQuery, ReceiptParseResult>
{
    /// <inheritdoc/>
    public Task<ReceiptParseResult> Handle(ParseReceiptQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(ReceiptTextParser.Parse(request.Text!));
    }
}
