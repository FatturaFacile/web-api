<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Generate the pro rata invoices of the syndicate owners of a horse for a period.
 */
final class GenerateInvoicesRequest extends FormRequest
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
            'dossier_id' => ['required', 'uuid', $this->inTenant('equine_patient_dossiers')],
            'from' => ['required', 'date'],
            'to' => ['required', 'date', 'after_or_equal:from'],
        ];
    }
}
