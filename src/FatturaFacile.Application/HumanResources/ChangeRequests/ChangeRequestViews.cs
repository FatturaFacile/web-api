// <copyright file="ChangeRequestViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Builds the views of the change requests and protects their values.</summary>
/// <param name="protector">The field protector.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ChangeRequestViews(ISecretProtector protector, IMapper mapper)
{
    /// <summary>Protects the proposed values.</summary>
    /// <param name="payload">The values.</param>
    /// <returns>The protected JSON.</returns>
    public string Protect(IReadOnlyDictionary<string, JsonElement> payload) => protector.Protect(JsonSerializer.Serialize(payload));

    /// <summary>Reveals the proposed values.</summary>
    /// <param name="request">The request.</param>
    /// <returns>The values.</returns>
    /// <exception cref="JsonException">The stored values are empty.</exception>
    public IReadOnlyDictionary<string, JsonElement> Reveal(ProfileChangeRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(protector.Unprotect(request.ProposedPayload)) ?? throw new JsonException("The change request holds no values.");
    }

    /// <summary>Builds the view of a request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="employeeName">The name of the employee.</param>
    /// <returns>The view.</returns>
    public ProfileChangeRequestDto View(ProfileChangeRequest request, string? employeeName) => mapper.Map<ProfileChangeRequestDto>(request) with
    {
        EmployeeName = employeeName,
        ProposedPayload = JsonSerializer.SerializeToElement(Reveal(request)),
    };
}
