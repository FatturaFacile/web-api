// <copyright file="GetContactStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Handles <see cref="GetContactStatementQuery"/>.
/// </summary>
/// <param name="builder">The statement builder.</param>
public sealed class GetContactStatementQueryHandler(ContactStatementBuilder builder) : IRequestHandler<GetContactStatementQuery, ContactStatementDto>
{
    /// <inheritdoc/>
    public Task<ContactStatementDto> Handle(GetContactStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return builder.BuildAsync(request.ContactId, request.AsOf, cancellationToken);
    }
}
