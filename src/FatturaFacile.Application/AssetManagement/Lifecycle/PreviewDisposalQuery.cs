// <copyright file="PreviewDisposalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Shows what a disposal would do to the books and to the ledger, without writing anything.</summary>
public sealed record PreviewDisposalQuery : DisposalFields, IQuery<DisposalPreviewDto>;
