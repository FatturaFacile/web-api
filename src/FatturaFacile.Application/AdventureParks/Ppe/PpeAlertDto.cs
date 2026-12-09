// <copyright file="PpeAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// A deadline of an item that has passed or is near.
/// </summary>
/// <param name="Type">The kind of alert.</param>
/// <param name="PpeId">The item.</param>
/// <param name="SerialCode">The serial code.</param>
/// <param name="Category">The category.</param>
/// <param name="DueDate">The deadline.</param>
/// <param name="Days">The days to the deadline, negative when passed.</param>
public sealed record PpeAlertDto(string Type, Guid PpeId, string SerialCode, string Category, DateOnly DueDate, int Days);
