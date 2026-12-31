// <copyright file="GenerateDonorCertificatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Issues the cumulative certificates of a year.</summary>
/// <param name="Year">The year.</param>
/// <param name="DonorIds">The donors, all when not given.</param>
/// <param name="IssuedOn">The day of issue, today when not given.</param>
public sealed record GenerateDonorCertificatesCommand(int? Year, IReadOnlyList<Guid>? DonorIds, DateOnly? IssuedOn) : IRequest<GeneratedDonorCertificatesDto>;
