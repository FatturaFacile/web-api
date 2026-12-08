// <copyright file="ValidateItalianVatCuQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Handles <see cref="ValidateItalianVatCuQuery"/>.
/// </summary>
/// <param name="reader">The reader.</param>
/// <param name="senders">The sender reader.</param>
public sealed class ValidateItalianVatCuQueryHandler(ItalianVatCuReader reader, ItalianVatCuSenderReader senders)
    : IRequestHandler<ValidateItalianVatCuQuery, ItalianVatCuValidationDto>
{
    /// <inheritdoc />
    public Task<ItalianVatCuValidationDto> Handle(ValidateItalianVatCuQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatCuValidationDto> HandleCoreAsync(ValidateItalianVatCuQuery query, CancellationToken cancellationToken)
    {
        var sender = await senders.ReadAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reader.ListAsync(query.Year, cancellationToken).ConfigureAwait(false);
        var issues = ItalianVatCuTelematicFile.Preflight(sender, rows);
        return new ItalianVatCuValidationDto(issues.Count == 0, issues);
    }
}
