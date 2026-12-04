<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Projects\Http\Requests\Concerns\ValidatesIsoWeek;
use OpenApi\Attributes as OA;

/**
 * Sends the week of the caller for approval. A discrepancy with the clocked attendance has to be acknowledged.
 */
#[OA\Schema(
    schema: 'ProjectsSubmitWeeklyTimesheetRequest',
    required: ['week_iso'],
    properties: [
        new OA\Property(property: 'week_iso', type: 'string', example: '2026-W49'),
        new OA\Property(property: 'acknowledge_discrepancy', type: 'boolean', default: false),
        new OA\Property(property: 'discrepancy_note', type: 'string', maxLength: 1000, nullable: true),
    ]
)]
final class SubmitWeeklyTimesheetRequest extends FormRequest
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
            'acknowledge_discrepancy' => ['sometimes', 'boolean'],
            'discrepancy_note' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
