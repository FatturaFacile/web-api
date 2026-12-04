<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CollectionRemittances\Http\Requests\Concerns\CollectionRules;

/**
 * Settle the matured items up to a date, optionally of one batch.
 */
final class SettleMaturedRequest extends FormRequest
{
    use CollectionRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'as_of' => ['nullable', 'date_format:Y-m-d'],
            'batch_id' => ['nullable', 'uuid', $this->inTenant('collection_remittance_batches')],
        ];
    }
}
