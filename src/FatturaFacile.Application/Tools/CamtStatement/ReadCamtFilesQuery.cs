// <copyright file="ReadCamtFilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>Reads account statements; nothing is stored.</summary>
/// <param name="Files">The files.</param>
public sealed record ReadCamtFilesQuery(IReadOnlyList<CamtFile> Files) : IRequest<CamtViewDto>;
