<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use App\Http\Requests\Concerns\TenantScopedRules;
use Illuminate\Foundation\Http\FormRequest;
use OpenApi\Attributes as OA;

/**
 * Starts the live timer of the caller on a project, WBS node or ticket.
 */
#[OA\Schema(
    schema: 'ProjectsStartProjectTimerRequest',
    required: ['project_id', 'activity_type_code', 'is_billable'],
    properties: [
        new OA\Property(property: 'project_id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'wbs_node_id', type: 'string', format: 'uuid', nullable: true),
        new OA\Property(property: 'ticket_id', type: 'string', format: 'uuid', nullable: true),
        new OA\Property(property: 'activity_type_code', type: 'string', maxLength: 40),
        new OA\Property(property: 'is_billable', type: 'boolean'),
        new OA\Property(property: 'description', type: 'string', maxLength: 2000, nullable: true),
    ]
)]
final class StartProjectTimerRequest extends FormRequest
{
    use TenantScopedRules;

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
            'project_id' => ['required', 'uuid', $this->tenantOwns('projects')],
            'wbs_node_id' => ['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')],
            'ticket_id' => ['nullable', 'uuid', $this->tenantOwns('esm_tickets')],
            'activity_type_code' => ['required', 'string', 'max:40'],
            'is_billable' => ['required', 'boolean'],
            'description' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
