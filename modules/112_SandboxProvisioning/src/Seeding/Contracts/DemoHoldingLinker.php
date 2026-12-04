<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Contracts;

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;

/**
 * Links the two cloned tenants of the dual-country holding demo: group and ownership structure, intercompany invoices mirrored on both sides, reciprocal
 * reconciliation and the consolidation data. It runs after both templates were cloned into the parent (Swiss) and the subsidiary (Italian) tenants of one
 * environment, so it finds the rows of each side by their natural keys (codes, numbers), never by the ids of the template.
 */
interface DemoHoldingLinker
{
    /**
     * Writes the group links. Returns what was linked, stored in the metadata of the environment as `group_links`
     * (for example {"ownership_percent": 100, "intercompany_invoices": 12, "consolidation_periods": 12}).
     *
     * @return array<string, mixed>
     */
    public function link(Tenant $parent, Tenant $subsidiary, DemoSeedBlueprint $holding, CarbonImmutable $anchorDate): array;
}
