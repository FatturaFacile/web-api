<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Treasury\Models\SddMandate;

/**
 * A SEPA Direct Debit collection batch built from open receivables.
 */
final class StoreSddBatchRequest extends FormRequest
{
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
            'bank_account_id' => ['required', 'uuid'],
            'scheme' => ['required', 'string', Rule::in(SddMandate::SCHEMES)],
            'collection_date' => ['required', 'date'],
            'receivable_item_ids' => ['required', 'array', 'min:1', 'max:5000'],
            'receivable_item_ids.*' => ['required', 'uuid', 'distinct'],
            'creditor_identifier' => ['nullable', 'string', 'max:35'],
            'cbi_cuc' => ['nullable', 'string', 'size:8', 'alpha_num'],
            'waive_prenotification' => ['nullable', 'boolean'],
        ];
    }
}
