<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * PATCH /IT-store/{id}: (re)activation of a store for a number of years.
 */
final class ActivateStoreRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['years' => ['sometimes', 'nullable', 'integer', 'min:1', 'max:10']];
    }
}
