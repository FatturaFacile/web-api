<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating\Kpi;

use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Support\Decimal;
use Modules\Quality\Models\QmsNonconformity;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\ValueObjects\KpiContext;
use Modules\SupplierPortal\ValueObjects\KpiResult;

/**
 * Quality of the incoming goods: the share of the received quantity that was kept (accepted without inspection, or
 * released by the incoming inspection, less returns; the procurement acceptance rate) minus a penalty for the supplier
 * non-conformity reports (NCR) detected in the window. An NCR costs 2 points (minor), 5 (major) or 15 (critical), half
 * once closed, to a maximum of 50. A supplier with NCRs but no receipts starts from 100.
 */
final class IncomingQualityKpiCalculator implements KpiCalculator
{
    /**
     * Penalty points of an open NCR by severity.
     *
     * @var array<string, string>
     */
    public const array SeverityPoints = ['minor' => '2', 'major' => '5', 'critical' => '15'];

    public const string MaxPenalty = '50';

    public function kpi(): VendorRatingKpi
    {
        return VendorRatingKpi::Quality;
    }

    public function calculate(KpiContext $context): KpiResult
    {
        $acceptance = $context->performance['quality_acceptance_rate'];
        $lots = $this->lotStatistics($context);
        $ncr = $this->nonconformityPenalty($context);

        if ($acceptance === null && $ncr['count'] === 0) {
            return new KpiResult(VendorRatingKpi::Quality, null, $this->sample($acceptance, $lots, $ncr));
        }

        $value = Decimal::max('0', Decimal::sub($acceptance ?? '100', $ncr['penalty'], 2), 2);

        return new KpiResult(VendorRatingKpi::Quality, $value, $this->sample($acceptance, $lots, $ncr));
    }

    /**
     * @param  array{lines: int, inspected: int, rejected: int}  $lots
     * @param  array{count: int, open: int, penalty: string}  $ncr
     * @return array<string, int|string|null>
     */
    private function sample(?string $acceptance, array $lots, array $ncr): array
    {
        return [
            'receipt_lines' => $lots['lines'],
            'inspected_lines' => $lots['inspected'],
            'rejected_lines' => $lots['rejected'],
            'rejected_lines_percent' => $lots['lines'] > 0 ? Decimal::percentOf((string) $lots['rejected'], (string) $lots['lines'], 2) : null,
            'acceptance_rate' => $acceptance,
            'ncr_count' => $ncr['count'],
            'ncr_open' => $ncr['open'],
            'ncr_penalty' => $ncr['penalty'],
        ];
    }

    /**
     * @return array{lines: int, inspected: int, rejected: int}
     */
    private function lotStatistics(KpiContext $context): array
    {
        $lines = PurchaseReceiptLine::query()
            ->whereHas('receipt', static fn ($receipt) => $receipt->whereDate('received_date', '>=', $context->from)->whereDate('received_date', '<=', $context->to)
                ->whereHas('purchaseOrder', static fn ($order) => $order->where('supplier_id', $context->supplierId())))
            ->get(['id', 'inspection_status', 'quantity_rejected']);

        return [
            'lines' => $lines->count(),
            'inspected' => $lines->filter(static fn (PurchaseReceiptLine $line): bool => $line->inspection_status !== 'not_required')->count(),
            'rejected' => $lines->filter(static fn (PurchaseReceiptLine $line): bool => Decimal::isPositive((string) $line->quantity_rejected))->count(),
        ];
    }

    /**
     * @return array{count: int, open: int, penalty: string}
     */
    private function nonconformityPenalty(KpiContext $context): array
    {
        $parties = array_values(array_unique(array_filter([(string) $context->supplier->contact_id, $context->supplierId()], static fn (string $id): bool => $id !== '')));

        $reports = QmsNonconformity::query()
            ->where('source', 'supplier')
            ->whereIn('contact_id', $parties)
            ->where('status', '!=', 'cancelled')
            ->whereDate('detected_at', '>=', $context->from)
            ->whereDate('detected_at', '<=', $context->to)
            ->get(['id', 'severity', 'status']);

        $penalty = '0';
        $open = 0;

        foreach ($reports as $report) {
            $points = self::SeverityPoints[$report->severity] ?? self::SeverityPoints['minor'];
            $isOpen = $report->isOpen();
            $open += $isOpen ? 1 : 0;
            $penalty = Decimal::add($penalty, $isOpen ? $points : Decimal::mul($points, '0.5', 2), 2);
        }

        return ['count' => $reports->count(), 'open' => $open, 'penalty' => Decimal::min($penalty, self::MaxPenalty, 2)];
    }
}
