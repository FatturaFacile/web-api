// <copyright file="GetDocumentQuotaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.DocumentQuota;

/// <summary>
/// Gets the document quota usage of the active tenant for the current year ("GET /api/v1/settings/document-quota").
/// </summary>
public sealed record GetDocumentQuotaQuery : IQuery<DocumentQuotaDto>;
