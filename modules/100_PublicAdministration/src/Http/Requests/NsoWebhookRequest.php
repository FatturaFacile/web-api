<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The call of the PEPPOL access point: the body is the UBL document, signed with the shared secret (HMAC SHA-256 of the body in the X-Nso-Signature header).
 * A call without a valid signature, or with no secret configured, is refused.
 */
final class NsoWebhookRequest extends FormRequest
{
    public function authorize(): bool
    {
        $secret = config('public_administration.nso.webhook_secret');
        $signature = (string) $this->header('X-Nso-Signature', '');

        return is_string($secret) && $secret !== '' && $signature !== '' && hash_equals(hash_hmac('sha256', $this->getContent(), $secret), strtolower($signature));
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [];
    }

    public function xml(): string
    {
        return $this->getContent();
    }
}
