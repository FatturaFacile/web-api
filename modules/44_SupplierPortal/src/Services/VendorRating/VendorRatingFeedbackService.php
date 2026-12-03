<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating;

use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;

/**
 * Improvement hints for a supplier, from its own rating only: the KPI that costs the most points, a tip for every KPI
 * below 85, the blocking issues of its dossier and the documents about to expire. Every hint has a stable code (translation
 * key VENDOR_RATING.HINT.<CODE> in the frontend dictionary, lang vendor_rating.hints.<code> in the backend), the parameters
 * of its text and the text in the language of the request. Never contains internal notes, other suppliers or benchmarks.
 */
final class VendorRatingFeedbackService
{
    /**
     * Below this value a KPI gets its own improvement tip.
     */
    public const string TipBelow = '85';

    /**
     * Documents expiring within this many days are listed.
     */
    public const int ExpiringWithinDays = 60;

    /**
     * @var array<string, string>
     */
    private const array KpiTips = ['delivery' => 'TIP_DELIVERY', 'quality' => 'TIP_QUALITY', 'price' => 'TIP_PRICE', 'compliance' => 'TIP_COMPLIANCE'];

    /**
     * @return list<array{code: string, kpi: ?string, severity: string, params: array<string, string|int|null>, message: string}>
     */
    public function hints(VendorRatingSnapshot $snapshot): array
    {
        $hints = [];
        $worst = $this->mostCostlyKpi($snapshot);

        if ($worst !== null) {
            $hints[] = $this->hint('WEAKEST_KPI', $worst['kpi'], 'high', ['kpi' => $this->kpiName($worst['kpi']), 'value' => $worst['value'], 'points_lost' => $worst['lost']]);
        }

        foreach (VendorRatingKpi::cases() as $kpi) {
            $row = $snapshot->kpis[$kpi->value] ?? null;

            if ($row === null || $row['value'] === null || Decimal::cmp($row['value'], self::TipBelow, 2) >= 0) {
                continue;
            }

            $hints[] = $this->hint(self::KpiTips[$kpi->value], $kpi->value, 'medium', ['kpi' => $this->kpiName($kpi->value), 'value' => $row['value']]);
        }

        foreach ($snapshot->blocking_reasons ?? [] as $reason) {
            $hints[] = $this->hint('COMPLIANCE_BLOCKED', VendorRatingKpi::Compliance->value, 'critical', ['document' => $reason['code'], 'reason' => $reason['reason']]);
        }

        foreach ($this->expiringDocuments((string) $snapshot->tenant_id, (string) $snapshot->supplier_id) as $document) {
            $hints[] = $this->hint('DOCUMENT_EXPIRING', VendorRatingKpi::Compliance->value, 'medium', $document);
        }

        return $hints === [] ? [$this->hint('KEEP_UP', null, 'info', [])] : $hints;
    }

    /**
     * The KPI with data that costs the most points: (100 - value) x renormalised weight. Null when nothing is lost.
     *
     * @return array{kpi: string, value: string, lost: string}|null
     */
    private function mostCostlyKpi(VendorRatingSnapshot $snapshot): ?array
    {
        $best = null;
        $bestLost = '0';

        foreach (VendorRatingKpi::cases() as $kpi) {
            $row = $snapshot->kpis[$kpi->value] ?? null;

            if ($row === null || $row['value'] === null || $row['effective_weight'] === null) {
                continue;
            }

            $lost = Decimal::div(Decimal::mul(Decimal::sub('100', $row['value'], 2), $row['effective_weight'], 4), '100', 2);

            if (Decimal::cmp($lost, $bestLost, 2) > 0) {
                $bestLost = $lost;
                $best = ['kpi' => $kpi->value, 'value' => $row['value'], 'lost' => $lost];
            }
        }

        return $best;
    }

    /**
     * @return list<array{document: string, days: int, date: string}>
     */
    private function expiringDocuments(string $tenantId, string $supplierId): array
    {
        $today = now()->startOfDay();

        return SupplierDocumentSubmission::query()
            ->with('requirement')
            ->where('tenant_id', $tenantId)
            ->where('supplier_id', $supplierId)
            ->where('status', SupplierDocumentSubmission::Accepted)
            ->whereNotNull('expires_at')
            ->whereDate('expires_at', '>=', $today->toDateString())
            ->whereDate('expires_at', '<=', $today->copy()->addDays(self::ExpiringWithinDays)->toDateString())
            ->orderBy('expires_at')
            ->limit(10)
            ->get()
            ->map(static fn (SupplierDocumentSubmission $submission): array => [
                'document' => (string) ($submission->requirement->name ?? ''),
                'days' => (int) $today->diffInDays($submission->expires_at->copy()->startOfDay()),
                'date' => $submission->expires_at->toDateString(),
            ])
            ->all();
    }

    private function kpiName(string $kpi): string
    {
        return (string) __('vendor_rating.kpis.'.$kpi.'.name');
    }

    /**
     * @param  array<string, string|int|null>  $params
     * @return array{code: string, kpi: ?string, severity: string, params: array<string, string|int|null>, message: string}
     */
    private function hint(string $code, ?string $kpi, string $severity, array $params): array
    {
        $replace = array_map(static fn (string|int|null $value): string => (string) $value, $params);

        if (isset($params['reason'])) {
            $replace['reason'] = (string) __('vendor_rating.reasons.'.$params['reason']);
        }

        return [
            'code' => $code,
            'kpi' => $kpi,
            'severity' => $severity,
            'params' => $params,
            'message' => (string) __('vendor_rating.hints.'.$code, $replace),
        ];
    }
}
