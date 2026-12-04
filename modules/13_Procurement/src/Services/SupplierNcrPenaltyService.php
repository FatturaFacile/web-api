<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Points the Non-Conformity Reports of a supplier take off its quality rating: supplier-defect NCRs opened in the period
 * (cancelled ones excluded), weighted by severity with the points the company configured in its procurement settings.
 * Shared by the procurement composite rating and the vendor rating of the supplier master.
 */
final readonly class SupplierNcrPenaltyService
{
    public function __construct(private ProcurementSettingsService $settings) {}

    /**
     * @return array{count: int, penalty: float, by_severity: array<string, int>}
     */
    public function penalty(string $tenantId, string $supplierId, string $from, string $to): array
    {
        $empty = ['count' => 0, 'penalty' => 0.0, 'by_severity' => ['minor' => 0, 'major' => 0, 'critical' => 0]];

        if (! Schema::hasTable('qi_ncrs')) {
            return $empty;
        }

        $counts = DB::table('qi_ncrs')
            ->where('tenant_id', $tenantId)
            ->where('supplier_id', $supplierId)
            ->where('source_type', 'supplier_defect')
            ->where('status', '!=', 'cancelled')
            ->whereNull('deleted_at')
            ->whereDate('opened_at', '>=', substr($from, 0, 10))
            ->whereDate('opened_at', '<=', substr($to, 0, 10))
            ->selectRaw('severity, COUNT(*) as total')
            ->groupBy('severity')
            ->pluck('total', 'severity');

        $settings = $this->settings->forTenant($tenantId);
        $points = ['minor' => (int) $settings->ncr_penalty_minor, 'major' => (int) $settings->ncr_penalty_major, 'critical' => (int) $settings->ncr_penalty_critical];
        $result = $empty;

        foreach ($points as $severity => $weight) {
            $total = (int) ($counts[$severity] ?? 0);
            $result['by_severity'][$severity] = $total;
            $result['count'] += $total;
            $result['penalty'] += $total * $weight;
        }

        return $result;
    }
}
