// <copyright file="CalculateItalianVatAnnualCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Calculates the year.
/// </summary>
/// <param name="annual">The annual.</param>
public sealed class CalculateItalianVatAnnualCommandHandler(ItalianVatAnnualService annual)
    : IRequestHandler<CalculateItalianVatAnnualCommand, ItalianVatAnnualDto>
{
    /// <inheritdoc />
    public Task<ItalianVatAnnualDto> Handle(CalculateItalianVatAnnualCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatAnnualDto> HandleCoreAsync(CalculateItalianVatAnnualCommand command, CancellationToken cancellationToken) =>
        ItalianVatAnnualPresenter.Present(await annual.CalculateAsync(command.Year, cancellationToken).ConfigureAwait(false));
}
