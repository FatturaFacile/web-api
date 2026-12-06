// <copyright file="PaymentImportAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Builds the responses of the bank statement imports.
/// </summary>
/// <param name="lines">The credit repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PaymentImportAssembler(IRepository<PaymentImportLine> lines, IMapper mapper)
{
    /// <summary>
    /// Loads the credits of an import and assembles its DTO.
    /// </summary>
    /// <param name="paymentImport">The import.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The import with its credits.</returns>
    public Task<PaymentImportDto> AssembleAsync(PaymentImport paymentImport, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(paymentImport);
        return AssembleCoreAsync(paymentImport, cancellationToken);
    }

    /// <summary>
    /// Maps one credit.
    /// </summary>
    /// <param name="line">The credit.</param>
    /// <returns>The DTO.</returns>
    public PaymentImportLineDto Map(PaymentImportLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return mapper.Map<PaymentImportLineDto>(line);
    }

    private async Task<PaymentImportDto> AssembleCoreAsync(PaymentImport paymentImport, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.PaymentImportId == paymentImport.Id, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<PaymentImportLineDto> mapped = [.. rows.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).Select(Map)];
        return mapper.Map<PaymentImportDto>(paymentImport) with { Lines = mapped };
    }
}
