<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Add an entry to the daily stable diary of a box.
 */
final class DiaryRequest extends FormRequest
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
            'box_id' => ['required', 'uuid', $this->inTenant('equine_stable_boxes')],
            'dossier_id' => ['nullable', 'uuid', $this->inTenant('equine_patient_dossiers')],
            'entry_date' => ['required', 'date'],
            'entry' => ['required', 'string', 'max:5000'],
        ];
    }
}
