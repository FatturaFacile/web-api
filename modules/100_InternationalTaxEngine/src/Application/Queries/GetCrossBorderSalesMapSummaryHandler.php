<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Application\Services\ThresholdTracker;
use Modules\InternationalTaxEngine\Domain\Enums\BuyerType;
use Modules\InternationalTaxEngine\Domain\Services\Money;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;
use Modules\InternationalTaxEngine\Models\CrossBorderTransaction;

final readonly class GetCrossBorderSalesMapSummaryHandler
{
    public function __construct(private ThresholdTracker $thresholds) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetCrossBorderSalesMapSummaryQuery $query): array
    {
        $startMonth = $query->quarter === null ? 1 : ($query->quarter - 1) * 3 + 1;
        $from = CarbonImmutable::create($query->year, $startMonth, 1)->startOfDay();
        $to = $query->quarter === null ? $from->endOfYear()->startOfDay() : $from->addMonths(2)->endOfMonth()->startOfDay();

        $transactions = CrossBorderTransaction::query()->whereDate('supply_date', '>=', $from->toDateString())->whereDate('supply_date', '<=', $to->toDateString())->get();

        /** @var array<string, array{revenue: int, b2c: int, b2b: int, vat: int, documents: array<string, true>}> $countries */
        $countries = [];

        foreach ($transactions as $transaction) {
            $countries[$transaction->ship_to_country] ??= ['revenue' => 0, 'b2c' => 0, 'b2b' => 0, 'vat' => 0, 'documents' => []];
            $row = &$countries[$transaction->ship_to_country];
            $net = Money::toMinor((string) $transaction->net_amount_eur);
            $row['revenue'] += $net;
            $row[$transaction->buyer_type === BuyerType::B2cPrivateConsumer->value ? 'b2c' : 'b2b'] += $net;
            $row['vat'] += Money::toMinor((string) $transaction->vat_amount_eur);
            $row['documents'][$transaction->document_number] = true;
            unset($row);
        }

        ksort($countries);
        $state = $this->thresholds->stateOn($to);

        return [
            'year' => $query->year,
            'quarter' => $query->quarter,
            'period_start' => $from->toDateString(),
            'period_end' => $to->toDateString(),
            'countries' => array_map(static fn (string $iso, array $row): array => [
                'country_iso2' => $iso,
                'revenue_eur' => Money::fromMinor($row['revenue']),
                'b2c_revenue_eur' => Money::fromMinor($row['b2c']),
                'b2b_revenue_eur' => Money::fromMinor($row['b2b']),
                'vat_collected_eur' => Money::fromMinor($row['vat']),
                'transaction_count' => count($row['documents']),
            ], array_keys($countries), array_values($countries)),
            'totals' => [
                'revenue_eur' => Money::fromMinor(array_sum(array_column($countries, 'revenue'))),
                'b2c_revenue_eur' => Money::fromMinor(array_sum(array_column($countries, 'b2c'))),
                'b2b_revenue_eur' => Money::fromMinor(array_sum(array_column($countries, 'b2b'))),
                'vat_collected_eur' => Money::fromMinor(array_sum(array_column($countries, 'vat'))),
                'transaction_count' => $transactions->pluck('document_number')->unique()->count(),
            ],
            'thresholds' => [
                'oss' => $this->gauge($state->euVolumeEur, ThresholdState::OSS_THRESHOLD_EUR, $state->ossExceeded, $state->ossOptIn, 'EUR'),
                'ch_mail_order' => $this->gauge($state->chVolumeChf, ThresholdState::MAIL_ORDER_THRESHOLD_CHF, $state->mailOrderExceeded, $state->mailOrderOptIn, 'CHF'),
            ],
            'settings' => $this->thresholds->settings()->only(['fiscal_country', 'vies_active', 'vat_identification_number', 'oss_voluntary_opt_in', 'ioss_registered', 'ioss_number', 'ch_mail_order_opt_in', 'ch_mail_order_registered_at']),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function gauge(string $volume, string $limit, bool $exceeded, bool $optIn, string $currency): array
    {
        $percent = Money::toMinor($limit) === 0 ? 0 : min(100.0, Money::toMinor($volume) / Money::toMinor($limit) * 100);

        return [
            'volume' => $volume,
            'threshold' => $limit,
            'currency' => $currency,
            'percent' => round($percent, 2),
            'exceeded' => $exceeded,
            'voluntary_opt_in' => $optIn,
        ];
    }
}
