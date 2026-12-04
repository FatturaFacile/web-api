<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Month of a project for the timesheet matrix.
 */
final class MatrixRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'project_id' => ['required', 'uuid'],
            'year' => ['required', 'integer', 'between:2000,2100'],
            'month' => ['required', 'integer', 'between:1,12'],
        ];
    }
}
