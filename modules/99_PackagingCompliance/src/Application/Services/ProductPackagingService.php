<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Services\PackagingWeightCalculator;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingProfile;
use Modules\PackagingCompliance\Models\ProductPackagingSpec;

/**
 * The multi level packaging and environmental profile of a product, and the estimate of the weight and the contribution of a quantity of it.
 */
final class ProductPackagingService
{
    public function __construct(
        private readonly PackagingProfileLoader $profiles,
        private readonly PackagingWeightCalculator $weights,
        private readonly ContributionCalculator $calculator,
        private readonly PackagingDictionary $dictionary,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return Collection<int, ProductPackagingSpec> the levels of the product, primary first
     */
    public function levels(string $productId): Collection
    {
        $this->product($productId);
        $order = array_flip(PackagingLevel::values());

        return ProductPackagingSpec::query()->where('product_id', $productId)->get()->sortBy(static fn (ProductPackagingSpec $spec): int => $order[$spec->level] ?? 9)->values();
    }

    /**
     * Replaces the levels of the product with the given ones.
     *
     * @param  list<array<string, mixed>>  $levels
     * @return Collection<int, ProductPackagingSpec>
     */
    public function save(string $productId, array $levels, ?string $userId): Collection
    {
        $this->product($productId);

        DB::transaction(function () use ($productId, $levels, $userId): void {
            $kept = [];

            foreach ($levels as $data) {
                $level = (string) $data['level'];
                $kept[] = $level;
                $spec = ProductPackagingSpec::query()->where('product_id', $productId)->where('level', $level)->first()
                    ?? new ProductPackagingSpec(['product_id' => $productId, 'level' => $level, 'created_by' => $userId]);

                $spec->fill([
                    'material' => $data['material'],
                    'units_per_package' => (int) ($data['units_per_package'] ?? 1),
                    'packaging_unit_weight_kg' => $data['packaging_unit_weight_kg'] ?? 0,
                    'returnable_container_type_id' => $data['returnable_container_type_id'] ?? null,
                    'swico_sens_tariff_code_ch' => $data['swico_sens_tariff_code_ch'] ?? null,
                    'inobat_battery_category_ch' => $data['inobat_battery_category_ch'] ?? null,
                    'vetroswiss_prs_code_ch' => $data['vetroswiss_prs_code_ch'] ?? null,
                    'battery_weight_kg' => $data['battery_weight_kg'] ?? null,
                    'units_subject_to_vrg' => $data['units_subject_to_vrg'] ?? null,
                    'conai_paid_upstream' => (bool) ($data['conai_paid_upstream'] ?? false),
                ])->save();
            }

            // The unique level per product also covers deleted rows: the levels left out are removed for good.
            ProductPackagingSpec::query()->where('product_id', $productId)->whereNotIn('level', $kept)->get()->each->forceDelete();
        });

        return $this->levels($productId);
    }

    /**
     * Weight and contribution of a quantity of the product (what an invoice line of it would carry), also with unsaved levels of the product screen.
     *
     * @param  list<array<string, mixed>>|null  $draftLevels
     * @return array<string, mixed>
     */
    public function estimate(string $productId, string $quantity, ?string $contactId, ?string $date, ?array $draftLevels): array
    {
        $this->product($productId);
        $tenant = $this->tenantContext->getTenant();
        $date ??= CarbonImmutable::now()->toDateString();
        $currency = strtoupper((string) ($tenant->default_currency ?? 'EUR'));

        $profile = $draftLevels !== null
            ? new PackagingProfile(array_map(fn (array $level) => $this->profiles->specFromArray($level), $draftLevels))
            : ($this->profiles->forProducts([$productId])[$productId] ?? new PackagingProfile([]));

        $levels = array_map(static fn ($level): array => [
            'level' => $level->level->value,
            'material' => $level->material->value,
            'packages' => (float) $level->packages,
            'weight_kg' => (float) Dec::round($level->weightKg, 6),
        ], $this->weights->breakdown($profile, $quantity));

        $payload = [
            'country' => strtoupper((string) ($tenant->country ?? 'IT')),
            'currency' => $currency,
            'date' => $date,
            'levels' => $levels,
            'contributions' => [],
            'total_net' => 0.0,
            'total_gross' => 0.0,
            'total_exempt' => 0.0,
            'display_mode' => 'ITEMIZED',
            'notices' => [],
            'warnings' => [],
        ];

        try {
            $computed = $this->calculator->compute($date, $currency, $contactId, [['product_id' => $productId, 'quantity' => $quantity, 'tax_rate' => '0']], [$productId => $profile]);
        } catch (PackagingComplianceException $exception) {
            $payload['warnings'][] = ['code' => $exception->errorCode(), 'message' => $this->dictionary->text($this->dictionary->requestLocale(), 'PKG.ERR.'.$exception->errorCode(), array_filter($exception->context(), 'is_scalar'))];

            return $payload;
        }

        if ($computed === null) {
            return $payload;
        }

        $result = $computed['result'];
        $locale = $this->dictionary->requestLocale();
        $payload['display_mode'] = $result->displayMode->value;
        $payload['total_net'] = (float) $result->totalNet();
        $payload['total_gross'] = (float) $result->totalGross();
        $payload['total_exempt'] = (float) $result->totalExempt();
        $payload['contributions'] = array_map(static fn ($line): array => [
            'scheme' => $line->scheme->value,
            'tariff_code' => $line->tariffCode,
            'material' => $line->material,
            'weight_kg' => (float) $line->weightKg,
            'units' => (float) $line->units,
            'rate_per_kg' => $line->ratePerKg === null ? null : (float) $line->ratePerKg,
            'rate_per_unit' => $line->ratePerUnit === null ? null : (float) $line->ratePerUnit,
            'gross_amount' => (float) $line->grossAmount,
            'exempt_amount' => (float) $line->exemptAmount,
            'net_amount' => (float) $line->netAmount,
            'exemption_percentage' => (float) $line->exemptionPercentage,
            'display_mode' => $result->displayMode->value,
            'currency' => $line->currency,
        ], $result->contributions);
        $payload['notices'] = array_map(fn ($notice): array => [
            'code' => $notice->code,
            'text' => $this->dictionary->text($locale, 'PKG.NOTICE.'.$notice->code, $notice->params),
        ], $result->notices);

        return $payload;
    }

    private function product(string $productId): Product
    {
        return Product::query()->find($productId) ?? throw PackagingComplianceException::because('product_not_found', [], 404);
    }
}
