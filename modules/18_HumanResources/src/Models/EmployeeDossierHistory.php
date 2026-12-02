<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use App\Models\User;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Immutable temporal audit ledger for employee dossier and contract amendments.
 *
 * @property Carbon $effective_date
 * @property Carbon $recorded_at
 * @property array<string, mixed>|null $previous_snapshot_encrypted
 * @property array<string, mixed>|null $new_snapshot_encrypted
 */
final class EmployeeDossierHistory extends BaseEnterpriseModel
{
    protected $table = 'employee_dossier_history';

    protected function casts(): array
    {
        return [
            'effective_date' => 'date',
            'recorded_at' => 'datetime',
            'previous_snapshot_encrypted' => 'encrypted:array',
            'new_snapshot_encrypted' => 'encrypted:array',
        ];
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }

    /**
     * @return BelongsTo<EmploymentContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(EmploymentContract::class, 'contract_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function recordedBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'recorded_by_user_id');
    }
}
