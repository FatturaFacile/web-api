<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;
use Modules\CorporateInsurance\Domain\Enums\PolicyStatus;
use Modules\CorporateInsurance\Domain\Exceptions\InsuranceException;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\CorporateInsurance\Models\CoveredAsset;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Inventory\Models\Warehouse;

/**
 * Insured assets of a policy (fixed assets of the asset management module, fleet vehicles, sites) and the gap detection: the active fixed assets and
 * vehicles with no cover in force of a category fit for them (config corporate_insurance.coverage_categories).
 */
final class CoverageService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return Collection<int, CoveredAsset>
     */
    public function forPolicy(string $policyId): Collection
    {
        return CoveredAsset::query()->where('policy_id', $policyId)->orderBy('asset_type')->orderBy('asset_label')->get();
    }

    /**
     * Attach assets to a policy. Without a declared value the book value of the asset is proposed; an asset already covered by the policy in the same
     * period is refused.
     *
     * @param  list<array<string, mixed>>  $items  asset_type, asset_id, declared_value, sub_limit, coverage_start, coverage_end
     * @return list<CoveredAsset>
     *
     * @throws InsuranceException asset_not_found|asset_already_covered|policy_closed
     */
    public function attach(CorporatePolicy $policy, array $items, ?string $userId): array
    {
        if (in_array($policy->status, [PolicyStatus::Cancelled, PolicyStatus::Expired], true)) {
            throw InsuranceException::because('policy_closed');
        }

        $tenantId = (string) $this->tenantContext->getTenantId();

        return DB::transaction(function () use ($policy, $items, $userId, $tenantId): array {
            $links = [];

            foreach ($items as $item) {
                $type = CoveredAssetType::from((string) $item['asset_type']);
                $assetId = (string) $item['asset_id'];
                $descriptor = $this->describe($type, $assetId);
                $start = (string) ($item['coverage_start'] ?? $policy->effective_date->toDateString());
                $end = $item['coverage_end'] ?? null;

                $overlapping = CoveredAsset::query()
                    ->where('policy_id', $policy->id)->where('asset_type', $type->value)->where('asset_id', $assetId)
                    ->where(static function ($inner) use ($start): void {
                        $inner->whereNull('coverage_end')->orWhereDate('coverage_end', '>=', $start);
                    })
                    ->when($end !== null, static fn ($query) => $query->whereDate('coverage_start', '<=', (string) $end))
                    ->exists();

                if ($overlapping) {
                    throw InsuranceException::because('asset_already_covered', ['asset' => $descriptor['label']]);
                }

                $links[] = CoveredAsset::query()->create([
                    'company_id' => $tenantId,
                    'policy_id' => $policy->id,
                    'asset_type' => $type->value,
                    'asset_id' => $assetId,
                    'asset_label' => $descriptor['label'],
                    'declared_value' => $item['declared_value'] ?? $descriptor['value'],
                    'sub_limit' => $item['sub_limit'] ?? null,
                    'coverage_start' => $start,
                    'coverage_end' => $end,
                    'created_by' => $userId,
                ]);
            }

            return $links;
        });
    }

    /**
     * @throws InsuranceException cover_not_found
     */
    public function detach(CorporatePolicy $policy, string $linkId): void
    {
        $link = CoveredAsset::query()->where('policy_id', $policy->id)->find($linkId) ?? throw InsuranceException::because('cover_not_found', [], 404);
        $link->delete();
    }

    /**
     * Active assets without cover in force today.
     *
     * @return list<array<string, mixed>>
     */
    public function gaps(?CarbonImmutable $today = null, bool $includeSites = false): array
    {
        $today ??= CarbonImmutable::today();
        $covered = $this->coveredIndex($today);
        $rows = [];

        $statuses = (array) config('corporate_insurance.insurable_asset_statuses');

        foreach (FixedAsset::query()->whereIn('status', $statuses)->whereNull('disposal_date')->orderBy('asset_number')->get() as $asset) {
            if (! isset($covered[CoveredAssetType::FixedAsset->value][(string) $asset->id])) {
                $rows[] = $this->gapRow(CoveredAssetType::FixedAsset, (string) $asset->id, (string) ($asset->asset_number ?? '').' '.(string) ($asset->name ?? ''), $this->fixedAssetValue($asset), $asset->acquisition_date, $asset->currency, $today);
            }
        }

        foreach (FleetVehicle::query()->whereIn('status', [FleetVehicle::Active, FleetVehicle::Maintenance])->orderBy('license_plate')->get() as $vehicle) {
            if (! isset($covered[CoveredAssetType::Vehicle->value][(string) $vehicle->id])) {
                $rows[] = $this->gapRow(CoveredAssetType::Vehicle, (string) $vehicle->id, $vehicle->license_plate.' '.$vehicle->make.' '.$vehicle->model, (string) ($vehicle->purchase_value ?? '0'), $vehicle->acquired_on, $vehicle->currency, $today);
            }
        }

        if ($includeSites) {
            foreach (Warehouse::query()->orderBy('code')->get() as $site) {
                if (! isset($covered[CoveredAssetType::Site->value][(string) $site->id])) {
                    $rows[] = $this->gapRow(CoveredAssetType::Site, (string) $site->id, trim($site->code.' '.$site->name), '0', null, null, $today);
                }
            }
        }

        return $rows;
    }

    /**
     * The assets with a cover in force on the date, by type and id: the link must be in period, its policy active and in term, and of a category fit
     * for the type.
     *
     * @return array<string, array<string, true>>
     */
    private function coveredIndex(CarbonImmutable $today): array
    {
        $index = [];
        $day = $today->toDateString();

        $links = CoveredAsset::query()
            ->whereDate('coverage_start', '<=', $day)
            ->where(static function ($inner) use ($day): void {
                $inner->whereNull('coverage_end')->orWhereDate('coverage_end', '>=', $day);
            })
            ->whereHas('policy', static function ($policy) use ($day): void {
                $policy->where('status', PolicyStatus::Active->value)->whereDate('effective_date', '<=', $day)->whereDate('expiration_date', '>', $day);
            })
            ->with('policy:id,category')
            ->get();

        foreach ($links as $link) {
            $allowed = (array) config('corporate_insurance.coverage_categories.'.$link->asset_type->value);

            if (in_array($link->policy->category->value, $allowed, true)) {
                $index[$link->asset_type->value][(string) $link->asset_id] = true;
            }
        }

        return $index;
    }

    /**
     * @return array<string, mixed>
     */
    private function gapRow(CoveredAssetType $type, string $id, string $label, string $value, mixed $acquired, ?string $currency, CarbonImmutable $today): array
    {
        $acquiredOn = $acquired === null ? null : CarbonImmutable::parse($acquired)->toDateString();
        $categories = (array) config('corporate_insurance.coverage_categories.'.$type->value);

        $suggested = CorporatePolicy::query()
            ->where('status', PolicyStatus::Active->value)->whereIn('category', $categories)
            ->whereDate('effective_date', '<=', $today->toDateString())->whereDate('expiration_date', '>', $today->toDateString())
            ->orderBy('policy_number')->get(['id', 'policy_number', 'category', 'insurer_name'])
            ->map(static fn (CorporatePolicy $policy): array => ['id' => (string) $policy->id, 'policy_number' => $policy->policy_number, 'category' => $policy->category->value, 'insurer_name' => $policy->insurer_name])
            ->all();

        return [
            'asset_type' => $type->value,
            'asset_id' => $id,
            'asset_label' => trim($label),
            'suggested_value' => $value,
            'currency' => $currency,
            'acquired_on' => $acquiredOn,
            'newly_acquired' => $acquiredOn !== null && CarbonImmutable::parse($acquiredOn)->greaterThanOrEqualTo($today->subDays(30)),
            'required_categories' => $categories,
            'suggested_policies' => $suggested,
        ];
    }

    /**
     * @return array{label: string, value: string}
     *
     * @throws InsuranceException asset_not_found
     */
    private function describe(CoveredAssetType $type, string $assetId): array
    {
        return match ($type) {
            CoveredAssetType::FixedAsset => ($asset = FixedAsset::query()->find($assetId)) === null
                ? throw InsuranceException::because('asset_not_found', [], 404)
                : ['label' => trim((string) ($asset->asset_number ?? '').' '.(string) ($asset->name ?? '')), 'value' => $this->fixedAssetValue($asset)],
            CoveredAssetType::Vehicle => ($vehicle = FleetVehicle::query()->find($assetId)) === null
                ? throw InsuranceException::because('asset_not_found', [], 404)
                : ['label' => trim($vehicle->license_plate.' '.$vehicle->make.' '.$vehicle->model), 'value' => (string) ($vehicle->purchase_value ?? '0')],
            CoveredAssetType::Site => ($site = Warehouse::query()->find($assetId)) === null
                ? throw InsuranceException::because('asset_not_found', [], 404)
                : ['label' => trim($site->code.' '.$site->name), 'value' => '0'],
        };
    }

    /**
     * Replacement cost, else book (carrying) value, else acquisition cost.
     */
    private function fixedAssetValue(FixedAsset $asset): string
    {
        foreach ([$asset->replacement_cost, $asset->carrying_amount, $asset->acquisition_cost] as $value) {
            if ($value !== null && bccomp((string) $value, '0', 2) > 0) {
                return bcadd((string) $value, '0', 2);
            }
        }

        return '0.00';
    }
}
