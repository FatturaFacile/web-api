// <copyright file="CreateInstalmentPaymentLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Creates an online payment link for an instalment.</summary>
/// <param name="InstalmentId">The instalment.</param>
public sealed record CreateInstalmentPaymentLinkCommand(Guid InstalmentId) : IRequest<InstalmentPaymentLinkDto>;
