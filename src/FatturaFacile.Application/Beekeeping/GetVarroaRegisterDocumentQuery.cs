// <copyright file="GetVarroaRegisterDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Prints the veterinary anti-varroa treatment register.
/// </summary>
/// <param name="Year">The year of the treatments; every year when absent or not a number.</param>
/// <param name="ApiaryId">The apiary; every apiary when empty.</param>
public sealed record GetVarroaRegisterDocumentQuery(string? Year, string? ApiaryId) : IRequest<BeekeepingFile>;
