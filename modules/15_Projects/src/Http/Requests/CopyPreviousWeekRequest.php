<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Projects\Http\Requests\Concerns\ValidatesIsoWeek;
use OpenApi\Attributes as OA;

/**
 * Clones the rows (and optionally the hours) of the previous week into the given week.
 */
#[OA\Schema(
    schema: 'ProjectsCopyPreviousWeekRequest',
    required: ['week_iso'],
    properties: [
        new OA\Property(property: 'week_iso', type: 'string', example: '2026-W49'),
        new OA\Property(property: 'include_hours', type: 'boolean', default: false),
    ]
)]
final class CopyPreviousWeekRequest extends FormRequest
{
    use ValidatesIsoWeek;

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
            'week_iso' => ['required', 'string', $this->isoWeekRule()],
            'include_hours' => ['sometimes', 'boolean'],
        ];
    }
}
