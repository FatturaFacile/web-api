// <copyright file="StoreRfqAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Uploads a technical attachment to an RFQ (Laravel "StoreRfqAttachmentRequest").
/// </summary>
/// <param name="RfqId">The RFQ.</param>
/// <param name="File">The file, if sent.</param>
/// <param name="IsVisibleToSuppliers">Whether the invited suppliers can download the file.</param>
public sealed record StoreRfqAttachmentCommand(Guid RfqId, RfqFile? File, bool IsVisibleToSuppliers = true) : ICommand<RfqAttachmentDto>, ITransactionalRequest;
