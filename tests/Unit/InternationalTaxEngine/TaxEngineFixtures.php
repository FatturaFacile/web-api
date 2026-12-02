<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Database\Seeders\TaxEngine\DecisionMatrixData;
use Database\Seeders\TaxEngine\VatRateCatalogData;
use Modules\InternationalTaxEngine\Domain\Contracts\VatRateCatalog;
use Modules\InternationalTaxEngine\Domain\Enums\BuyerType;
use Modules\InternationalTaxEngine\Domain\Enums\ProductTaxGroup;
use Modules\InternationalTaxEngine\Domain\Enums\RateResolution;
use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;
use Modules\InternationalTaxEngine\Domain\Services\CrossBorderStrategyResolver;
use Modules\InternationalTaxEngine\Domain\Services\ProRataSplitCalculator;
use Modules\InternationalTaxEngine\Domain\Strategies\ChEstvTimeSplitAndMailOrderRegimeStrategy;
use Modules\InternationalTaxEngine\Domain\Strategies\ItSdiNatureOssIntrastatStrategy;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RateInterval;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleSpec;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;
use Modules\InternationalTaxEngine\Domain\ValueObjects\VatCodeData;

/**
 * Builders of the tax engine unit tests: the VAT catalogue and the decision matrix of the seeders held in memory, so the rules, the strategies and the
 * pro rata split run against the real reference data without a database.
 */
function teInMemoryCatalog(): VatRateCatalog
{
    $codes = [];
    $intervals = [];

    $add = static function (string $code, string $country, string $category, int $sort, array $list) use (&$codes, &$intervals): void {
        $codes[$code] = new VatCodeData($code, $code, $country, TaxCategory::from($category), $sort, ['en' => $code], ['en' => 'wording '.$code]);

        foreach ($list as $index => $row) {
            $intervals[$code][] = new RateInterval($code.'#'.$index, $code, CarbonImmutable::parse($row[0]), $row[1] === null ? null : CarbonImmutable::parse($row[1]), $row[2], $row[3] ?? null, $row[4] ?? null);
        }
    };

    foreach (VatRateCatalogData::swissCodes() as $code => [$category, $sort, $list]) {
        $add($code, 'CH', $category, $sort, $list);
    }

    foreach (VatRateCatalogData::italianRates() as $code => [$category, $sort, $list]) {
        $add($code, 'IT', $category, $sort, $list);
    }

    foreach (VatRateCatalogData::naturaCodes() as $natura => [$code, $category, $sort]) {
        $add($code, 'IT', $category, $sort, [['2021-01-01', null, '0.000', null, $natura]]);
    }

    foreach (VatRateCatalogData::euRates() as $iso => $rates) {
        foreach (['std' => ['STD', 'standard', 0], 'red' => ['RED', 'reduced', 0], 'red2' => ['RED2', 'reduced', 1], 'sup' => ['SUP', 'super_reduced', 0]] as $key => [$suffix, $category, $sort]) {
            if (isset($rates[$key])) {
                $add($iso.'-'.$suffix, $iso, $category, $sort, $rates[$key]);
            }
        }
    }

    return new class($codes, $intervals) implements VatRateCatalog
    {
        /**
         * @param  array<string, VatCodeData>  $codes
         * @param  array<string, list<RateInterval>>  $intervals
         */
        public function __construct(private array $codes, private array $intervals) {}

        public function codeByCode(string $code): ?VatCodeData
        {
            return $this->codes[$code] ?? null;
        }

        public function codeFor(string $country, TaxCategory $category): ?VatCodeData
        {
            $candidates = array_values(array_filter($this->codes, static fn (VatCodeData $code): bool => $code->country === $country && $code->category === $category));
            usort($candidates, static fn (VatCodeData $a, VatCodeData $b): int => $a->sortOrder <=> $b->sortOrder);

            return $candidates[0] ?? null;
        }

        public function intervalsOverlapping(VatCodeData $code, CarbonImmutable $from, CarbonImmutable $to): array
        {
            return array_values(array_filter($this->intervals[$code->code] ?? [], static fn (RateInterval $interval): bool => $interval->validFrom <= $to && ($interval->validTo === null || $interval->validTo >= $from)));
        }

        public function intervalAt(VatCodeData $code, CarbonImmutable $date): ?RateInterval
        {
            return $this->intervalsOverlapping($code, $date, $date)[0] ?? null;
        }
    };
}

/**
 * The seeded decision matrix as rule specs (English texts).
 *
 * @return list<RuleSpec>
 */
function teSeededRules(): array
{
    $families = DecisionMatrixData::families();
    $rules = [];

    foreach (DecisionMatrixData::rules() as $rule) {
        $rules[] = new RuleSpec(
            $rule['key'], $rule['key'], $rule['priority'], $rule['seller'], $rule['from'], $rule['to'], $rule['buyer'], $rule['group'], $rule['oss'], $rule['ch'], $rule['vies'], $rule['max'],
            $rule['code'], RateResolution::from($rule['resolution']), $rule['regime'], $rule['flags'], ['en' => $families[$rule['family']][0][1]], ['en' => $families[$rule['family']][1][1]],
        );
    }

    return $rules;
}

function teStrategyResolver(): CrossBorderStrategyResolver
{
    $calculator = new ProRataSplitCalculator;

    return new CrossBorderStrategyResolver([new ChEstvTimeSplitAndMailOrderRegimeStrategy($calculator), new ItSdiNatureOssIntrastatStrategy($calculator)]);
}

/**
 * @param  array<string, mixed>  $overrides  seller, to, buyer, group, net, cur, date, from, end, vies, consignment
 */
function teInput(array $overrides = []): TaxDeterminationInput
{
    $in = $overrides + ['seller' => 'IT', 'to' => 'DE', 'buyer' => 'B2C_PrivateConsumer', 'group' => 'StandardGoods', 'net' => '1000.00', 'cur' => 'EUR', 'date' => '2026-03-01'];

    return new TaxDeterminationInput(
        sellerCountry: $in['seller'],
        shipFromCountry: $in['seller'],
        shipToCountry: $in['to'],
        buyerType: BuyerType::from($in['buyer']),
        productGroup: ProductTaxGroup::from($in['group']),
        netAmount: $in['net'],
        currency: $in['cur'],
        invoiceDate: CarbonImmutable::parse($in['date']),
        serviceStart: isset($in['from']) ? CarbonImmutable::parse($in['from']) : null,
        serviceEnd: isset($in['end']) ? CarbonImmutable::parse($in['end']) : null,
        buyerViesValid: $in['vies'] ?? null,
        consignmentValueEur: $in['consignment'] ?? null,
        consignmentTaxChf: $in['consignment_tax'] ?? null,
    );
}
