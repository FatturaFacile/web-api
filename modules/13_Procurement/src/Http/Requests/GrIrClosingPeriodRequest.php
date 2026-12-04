<?php

declare(strict_types=1);

namespace Modules\Procurement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The month of a GR/IR closing (YYYY-MM): preview and run.
 */
final class GrIrClosingPeriodRequest extends FormRequest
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
            'period' => ['required', 'date_format:Y-m'],
        ];
    }

    /**
     * The period comes from the query string of the preview and from the body of the run.
     *
     * @return array<string, mixed>
     */
    public function validationData(): array
    {
        return $this->all() + $this->query();
    }
}
