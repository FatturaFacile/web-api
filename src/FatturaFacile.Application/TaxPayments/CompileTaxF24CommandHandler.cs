// <copyright file="CompileTaxF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="CompileTaxF24Command"/>.</summary>
/// <param name="compiler">The compiler.</param>
public sealed class CompileTaxF24CommandHandler(TaxF24Compiler compiler) : IRequestHandler<CompileTaxF24Command, TaxF24CompilationDto>
{
    /// <inheritdoc/>
    public Task<TaxF24CompilationDto> Handle(CompileTaxF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return compiler.CompileAsync(request, cancellationToken);
    }
}
