// <copyright file="ExportUniEmensFlowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Exports the UniEmens Gestione Separata flow of a month.</summary>
/// <param name="Month">The month, "yyyy-MM".</param>
public sealed record ExportUniEmensFlowQuery(string? Month) : IRequest<WithholdingExportFile>;
