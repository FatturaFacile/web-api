<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests\Concerns;

use App\Http\Requests\Concerns\TenantScopedRules;
use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Modules\ProjectPortfolio\Models\Project;

/**
 * Rules shared by the requests of the project portfolio. Every reference to another record is checked against the
 * active tenant, so an id of another company never reaches a command (cross-tenant id injection).
 */
trait ValidatesProjectReferences
{
    use TenantScopedRules;

    /**
     * @return array<string, list<mixed>>
     */
    protected function projectReferenceRules(): array
    {
        return [
            'customer_id' => ['nullable', 'uuid', $this->tenantOwns('contacts')],
            'project_manager_id' => ['nullable', 'uuid', $this->tenantMember()],
            'cost_center_id' => ['nullable', 'uuid', $this->tenantExists('cost_centers')],
            'legal_entity_id' => ['nullable', 'uuid'],
        ];
    }

    /**
     * The WBS node must belong to the project of the route (and so to the active tenant).
     */
    protected function projectNodeExists(): Exists
    {
        return Rule::exists('wbs_nodes', 'id')
            ->where('tenant_id', app(TenantContext::class)->getTenantId())
            ->where('project_id', $this->routeProjectId())
            ->whereNull('deleted_at');
    }

    protected function routeProjectId(): ?string
    {
        $project = $this->route('project');

        return match (true) {
            $project instanceof Project => (string) $project->id,
            is_string($project) => $project,
            default => null,
        };
    }
}
