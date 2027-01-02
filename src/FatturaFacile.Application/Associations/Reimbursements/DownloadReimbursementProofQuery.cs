// <copyright file="DownloadReimbursementProofQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Downloads a proof of a reimbursement.</summary>
/// <param name="Id">The proof.</param>
public sealed record DownloadReimbursementProofQuery(Guid Id) : IRequest<AssociationFileDto>;
