<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\Services\IsinValidator;
use Modules\FxHedgingTreasury\Domain\Services\SecuritiesMath;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\SecuritiesRepository;
use Modules\FxHedgingTreasury\Models\SecuritiesInvestmentPortfolio;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Securities and liquidity investment portfolio (dossier titoli): positions with their ISIN, the valuation of a position (market value, unrealised result and
 * accrued coupon / rateo) and the portfolio overview with the KPIs.
 */
final readonly class SecuritiesService
{
    public function __construct(
        private TenantProfile $profile,
        private SecuritiesRepository $repository,
        private MarketRateService $rates,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, SecuritiesInvestmentPortfolio>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return $this->repository->paginate($filters, $perPage);
    }

    public function find(string $id): SecuritiesInvestmentPortfolio
    {
        return $this->repository->find($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $actorId): SecuritiesInvestmentPortfolio
    {
        $attributes = $this->attributes($data);

        return SecuritiesInvestmentPortfolio::query()->create($attributes + [
            'quantity_nominal' => '0.0000', 'average_purchase_price' => '0.000000', 'current_market_price' => '0.000000', 'accrued_coupon_rateo' => '0.00',
            'unrealized_pnl' => '0.00', 'realized_pnl' => '0.00', 'income_received' => '0.00', 'status' => 'open', 'created_by' => $actorId,
        ]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): SecuritiesInvestmentPortfolio
    {
        $holding = $this->repository->find($id);
        $holding->forceFill($this->attributes($data + [
            'company_id' => $holding->company_id, 'custody_bank_account_id' => $holding->custody_bank_account_id, 'isin_code' => $holding->isin_code,
            'security_name' => $holding->security_name, 'issuer_name' => $holding->issuer_name, 'currency' => $holding->currency, 'asset_class' => $holding->asset_class->value,
            'coupon_rate' => $holding->coupon_rate, 'coupon_frequency' => $holding->coupon_frequency, 'purchase_date' => $holding->purchase_date?->toDateString(),
            'maturity_date' => $holding->maturity_date?->toDateString(),
        ]))->save();

        return $this->refreshValuation($holding, CarbonImmutable::today());
    }

    /**
     * Recomputes the unrealised result and the accrued coupon (rateo) of a position at a date.
     */
    public function refreshValuation(SecuritiesInvestmentPortfolio $holding, CarbonImmutable $asOf): SecuritiesInvestmentPortfolio
    {
        $quantity = (string) $holding->quantity_nominal;
        $open = Dec::isPositive($quantity);

        $holding->forceFill([
            'unrealized_pnl' => $open ? SecuritiesMath::unrealizedPnl($holding->asset_class, $quantity, (string) $holding->average_purchase_price, (string) $holding->current_market_price) : '0.00',
            'accrued_coupon_rateo' => $open ? SecuritiesMath::accruedInterest(
                $holding->asset_class, $quantity, $holding->coupon_rate === null ? null : (string) $holding->coupon_rate, (string) $holding->coupon_frequency,
                $holding->purchase_date?->toImmutable(), $holding->maturity_date?->toImmutable(), $asOf,
            ) : '0.00',
        ])->save();

        return $holding;
    }

    /**
     * Portfolio KPIs: total market value (clean price), accrued coupon, unrealised result, income and yield, per currency, per asset class and in the
     * reporting currency (positions in a currency without a rate are listed and left out of the reporting totals).
     *
     * @return array<string, mixed>
     */
    public function overview(CarbonImmutable $asOf): array
    {
        $reporting = $this->profile->reportingCurrency();
        $holdings = $this->repository->open();
        $byCurrency = [];
        $byClass = [];
        $totals = ['market_value' => '0', 'accrued_rateo' => '0', 'cost' => '0', 'unrealized_pnl' => '0', 'realized_pnl' => '0', 'annual_income' => '0', 'income_received' => '0'];
        $unconverted = [];

        foreach ($holdings as $holding) {
            $quantity = (string) $holding->quantity_nominal;
            $values = [
                'market_value' => SecuritiesMath::amount($holding->asset_class, $quantity, (string) $holding->current_market_price),
                'accrued_rateo' => (string) $holding->accrued_coupon_rateo,
                'cost' => SecuritiesMath::amount($holding->asset_class, $quantity, (string) $holding->average_purchase_price),
                'unrealized_pnl' => (string) $holding->unrealized_pnl,
                'realized_pnl' => (string) $holding->realized_pnl,
                'annual_income' => SecuritiesMath::annualIncome($holding->asset_class, $quantity, $holding->coupon_rate === null ? null : (string) $holding->coupon_rate),
                'income_received' => (string) $holding->income_received,
            ];

            $currency = (string) $holding->currency;
            $byCurrency[$currency] ??= array_fill_keys(array_keys($totals), '0') + ['positions' => 0];
            $byCurrency[$currency]['positions']++;

            foreach ($values as $field => $value) {
                $byCurrency[$currency][$field] = Dec::add($byCurrency[$currency][$field], $value);
            }

            $rate = $this->rates->spot($currency, $reporting, $asOf);

            if ($rate === null) {
                $unconverted[$currency] = true;

                continue;
            }

            $class = $holding->asset_class->value;
            $byClass[$class] ??= array_fill_keys(array_keys($totals), '0') + ['positions' => 0];
            $byClass[$class]['positions']++;

            foreach ($values as $field => $value) {
                $converted = Dec::mul($value, $rate);
                $byClass[$class][$field] = Dec::add($byClass[$class][$field], $converted);
                $totals[$field] = Dec::add($totals[$field], $converted);
            }
        }

        $money = static fn (array $row): array => array_map(static fn (string|int $v): string|int => is_int($v) ? $v : Dec::money($v), $row);
        $yield = static fn (string $income, string $value): ?string => Dec::isZero($value) ? null : Dec::round(Dec::mul(Dec::div($income, $value), '100'), 4);

        $currencies = [];

        foreach ($byCurrency as $currency => $row) {
            $currencies[$currency] = $money($row) + ['yield_percent' => $yield($row['annual_income'], $row['market_value'])];
        }

        $classes = [];

        foreach ($byClass as $class => $row) {
            $classes[$class] = $money($row) + ['yield_percent' => $yield($row['annual_income'], $row['market_value'])];
        }

        return [
            'as_of' => $asOf->toDateString(),
            'reporting_currency' => $reporting,
            'positions' => $holdings->count(),
            'totals' => $money($totals) + ['total_value' => Dec::money(Dec::add($totals['market_value'], $totals['accrued_rateo'])), 'yield_percent' => $yield($totals['annual_income'], $totals['market_value'])],
            'by_currency' => $currencies,
            'by_asset_class' => $classes,
            'currencies_without_rate' => array_keys($unconverted),
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        $isin = strtoupper(trim((string) $data['isin_code']));

        if (! IsinValidator::isValid($isin)) {
            throw FxHedgingException::because('isin_invalid', ['isin' => $isin]);
        }

        $class = AssetClass::from((string) $data['asset_class']);
        $frequency = (string) ($data['coupon_frequency'] ?? 'none');

        if (! array_key_exists($frequency, SecuritiesMath::FREQUENCIES)) {
            throw FxHedgingException::because('coupon_frequency_invalid');
        }

        if (isset($data['custody_bank_account_id'])
            && ! DB::table('bank_accounts')->where('tenant_id', $this->profile->tenantId())->whereNull('deleted_at')->where('id', $data['custody_bank_account_id'])->exists()) {
            throw FxHedgingException::because('bank_account_not_found', [], 404);
        }

        return [
            'company_id' => $data['company_id'] ?? null,
            'custody_bank_account_id' => $data['custody_bank_account_id'] ?? null,
            'isin_code' => $isin,
            'security_name' => (string) $data['security_name'],
            'issuer_name' => $data['issuer_name'] ?? null,
            'currency' => strtoupper((string) $data['currency']),
            'asset_class' => $class->value,
            'coupon_rate' => isset($data['coupon_rate']) && $data['coupon_rate'] !== '' ? Dec::round((string) $data['coupon_rate'], 4) : null,
            'coupon_frequency' => $frequency,
            'purchase_date' => $data['purchase_date'] ?? null,
            'maturity_date' => $data['maturity_date'] ?? null,
        ];
    }
}
