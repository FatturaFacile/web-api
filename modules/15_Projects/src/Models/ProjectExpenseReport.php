<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use App\Models\User;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * The project expense report of an employee (Mod 080): itemised lines in CHF or EUR with receipts, approved by a
 * manager. Approval books the project cost, queues the billable lines for invoicing and the reimbursable amount for
 * payroll and accounting.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $company_id
 * @property string $employee_id
 * @property CarbonInterface $period_start
 * @property CarbonInterface $period_end
 * @property string $title
 * @property string $currency
 * @property string $total_amount
 * @property string $billable_amount
 * @property string $reimbursable_amount
 * @property string $status
 * @property CarbonInterface|null $submitted_at
 * @property string|null $approved_by
 * @property CarbonInterface|null $approved_at
 * @property string|null $rejected_by
 * @property CarbonInterface|null $rejected_at
 * @property string|null $rejection_reason
 * @property CarbonInterface|null $paid_at
 * @property string|null $workflow_instance_id
 */
final class ProjectExpenseReport extends BaseEnterpriseModel
{
    public const string Draft = 'Draft';

    public const string Submitted = 'Submitted';

    public const string Approved = 'Approved';

    public const string Rejected = 'Rejected';

    public const string Paid = 'Paid';

    /** Statuses in which the employee can still change the report. */
    public const array EditableStatuses = [self::Draft, self::Rejected];

    protected $table = 'project_expense_reports';

    protected function casts(): array
    {
        return [
            'period_start' => 'date',
            'period_end' => 'date',
            'total_amount' => 'decimal:2',
            'billable_amount' => 'decimal:2',
            'reimbursable_amount' => 'decimal:2',
            'submitted_at' => 'datetime',
            'approved_at' => 'datetime',
            'rejected_at' => 'datetime',
            'paid_at' => 'datetime',
        ];
    }

    public function isEditable(): bool
    {
        return in_array($this->status, self::EditableStatuses, true);
    }

    /**
     * @return HasMany<ProjectExpenseItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(ProjectExpenseItem::class, 'expense_report_id')->orderBy('expense_date');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(User::class, 'employee_id');
    }
}
