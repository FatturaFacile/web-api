// <copyright file="DownloadInlNotificationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Downloads an INL communication.</summary>
/// <param name="Id">The communication.</param>
/// <param name="Format">"pdf" (default), "xml" or "json".</param>
public sealed record DownloadInlNotificationQuery(Guid Id, string? Format) : IRequest<WithholdingExportFile>;
