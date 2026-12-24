// <copyright file="CustomsDocumentContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs.Documents;

/// <summary>What the documents of a declaration print.</summary>
/// <param name="Declaration">The declaration.</param>
/// <param name="Lines">Its lines.</param>
/// <param name="Tenant">The company.</param>
/// <param name="Settings">The customs settings of the company.</param>
/// <param name="Consignor">The consignor contact.</param>
/// <param name="Consignee">The consignee contact.</param>
/// <param name="Importer">The importer contact.</param>
/// <param name="Invoice">The first linked invoice.</param>
public sealed record CustomsDocumentContext(
    CustomsDeclaration Declaration,
    IReadOnlyList<CustomsDeclarationItem> Lines,
    Tenant Tenant,
    CustomsSettings Settings,
    Contact? Consignor,
    Contact? Consignee,
    Contact? Importer,
    Invoice? Invoice);
