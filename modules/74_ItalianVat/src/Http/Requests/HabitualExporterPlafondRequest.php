<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ItalianVat\Services\HabitualExporterPlafondService;

/**
 * Mode and date of the plafond of the habitual exporter.
 */
final class HabitualExporterPlafondRequest extends FormRequest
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
            'mode' => ['nullable', Rule::in(HabitualExporterPlafondService::modes())],
            'as_of' => ['nullable', 'date'],
        ];
    }
}
