<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Creates or replaces (while draft or rejected) a project expense report with its lines. Mileage lines are priced as
 * kilometres times rate.
 */
final readonly class UpsertExpenseReportCommand
{
    /**
     * @param  list<array{id?: string|null, expense_date: string, project_id: string, wbs_node_id?: string|null, category_code: string, description: string, amount?: string|int|float|null, currency?: string|null, exchange_rate?: string|int|float|null, vat_rate?: string|int|float|null, is_billable?: bool, is_reimbursable?: bool, mileage_km?: string|int|float|null, mileage_rate?: string|int|float|null}>  $items
     */
    public function __construct(
        public string $employeeId,
        public ?string $reportId,
        public string $title,
        public string $periodStart,
        public string $periodEnd,
        public string $currency,
        public array $items,
        public string $actorId,
    ) {}
}
