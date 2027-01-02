// <copyright file="RecordSelfBillingAcceptanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Records the signed acceptance handed over by the supplier.</summary>
/// <param name="Id">The id.</param>
/// <param name="SignedOn">The signed on.</param>
/// <param name="Reference">The reference.</param>
/// <param name="Document">The document.</param>
public sealed record RecordSelfBillingAcceptanceCommand(Guid Id, DateOnly? SignedOn, string? Reference, ReadOnlyMemory<byte> Document) : IRequest<SelfBillingAgreementDto>;
