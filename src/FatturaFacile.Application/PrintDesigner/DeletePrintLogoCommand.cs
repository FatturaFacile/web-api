// <copyright file="DeletePrintLogoCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Deletes a stored logo that no letterhead profile uses.</summary>
/// <param name="Name">The file name returned by the upload.</param>
public sealed record DeletePrintLogoCommand(string Name) : ICommand<Unit>;
