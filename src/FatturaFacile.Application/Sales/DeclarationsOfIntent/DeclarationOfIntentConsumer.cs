// <copyright file="DeclarationOfIntentConsumer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Consumes and releases the ceiling of the declarations of intent (Laravel "DeclarationOfIntentService::consume" and "release"):
/// issuing an invoice that names a declaration of its customer takes the net total of the invoice from the ceiling and refuses
/// the invoice above it; a credit note gives back to the declaration of the original invoice what it cancels. The declaration is
/// the one the invoice names: picking it from the customer and the date belongs to the VAT engine of the tax slice.
/// </summary>
/// <param name="declarations">The declaration repository.</param>
public sealed class DeclarationOfIntentConsumer(IRepository<DeclarationOfIntent> declarations)
{
    /// <summary>
    /// The error key of the declaration rules.
    /// </summary>
    public const string DeclarationField = "declaration_of_intent_id";

    /// <summary>
    /// Takes the net total of an invoice being issued from the ceiling of its declaration; nothing is saved. An invoice without a
    /// declaration is left alone.
    /// </summary>
    /// <param name="invoice">The invoice being issued, with its totals computed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the consumption is tracked.</returns>
    /// <exception cref="RequestValidationException">The declaration is not the customer's, was revoked, does not cover the date or
    /// cannot cover the invoice.</exception>
    public Task ConsumeAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.DeclarationOfIntentId is { } id ? ConsumeCoreAsync(invoice, id, cancellationToken) : Task.CompletedTask;
    }

    /// <summary>
    /// Gives back to the declaration of the original invoice what a credit note cancels; nothing is saved. An original without a
    /// declaration is left alone.
    /// </summary>
    /// <param name="creditNote">The credit note being issued, with its totals computed.</param>
    /// <param name="original">The credited invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the release is tracked.</returns>
    public Task ReleaseAsync(Invoice creditNote, Invoice original, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        ArgumentNullException.ThrowIfNull(original);
        return original.DeclarationOfIntentId is { } id ? ReleaseCoreAsync(creditNote, id, cancellationToken) : Task.CompletedTask;
    }

    private async Task ConsumeCoreAsync(Invoice invoice, Guid id, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (declaration is null || declaration.ContactId != invoice.ContactId || !string.Equals(declaration.Direction, DeclarationDirections.Received, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(DeclarationField, "The declaration of intent does not belong to this customer.");
        }

        if (declaration.IsRevoked)
        {
            throw RequestValidationException.ForField(DeclarationField, $"Declaration of intent {declaration.ProtocolNumber} was revoked on {declaration.RevokedAt!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.");
        }

        if (!declaration.Covers(invoice.Date))
        {
            throw RequestValidationException.ForField(DeclarationField, $"Declaration of intent {declaration.ProtocolNumber} does not cover the date of the document.");
        }

        var amount = DocumentTotalsCalculator.Round(invoice.TotalNet);
        if (amount > declaration.ResidualAmount)
        {
            throw RequestValidationException.ForField(
                DeclarationField,
                $"The document exceeds the plafond of declaration of intent {declaration.ProtocolNumber}: {declaration.ResidualAmount.ToString("0.00", CultureInfo.InvariantCulture)} left.");
        }

        if (amount > 0m)
        {
            declaration.Consume(amount);
            declarations.Update(declaration);
        }
    }

    private async Task ReleaseCoreAsync(Invoice creditNote, Guid id, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (declaration is null)
        {
            return;
        }

        declaration.Release(DocumentTotalsCalculator.Round(creditNote.TotalNet));
        declarations.Update(declaration);
    }
}
