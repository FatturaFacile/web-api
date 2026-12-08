// <copyright file="VerifyItalianVatPrintQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Checks that a printed register was not altered ("GET /api/v1/italian-vat/register-prints/{id}/verify").
/// </summary>
/// <param name="Id">The print.</param>
public sealed record VerifyItalianVatPrintQuery(Guid Id) : IQuery<ItalianVatPrintVerificationDto>;
