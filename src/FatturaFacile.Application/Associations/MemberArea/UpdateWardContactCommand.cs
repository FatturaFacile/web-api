// <copyright file="UpdateWardContactCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Updates a minor ward's contact data as their guardian in the member area.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="MemberId">The minor member identifier.</param>
/// <param name="Email">Optional email address.</param>
/// <param name="HasEmail">Whether email was provided.</param>
/// <param name="Phone">Optional phone number.</param>
/// <param name="HasPhone">Whether phone was provided.</param>
/// <param name="Address">Optional structured address.</param>
public sealed record UpdateWardContactCommand(
    string? AreaToken,
    Guid MemberId,
    string? Email,
    bool HasEmail,
    string? Phone,
    bool HasPhone,
    AreaAddressInput? Address) : IRequest<UpdateAreaContactResultDto>;
