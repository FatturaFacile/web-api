<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BillsPortfolio\Domain\Enums\RecoveryStatus;

/**
 * The recovery of a returned effect: its status, the notary and the notes.
 */
final class UpdateDossierRequest extends FormRequest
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
            'recovery_status' => ['sometimes', Rule::enum(RecoveryStatus::class)],
            'notary_name' => ['sometimes', 'nullable', 'string', 'max:140'],
            'notes' => ['sometimes', 'nullable', 'string', 'max:2000'],
        ];
    }
}
