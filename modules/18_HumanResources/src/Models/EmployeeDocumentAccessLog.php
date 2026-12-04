<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use App\Models\User;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Append-only legal delivery proof log (Italian Legge 4/1953).
 *
 * @property Carbon $occurred_at
 */
final class EmployeeDocumentAccessLog extends BaseEnterpriseModel
{
    protected $table = 'employee_document_access_logs';

    protected function casts(): array
    {
        return [
            'occurred_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<EmployeeDocumentDelivery, $this>
     */
    public function delivery(): BelongsTo
    {
        return $this->belongsTo(EmployeeDocumentDelivery::class, 'delivery_id');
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
    public function actor(): BelongsTo
    {
        return $this->belongsTo(User::class, 'actor_user_id');
    }
}
