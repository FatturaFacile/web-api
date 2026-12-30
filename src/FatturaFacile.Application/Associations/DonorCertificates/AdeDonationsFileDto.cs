// <copyright file="AdeDonationsFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>The XML file of the communication with its counters.</summary>
/// <param name="File">The file.</param>
/// <param name="Donors">The donors in the file.</param>
/// <param name="Donations">The donations in the file.</param>
/// <param name="Excluded">The donations left out.</param>
public sealed record AdeDonationsFileDto(AssociationFileDto File, int Donors, int Donations, int Excluded);
