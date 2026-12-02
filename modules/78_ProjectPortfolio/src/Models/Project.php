<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\SoftDeletes;
use Modules\ProjectPortfolio\Enums\BillingModel;
use Modules\ProjectPortfolio\Enums\PaDocumentType;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Enums\ProjectType;
use Symfony\Component\HttpKernel\Exception\NotFoundHttpException;

final class Project extends BaseEnterpriseModel
{
    use HasFactory;
    use SoftDeletes;

    protected $table = 'projects';

    /** @var list<string> */
    protected $fillable = [
        'tenant_id',
        'legal_entity_id',
        'project_code',
        'name',
        'description',
        'customer_id',
        'project_manager_id',
        'project_type',
        'billing_model',
        'cost_center_id',
        'start_date',
        'target_end_date',
        'status',
        'cup_code',
        'cig_code',
        'contract_number',
        'convention_code',
        'pa_document_type',
        'is_template',
        'template_name',
        'planned_hours',
        'actual_hours',
        'planned_cost',
        'actual_cost',
        'planned_revenue',
        'percent_complete',
    ];

    /** @return array<string, string> */
    protected function casts(): array
    {
        return [
            'project_type' => ProjectType::class,
            'billing_model' => BillingModel::class,
            'status' => ProjectStatus::class,
            'pa_document_type' => PaDocumentType::class,
            'start_date' => 'date',
            'target_end_date' => 'date',
            'is_template' => 'boolean',
            'planned_hours' => 'decimal:2',
            'actual_hours' => 'decimal:2',
            'planned_cost' => 'decimal:2',
            'actual_cost' => 'decimal:2',
            'planned_revenue' => 'decimal:2',
            'percent_complete' => 'decimal:2',
        ];
    }

    /**
     * A WBS node, dependency or baseline of another project is not reachable through this project, even inside the
     * same tenant: the route would otherwise act on a record the URL does not name.
     */
    public function ensureOwns(WbsNode|TaskDependency|ProjectBaseline $child): void
    {
        if ((string) $child->project_id !== (string) $this->id) {
            throw new NotFoundHttpException;
        }
    }

    /** @return HasMany<WbsNode, $this> */
    public function wbsNodes(): HasMany
    {
        return $this->hasMany(WbsNode::class, 'project_id');
    }

    /** @return HasMany<TaskDependency, $this> */
    public function dependencies(): HasMany
    {
        return $this->hasMany(TaskDependency::class, 'project_id');
    }

    /** @return HasMany<ProjectBaseline, $this> */
    public function baselines(): HasMany
    {
        return $this->hasMany(ProjectBaseline::class, 'project_id');
    }
}
