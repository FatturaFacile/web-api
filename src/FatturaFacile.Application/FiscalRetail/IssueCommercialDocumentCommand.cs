// <copyright file="IssueCommercialDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Issues a commercial document from a till sale or from explicit lines.</summary>
/// <param name="PosSaleId">The till sale.</param>
/// <param name="PaymentMethod">The payment method.</param>
/// <param name="Lines">The lines, required without a till sale.</param>
public sealed record IssueCommercialDocumentCommand(Guid? PosSaleId, string? PaymentMethod, IReadOnlyList<CommercialDocumentLineInput>? Lines) : IRequest<CommercialDocumentDto>;
