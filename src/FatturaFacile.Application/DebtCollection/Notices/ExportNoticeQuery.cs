// <copyright file="ExportNoticeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Builds the export package of a notice: the PDF, the text sent and a manifest.</summary>
/// <param name="Id">The notice.</param>
public sealed record ExportNoticeQuery(Guid Id) : IQuery<NoticeFileDto>;
