// <copyright file="CancelDonorCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Cancels a certificate; its donations can be certified again.</summary>
/// <param name="Id">The certificate.</param>
/// <param name="Reason">The reason.</param>
public sealed record CancelDonorCertificateCommand(Guid Id, string? Reason) : IRequest<DonorCertificateDto>;
