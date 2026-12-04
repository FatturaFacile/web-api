<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * DELETE /IT-store/{id}: why the store (and its PEM) is decommissioned.
 */
final class DiscardStoreRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'reason' => ['sometimes', 'nullable', Rule::in(['pem-hardware-problems', 'pem-software-problems', 'pem-communication-problems', 'pem-lifecycle-end', 'contract-terminated', 'integrity-failure', 'other'])],
        ];
    }
}
