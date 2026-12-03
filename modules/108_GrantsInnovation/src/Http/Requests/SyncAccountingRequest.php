<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Synchronise the OIC 16 deferred income and the F24 quotas of a dossier.
 */
final class SyncAccountingRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'first_quota_year' => ['nullable', 'integer', 'between:2000,2100'],
        ];
    }
}
