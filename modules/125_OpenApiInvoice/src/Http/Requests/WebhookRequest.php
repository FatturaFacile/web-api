<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * The callback body is authenticated by the secret header (WebhookService), not by a user, and its shape differs per event: it is read
 * raw and mapped by the parser; the rules only keep the container sane.
 */
final class WebhookRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['data' => ['sometimes', 'nullable'], 'event' => ['sometimes', 'nullable', 'string', 'max:60']];
    }
}
