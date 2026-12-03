<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;

final class MergeRecordsRequest extends FormRequest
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
            'entity' => ['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())],
            'survivor_id' => ['required', 'string', 'max:64'],
            'duplicate_ids' => ['required', 'array', 'min:1', 'max:50'],
            'duplicate_ids.*' => ['string', 'max:64'],
            'field_choices' => ['sometimes', 'array'],
            'field_choices.*' => ['string', 'max:64'],
        ];
    }
}
