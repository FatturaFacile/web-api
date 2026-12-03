<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use OpenApi\Attributes as OA;

/**
 * Approves several entries (project manager level, entry_ids) or several weeks (line manager level, period_ids).
 */
#[OA\Schema(
    schema: 'ProjectsBulkApproveTimesheetRequest',
    properties: [
        new OA\Property(property: 'entry_ids', type: 'array', items: new OA\Items(type: 'string', format: 'uuid')),
        new OA\Property(property: 'period_ids', type: 'array', items: new OA\Items(type: 'string', format: 'uuid')),
    ]
)]
final class BulkApproveTimesheetRequest extends FormRequest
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
            'entry_ids' => ['required_without:period_ids', 'array', 'min:1', 'max:500'],
            'entry_ids.*' => ['uuid', 'distinct'],
            'period_ids' => ['required_without:entry_ids', 'array', 'min:1', 'max:200'],
            'period_ids.*' => ['uuid', 'distinct'],
        ];
    }
}
