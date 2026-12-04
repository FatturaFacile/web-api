<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use App\Http\Requests\Concerns\TenantScopedRules;
use Illuminate\Foundation\Http\FormRequest;
use Modules\Projects\Http\Requests\Concerns\ValidatesIsoWeek;
use OpenApi\Attributes as OA;

/**
 * The whole weekly grid of the caller: each row a project, WBS node, ticket, activity and billable flag, each cell the
 * hours (and an optional note) of one day. Cells that are missing or zero delete the entry of that day.
 */
#[OA\Schema(
    schema: 'ProjectsSaveTimesheetMatrixRequest',
    required: ['week_iso', 'rows'],
    properties: [
        new OA\Property(property: 'week_iso', type: 'string', example: '2026-W49'),
        new OA\Property(property: 'rows', type: 'array', items: new OA\Items(type: 'object')),
    ]
)]
final class SaveTimesheetMatrixRequest extends FormRequest
{
    use TenantScopedRules;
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
            'rows' => ['present', 'array', 'max:200'],
            'rows.*.project_id' => ['required', 'uuid', $this->tenantOwns('projects')],
            'rows.*.wbs_node_id' => ['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')],
            'rows.*.ticket_id' => ['nullable', 'uuid', $this->tenantOwns('esm_tickets')],
            'rows.*.activity_type_code' => ['required', 'string', 'max:40'],
            'rows.*.is_billable' => ['required', 'boolean'],
            'rows.*.cells' => ['present', 'array', 'max:7'],
            'rows.*.cells.*.hours' => ['required', 'numeric', 'gte:0', 'max:24'],
            'rows.*.cells.*.description' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
