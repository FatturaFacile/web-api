<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use App\Models\User;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Employee Self-Service (ESS) profile/IBAN/domicile change request pending HR approval.
 *
 * @property array<string, mixed> $proposed_payload_encrypted
 * @property Carbon|null $reviewed_at
 */
final class EmployeeProfileChangeRequest extends BaseEnterpriseModel
{
    protected $table = 'employee_profile_change_requests';

    protected function casts(): array
    {
        return [
            'proposed_payload_encrypted' => 'encrypted:array',
            'reviewed_at' => 'datetime',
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
     * @return BelongsTo<User, $this>
     */
    public function requestedBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'requested_by_user_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function reviewedBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'reviewed_by_user_id');
    }
}
