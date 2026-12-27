// <copyright file="ListSiemSessionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;
using FluentValidation;

namespace FatturaFacile.Application.Siem;

/// <summary>Validates <see cref="ListSiemSessionsQuery"/>.</summary>
public sealed class ListSiemSessionsQueryValidator : AbstractValidator<ListSiemSessionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSiemSessionsQueryValidator"/> class.</summary>
    public ListSiemSessionsQueryValidator()
    {
        this.PagingRules(r => r.Paging);
        _ = RuleFor(r => r.UserId).Identifier().OverridePropertyName("user_id");
        _ = RuleFor(r => r.ClientPlatform).OneOf(ClientPlatforms.All).OverridePropertyName("client_platform");
        _ = RuleFor(r => r.IpAddress).IpAddress().OverridePropertyName("ip_address");
        _ = RuleFor(r => r.Status).OneOf(["active", "revoked", "all"]).OverridePropertyName("status");
    }
}
