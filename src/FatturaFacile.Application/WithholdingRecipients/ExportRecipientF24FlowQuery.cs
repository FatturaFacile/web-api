// <copyright file="ExportRecipientF24FlowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Exports the F24 lines of a month as CSV.</summary>
/// <param name="Month">The month, "yyyy-MM".</param>
public sealed record ExportRecipientF24FlowQuery(string? Month) : IRequest<WithholdingExportFile>;
