<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\GrantsInnovation\Domain\Enums\ProjectStatus;
use Modules\GrantsInnovation\Domain\Enums\ProjectType;

/**
 * Subsidised project (Transizione 5.0, Industria 4.0, R&D credit, Innosuisse, SEFRI / Horizon, regional grant with CUP).
 *
 * @property string|null $company_id
 * @property string $code
 * @property string $title
 * @property ProjectType $project_type
 * @property string|null $cup_code
 * @property string $granting_authority
 * @property string|null $external_portal_ref
 * @property string|null $statutory_clause_template
 * @property CarbonInterface|null $start_date
 * @property CarbonInterface|null $end_date
 * @property string $currency
 * @property string $total_approved_budget
 * @property string $approved_grant_amount
 * @property string $cash_contribution_budget
 * @property string $in_kind_contribution_budget
 * @property bool $double_dipping_strict_lock
 * @property ProjectStatus $status
 * @property string|null $project_manager_user_id
 */
final class InnovationProject extends BaseEnterpriseModel
{
    protected $table = 'grants_innovation_projects';

    protected function casts(): array
    {
        return [
            'project_type' => ProjectType::class,
            'status' => ProjectStatus::class,
            'start_date' => 'date',
            'end_date' => 'date',
            'total_approved_budget' => 'decimal:2',
            'approved_grant_amount' => 'decimal:2',
            'cash_contribution_budget' => 'decimal:2',
            'in_kind_contribution_budget' => 'decimal:2',
            'double_dipping_strict_lock' => 'boolean',
        ];
    }

    /** @return HasMany<Transition50Dossier, $this> */
    public function dossiers(): HasMany
    {
        return $this->hasMany(Transition50Dossier::class, 'project_id');
    }

    /** @return HasMany<RdInnosuisseTimesheet, $this> */
    public function timesheets(): HasMany
    {
        return $this->hasMany(RdInnosuisseTimesheet::class, 'project_id');
    }

    /** @return HasMany<Milestone, $this> */
    public function milestones(): HasMany
    {
        return $this->hasMany(Milestone::class, 'project_id');
    }
}
