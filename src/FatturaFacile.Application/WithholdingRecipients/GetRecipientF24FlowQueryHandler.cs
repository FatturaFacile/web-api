// <copyright file="GetRecipientF24FlowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="GetRecipientF24FlowQuery"/>.</summary>
/// <param name="flow">The monthly flow.</param>
public sealed class GetRecipientF24FlowQueryHandler(RecipientMonthFlow flow) : IRequestHandler<GetRecipientF24FlowQuery, RecipientF24PreviewDto>
{
    /// <inheritdoc/>
    public Task<RecipientF24PreviewDto> Handle(GetRecipientF24FlowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return flow.F24Async(request.Month!, cancellationToken);
    }
}
