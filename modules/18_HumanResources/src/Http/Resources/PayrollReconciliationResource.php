<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\HumanResources\Services\Reconciliation\ReconciliationReport;

/**
 * The reconciliation of a month: summary, payable hours per employee and in total, and one page of anomalies.
 *
 * @property ReconciliationReport $resource
 */
final class PayrollReconciliationResource extends JsonResource
{
    /**
     * @param  array{items: list<array<string, mixed>>, total: int, page: int, per_page: int, last_page: int}  $anomalyPage
     */
    public function __construct(ReconciliationReport $report, private readonly array $anomalyPage)
    {
        parent::__construct($report);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'year' => $this->resource->year,
            'month' => $this->resource->month,
            'from' => $this->resource->from,
            'to' => $this->resource->to,
            'closing_status' => $this->resource->closingStatus,
            'closing_id' => $this->resource->closingId,
            'summary' => $this->resource->summary(),
            'totals' => $this->resource->totals,
            'employees' => $this->resource->employees,
            'anomalies' => $this->anomalyPage['items'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function with(Request $request): array
    {
        return [
            'success' => true,
            'message' => __('hr_reconciliation.checked'),
            'meta' => [
                'anomalies' => [
                    'current_page' => $this->anomalyPage['page'],
                    'per_page' => $this->anomalyPage['per_page'],
                    'total' => $this->anomalyPage['total'],
                    'last_page' => $this->anomalyPage['last_page'],
                ],
            ],
        ];
    }
}
