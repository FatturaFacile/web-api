// <copyright file="CommissionStatementMail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The commission statement e-mailed to the agent, with the PDF attached (Laravel "CommissionStatementMail").
/// </summary>
/// <param name="Recipient">The address the message goes to.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The text of the message.</param>
/// <param name="AttachmentName">The name of the attached PDF.</param>
/// <param name="Attachment">The bytes of the attached PDF.</param>
public sealed record CommissionStatementMail(string Recipient, string Subject, string Body, string AttachmentName, ReadOnlyMemory<byte> Attachment);
