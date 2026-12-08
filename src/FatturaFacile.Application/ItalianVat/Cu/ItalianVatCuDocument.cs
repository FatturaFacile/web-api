// <copyright file="ItalianVatCuDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// What the PDF of a certification prints.
/// </summary>
/// <param name="Sender">The withholding agent.</param>
/// <param name="Certification">The certification.</param>
public sealed record ItalianVatCuDocument(ItalianVatCuSender Sender, ItalianVatCuCertification Certification);
