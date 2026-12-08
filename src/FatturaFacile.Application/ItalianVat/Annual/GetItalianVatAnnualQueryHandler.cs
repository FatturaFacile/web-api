// <copyright file="GetItalianVatAnnualQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Reads the reconciliation.
/// </summary>
/// <param name="annual">The annual.</param>
public sealed class GetItalianVatAnnualQueryHandler(ItalianVatAnnualService annual) : IRequestHandler<GetItalianVatAnnualQuery, ItalianVatAnnualDto>
{
    /// <inheritdoc />
    public Task<ItalianVatAnnualDto> Handle(GetItalianVatAnnualQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatAnnualDto> HandleCoreAsync(GetItalianVatAnnualQuery query, CancellationToken cancellationToken) =>
        ItalianVatAnnualPresenter.Present(await annual.FindAsync(query.Year, cancellationToken).ConfigureAwait(false));
}
