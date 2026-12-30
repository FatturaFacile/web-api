// <copyright file="ExportProcessingRegisterCsvQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Exports the register as CSV.</summary>
public sealed record ExportProcessingRegisterCsvQuery : IRequest<AssociationFileDto>;
