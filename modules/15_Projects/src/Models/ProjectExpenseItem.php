<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One line of a project expense report (Mod 080).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $expense_report_id
 * @property CarbonInterface $expense_date
 * @property string $project_id
 * @property string|null $wbs_node_id
 * @property string $category_code
 * @property string $description
 * @property string $amount Gross amount in the currency of the line.
 * @property string $currency
 * @property string $exchange_rate Rate from the line currency to the report currency.
 * @property string $vat_rate
 * @property string $vat_amount
 * @property bool $is_billable
 * @property bool $is_reimbursable
 * @property string|null $mileage_km
 * @property string|null $mileage_rate
 * @property string|null $receipt_path
 * @property string|null $receipt_original_name
 * @property string $billing_status
 * @property string|null $sales_invoice_line_id
 * @property string|null $project_cost_entry_id
 */
final class ProjectExpenseItem extends BaseEnterpriseModel
{
    public const array Categories = ['TRAVEL', 'MEALS', 'LODGING', 'MILEAGE', 'MATERIALS', 'OTHER'];

    protected $table = 'project_expense_items';

    protected function casts(): array
    {
        return [
            'expense_date' => 'date',
            'amount' => 'decimal:2',
            'exchange_rate' => 'decimal:6',
            'vat_rate' => 'decimal:2',
            'vat_amount' => 'decimal:2',
            'is_billable' => 'boolean',
            'is_reimbursable' => 'boolean',
            'mileage_km' => 'decimal:2',
            'mileage_rate' => 'decimal:4',
        ];
    }

    /**
     * @return BelongsTo<ProjectExpenseReport, $this>
     */
    public function report(): BelongsTo
    {
        return $this->belongsTo(ProjectExpenseReport::class, 'expense_report_id');
    }

    /**
     * @return BelongsTo<Project, $this>
     */
    public function project(): BelongsTo
    {
        return $this->belongsTo(Project::class, 'project_id');
    }
}
