// <copyright file="ConsumptionPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Posts a consumption: lots, stock, document, register and declaration. Must run inside a transaction.
/// </summary>
/// <param name="declarations">The declarations.</param>
/// <param name="lots">The lots.</param>
/// <param name="ledger">The lot quantities.</param>
/// <param name="mover">The stock.</param>
/// <param name="documents">The documents.</param>
/// <param name="register">The register.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one service, injected.")]
public sealed class ConsumptionPoster(
    IRepository<ConsignmentDeclaration> declarations,
    IRepository<ConsignmentLotPosition> lots,
    ConsignmentLedger ledger,
    ConsignmentStockMover mover,
    ConsignmentDocumentGenerator documents,
    ConsignmentRegisterWriter register,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork)
{
    private static readonly JsonSerializerOptions LinesJson = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Posts.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="allocations">The allocations.</param>
    /// <param name="declarationType">The declaration type.</param>
    /// <param name="periodDate">The period date.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="userId">The reporting user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The declaration.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">Nothing was consumed.</exception>
    public Task<ConsignmentDeclaration> PostAsync(
        ConsignmentAgreement agreement,
        IReadOnlyList<LotAllocation> allocations,
        string declarationType,
        DateOnly periodDate,
        string? notes,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(allocations);
        if (allocations.Count == 0)
        {
            throw ConsignmentViolations.Rule("NOTHING_CONSUMED");
        }

        var declaration = new ConsignmentDeclaration
        {
            AgreementId = agreement.Id,
            DeclarationType = declarationType,
            PeriodDate = periodDate,
            ReportedByUserId = userId,
            Notes = notes,
        };
        return PostCoreAsync(agreement, allocations, declaration, cancellationToken);
    }

    private async Task<ConsignmentDeclaration> PostCoreAsync(
        ConsignmentAgreement agreement,
        IReadOnlyList<LotAllocation> allocations,
        ConsignmentDeclaration declaration,
        CancellationToken cancellationToken)
    {
        var expiry = string.Equals(declaration.DeclarationType, ConsignmentVocabulary.ExpiryAutoInvoice, StringComparison.Ordinal);
        declaration.AssignTenant(tenantProvider.TenantId);
        foreach (var allocation in allocations)
        {
            var lot = await lots.GetByIdAsync(allocation.LotPositionId, cancellationToken).ConfigureAwait(false)
                ?? throw ConsignmentStockErrors.LotNotFound();
            if (expiry)
            {
                ledger.Expire(lot, allocation.Quantity);
            }
            else
            {
                ledger.Consume(lot, allocation.Quantity);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (agreement.VirtualWarehouseId is { } warehouseId)
            {
                await mover.DischargeAsync(allocation.ProductId, warehouseId, allocation.Quantity, declaration.Id, cancellationToken).ConfigureAwait(false);
            }
        }

        var document = await documents.GenerateAsync(agreement, allocations, expiry, cancellationToken).ConfigureAwait(false);
        var isInvoice = string.Equals(document.Type, ConsignmentVocabulary.SalesInvoiceDocument, StringComparison.Ordinal);
        foreach (var allocation in allocations)
        {
            var movement = new ConsignmentMovement(
                expiry ? ConsignmentVocabulary.ExpiryInvoice : ConsignmentVocabulary.Consumption,
                allocation.LotPositionId,
                allocation.ProductId,
                declaration.PeriodDate)
            {
                BatchOrSerialNumber = allocation.BatchOrSerialNumber,
                Unloaded = allocation.Quantity,
                DdtNumber = allocation.DdtNumber,
                DdtDate = allocation.DdtDate,
                InvoiceId = isInvoice ? document.Id : null,
                InvoiceReference = document.Number,
            };
            await register.RecordAsync(agreement, movement, cancellationToken).ConfigureAwait(false);
        }

        declaration.ConsumedLinesJson = JsonSerializer.Serialize(allocations.Select(ConsignmentAllocationDto.From).ToList(), LinesJson);
        declaration.GeneratedDocumentId = document.Id;
        declaration.GeneratedDocumentType = document.Type;
        declaration.TotalNet = document.Net;
        declaration.TotalGross = document.Gross;
        declaration.Status = ConsignmentVocabulary.Posted;
        await declarations.AddAsync(declaration, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return declaration;
    }
}
