<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;

/**
 * Compile an obligation into a new declaration run (optionally in a non default export format of the survey).
 */
final class CompileSurveyRequest extends FormRequest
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
            'export_format' => ['sometimes', 'nullable', Rule::enum(ExportFormat::class)],
        ];
    }
}
