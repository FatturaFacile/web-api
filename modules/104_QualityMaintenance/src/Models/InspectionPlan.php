<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * Inspection plan (control plan) of a product, category or production order: a versioned list of characteristics to check. A plan is active or obsolete; changing an active plan means issuing a new revision.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $code
 * @property string $name
 * @property int $revision
 * @property string $status
 * @property string $scope
 * @property string|null $item_id
 * @property string|null $item_category
 * @property string|null $production_order_id
 * @property string|null $production_order_reference
 * @property array<string, mixed>|null $standards
 * @property string $sampling_method
 * @property string|null $aql_level
 * @property int|null $sample_size
 * @property string|null $description
 * @property bool $is_active
 * @property string|null $previous_revision_id
 * @property string|null $created_by
 */
final class InspectionPlan extends BaseEnterpriseModel
{
    public const array Scopes = ['incoming', 'in_process', 'final', 'periodic'];

    public const array Statuses = ['draft', 'active', 'obsolete'];

    public const array SamplingMethods = ['full', 'fixed', 'aql'];

    protected $table = 'qmc_inspection_plans';

    protected function casts(): array
    {
        return [
            'revision' => 'integer',
            'standards' => 'array',
            'sample_size' => 'integer',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<InspectionPlanItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(InspectionPlanItem::class, 'plan_id')->orderBy('sort_order')->orderBy('characteristic_code');
    }
}
