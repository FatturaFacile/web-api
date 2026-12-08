// <copyright file="ItalianVatPlafondGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Real-time guard of the declarations of intent received from a customer (Laravel "PlafondGuardService::assess"). Nothing is
/// consumed: the issue of the invoice consumes the plafond.
/// </summary>
/// <param name="declarations">The declaration repository.</param>
public sealed class ItalianVatPlafondGuard(IRepository<DeclarationOfIntent> declarations)
{
    /// <summary>
    /// Assesses a sale.
    /// </summary>
    /// <param name="contactId">The customer.</param>
    /// <param name="day">The date of the operation.</param>
    /// <param name="amount">The amount without VAT.</param>
    /// <param name="declarationId">The declaration to use, when chosen.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    public async Task<ItalianVatPlafondCheckDto> AssessAsync(Guid contactId, DateOnly day, decimal amount, Guid? declarationId, CancellationToken cancellationToken)
    {
        var requested = ItalianVatMoney.Round2(amount);
        var found = await declarations.ListAsync(
            d => d.ContactId == contactId && d.Direction == DeclarationDirections.Received && (declarationId == null || d.Id == declarationId),
            cancellationToken).ConfigureAwait(false);
        var ordered = found.OrderBy(d => d.ValidFrom).ThenBy(d => d.Id).ToList();
        var usable = ordered.Where(d => !d.IsRevoked && d.Covers(day)).ToList();
        var declaration = usable.Find(d => requested <= d.ResidualAmount) ?? usable.FirstOrDefault();

        if (declaration is null)
        {
            return new ItalianVatPlafondCheckDto(
                Covered: false,
                ErrorCode: Explain(ordered, day),
                DeclarationId: null,
                ProtocolNumber: null,
                Plafond: null,
                Consumed: null,
                Residual: null,
                Requested: requested,
                ResidualAfter: null);
        }

        var residual = ItalianVatMoney.Round2(declaration.ResidualAmount);
        var covered = requested <= residual;
        return new ItalianVatPlafondCheckDto(
            covered,
            covered ? null : "plafond_exceeded",
            declaration.Id,
            declaration.ProtocolNumber,
            ItalianVatMoney.Round2(declaration.PlafondAmount),
            ItalianVatMoney.Round2(declaration.ConsumedAmount),
            residual,
            requested,
            ItalianVatMoney.Round2(residual - requested));
    }

    private static string Explain(List<DeclarationOfIntent> found, DateOnly day) => found switch
    {
        [] => "plafond_no_declaration",
        _ when found.Exists(d => d.Covers(day)) => "declaration_revoked",
        _ when found.TrueForAll(d => day > d.ValidTo) => "declaration_expired",
        _ when found.TrueForAll(d => day < d.ValidFrom) => "declaration_not_yet_valid",
        _ => "plafond_no_declaration",
    };
}
