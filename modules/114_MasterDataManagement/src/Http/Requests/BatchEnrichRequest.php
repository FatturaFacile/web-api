<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Start of the batch enrichment and duplicate scan of the company (POST).
 */
final class BatchEnrichRequest extends FormRequest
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
            'enrich' => ['sometimes', 'boolean'],
            'scan_duplicates' => ['sometimes', 'boolean'],
        ];
    }
}
