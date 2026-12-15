// <copyright file="ReceivableCollectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>An expected collection (Laravel "ReceivableCollectionResource").</summary>
/// <param name="Id">The collection.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="ExpectedAmount">The expected amount.</param>
/// <param name="CollectedAmount">The amount received.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="CollectionDate">The latest receipt.</param>
/// <param name="PaymentMethod">The method.</param>
/// <param name="Status">The status.</param>
/// <param name="AgingBucket">The aging bucket.</param>
/// <param name="DunningLevel">The dunning level.</param>
/// <param name="CreatedAt">When it was scheduled.</param>
public sealed record ReceivableCollectionDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("customer_id")] Guid CustomerId,
    [property: JsonPropertyName("invoice_id")] Guid? InvoiceId,
    [property: JsonPropertyName("expected_amount")] decimal ExpectedAmount,
    [property: JsonPropertyName("collected_amount")] decimal CollectedAmount,
    [property: JsonPropertyName("due_date")] DateOnly DueDate,
    [property: JsonPropertyName("collection_date")] DateOnly? CollectionDate,
    [property: JsonPropertyName("payment_method")] string PaymentMethod,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("aging_bucket")] string AgingBucket,
    [property: JsonPropertyName("dunning_level")] int DunningLevel,
    [property: JsonPropertyName("created_at")] DateTime? CreatedAt);
