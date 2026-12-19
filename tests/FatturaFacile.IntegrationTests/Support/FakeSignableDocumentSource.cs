// <copyright file="FakeSignableDocumentSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A source of purchase orders for the signature tests: one small order and one large order, both rendered as a tiny PDF.
/// </summary>
public sealed class FakeSignableDocumentSource : ISignableDocumentSource
{
    /// <summary>The small purchase order, which needs only a simple signature.</summary>
    public static readonly Guid SmallOrder = new(1, 0, 0x7000, 0x80, 0, 0, 0, 0, 0, 0, 1);

    /// <summary>The purchase order of 6000, which needs an advanced signature.</summary>
    public static readonly Guid AdvancedOrder = new(2, 0, 0x7000, 0x80, 0, 0, 0, 0, 0, 0, 2);

    /// <summary>The purchase order of 30000, which needs a qualified signature that the built-in engine cannot give.</summary>
    public static readonly Guid QualifiedOrder = new(3, 0, 0x7000, 0x80, 0, 0, 0, 0, 0, 0, 3);

    private static readonly Dictionary<Guid, decimal> Amounts = new() { [SmallOrder] = 100m, [AdvancedOrder] = 6000m, [QualifiedOrder] = 30000m };

    /// <inheritdoc/>
    public string Type => SignableTypes.PurchaseOrder;

    /// <inheritdoc/>
    public Task<SignableDocument?> FindAsync(Guid id, string locale, CancellationToken cancellationToken)
    {
        if (!Amounts.TryGetValue(id, out var amount))
        {
            return Task.FromResult<SignableDocument?>(null);
        }

        var content = Encoding.ASCII.GetBytes("%PDF-1.4\n% purchase order " + id.ToString("N") + "\n%%EOF\n");
        return Task.FromResult<SignableDocument?>(new SignableDocument(content, "Purchase order " + id.ToString("N")[^4..], amount, "EUR", SignatureDocuments.Pades, "order.pdf"));
    }
}
