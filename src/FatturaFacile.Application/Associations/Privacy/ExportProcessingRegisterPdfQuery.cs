// <copyright file="ExportProcessingRegisterPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Prints the register as PDF.</summary>
public sealed record ExportProcessingRegisterPdfQuery : IRequest<AssociationFileDto>;
