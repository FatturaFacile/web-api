<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Assign a horse to a box (no horse empties it).
 */
final class AssignBoxRequest extends FormRequest
{
    use EquineRules;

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
            'dossier_id' => ['present', 'nullable', 'uuid', $this->inTenant('equine_patient_dossiers')],
        ];
    }
}
