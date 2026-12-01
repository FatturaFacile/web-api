<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Queries;

use App\Models\Contact;
use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use DateTimeImmutable;
use Modules\ConsignmentStock\Application\Services\LotValuation;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Services\TrafficLightClassifier;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

/**
 * Dashboard KPIs: our goods at third parties (in the fiscal inventory), third party goods at our premises (insurance value only), the lots about to expire, the
 * overdue ones and the ones invoiced at the expiry.
 */
final class DashboardQuery
{
    public function __construct(
        private readonly LotValuation $valuation,
        private readonly TrafficLightClassifier $traffic,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function execute(?DateTimeImmutable $today = null): array
    {
        $today ??= new DateTimeImmutable('today');
        $lots = ConsignmentStockLotPosition::query()
            ->with('agreement')
            ->whereIn('status', LotStatus::openValues())
            ->where('remaining_open_qty_at_partner', '>', 0)
            ->get();
        $products = Product::query()->whereIn('id', $lots->pluck('product_id')->unique()->all())->get()->keyBy('id');
        $partners = Contact::query()->whereIn('id', $lots->pluck('agreement.partner_id')->filter()->unique()->all())->get()->keyBy('id');

        $ours = 0.0;
        $theirs = 0.0;
        $expiringSoon = 0;
        $expiringValue = 0.0;
        $overdue = 0;
        $byAgreement = [];

        foreach ($lots as $lot) {
            $agreement = $lot->agreement;
            $value = $this->valuation->value($lot, $products[$lot->product_id] ?? null, $agreement->direction);
            $days = $this->traffic->daysRemaining($today, $lot->statutory_1year_deadline_date->toDateTimeImmutable());

            if ($agreement->direction->isOutbound()) {
                $ours += $value;
            } else {
                $theirs += $value;
            }

            if ($days <= 0) {
                $overdue++;
            } elseif ($days <= TrafficLightClassifier::AMBER_DAYS) {
                $expiringSoon++;
                $expiringValue += $value;
            }

            $partner = $partners[$agreement->partner_id] ?? null;
            $row = $byAgreement[$agreement->id] ?? [
                'agreement_id' => (string) $agreement->id,
                'partner_name' => (string) ($partner?->company_name ?: trim((string) $partner?->first_name.' '.(string) $partner?->last_name)),
                'direction' => $agreement->direction->value,
                'value' => 0.0,
                'open_qty' => 0.0,
                'nearest_deadline_date' => null,
            ];
            $row['value'] = round($row['value'] + $value, 2);
            $row['open_qty'] = round($row['open_qty'] + $lot->remaining_open_qty_at_partner, 4);
            $deadline = $lot->statutory_1year_deadline_date->toDateString();
            $row['nearest_deadline_date'] = $row['nearest_deadline_date'] === null || $deadline < $row['nearest_deadline_date'] ? $deadline : $row['nearest_deadline_date'];
            $byAgreement[$agreement->id] = $row;
        }

        return [
            'currency' => (string) ($this->tenantContext->getTenant()?->default_currency ?? 'EUR'),
            'our_stock_at_third_parties_value' => round($ours, 2),
            'third_party_stock_at_our_premises_value' => round($theirs, 2),
            'balance_sheet_value' => round($ours, 2),
            'insurance_only_value' => round($theirs, 2),
            'expiring_soon_count' => $expiringSoon,
            'expiring_soon_value' => round($expiringValue, 2),
            'overdue_count' => $overdue,
            'auto_invoiced_count' => ConsignmentStockLotPosition::query()->where('status', LotStatus::ExpiredInvoiced->value)->count(),
            'open_lots_count' => $lots->count(),
            'by_agreement' => array_values($byAgreement),
        ];
    }
}
