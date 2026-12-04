<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Services;

use App\Models\Contact;
use App\Models\Product;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Modules\IntellectualProperty\Domain\Enums\AgreementStatus;
use Modules\IntellectualProperty\Domain\Enums\RoyaltyBasis;
use Modules\IntellectualProperty\Domain\Exceptions\IntellectualPropertyException;
use Modules\IntellectualProperty\Models\IpFamily;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;

/**
 * Licensing agreements (in and out): counterparty, licensed IP and catalog SKUs, territories, royalty basis with the tier grid, deductions, minimum
 * guarantee, upfront advance and withholding regime. The lifecycle is draft, active, suspended and terminated; an agreement past its expiration is
 * expired.
 */
final class AgreementService
{
    private const array FIELDS = [
        'title', 'direction', 'counterparty_id', 'ip_family_ids', 'covered_product_skus', 'territory_codes', 'exclusivity', 'effective_date', 'expiration_date',
        'royalty_basis', 'tier_mode', 'royalty_rate_tiers', 'deductible_items_config', 'billing_frequency', 'minimum_guarantee_amount', 'minimum_guarantee_period',
        'upfront_advance_amount', 'withholding_tax_regime', 'withholding_tax_rate', 'currency',
    ];

    /** @var array<string, list<string>> allowed status changes */
    private const array TRANSITIONS = [
        'DRAFT' => ['ACTIVE', 'TERMINATED'],
        'ACTIVE' => ['SUSPENDED', 'TERMINATED', 'EXPIRED'],
        'SUSPENDED' => ['ACTIVE', 'TERMINATED'],
        'EXPIRED' => [],
        'TERMINATED' => [],
    ];

    /**
     * @param  array<string, mixed>  $filters  direction, status, q
     * @return LengthAwarePaginator<int, IpLicensingAgreement>
     */
    public function list(array $filters, int $perPage): LengthAwarePaginator
    {
        return IpLicensingAgreement::query()
            ->when($filters['direction'] ?? null, static fn ($query, string $direction) => $query->where('direction', $direction))
            ->when($filters['status'] ?? null, static fn ($query, string $status) => $query->where('status', $status))
            ->when($filters['q'] ?? null, static function ($query, string $term): void {
                $like = '%'.mb_strtolower($term).'%';
                $query->where(static fn ($inner) => $inner->whereRaw('LOWER(contract_code) LIKE ?', [$like])->orWhereRaw('LOWER(title) LIKE ?', [$like]));
            })
            ->orderByDesc('effective_date')
            ->paginate($perPage);
    }

    /**
     * @throws IntellectualPropertyException agreement_not_found
     */
    public function find(string $id): IpLicensingAgreement
    {
        return IpLicensingAgreement::query()->find($id) ?? throw IntellectualPropertyException::because('agreement_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws IntellectualPropertyException counterparty_not_found | unknown_family | unknown_sku | invalid_tiers
     */
    public function create(array $data, ?string $userId): IpLicensingAgreement
    {
        $this->assertReferences($data);
        $this->assertTiers($data);

        return IpLicensingAgreement::query()->create($this->payload($data) + [
            'contract_code' => $data['contract_code'] ?? $this->nextCode(),
            'advance_recoupment_balance' => round((float) ($data['upfront_advance_amount'] ?? 0), 2),
            'status' => AgreementStatus::DRAFT->value,
            'created_by' => $userId,
        ])->refresh();
    }

    /**
     * Only a draft or suspended agreement changes its commercial terms; the advance balance follows the upfront amount while no royalty recouped it.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws IntellectualPropertyException agreement_locked
     */
    public function update(string $id, array $data): IpLicensingAgreement
    {
        $agreement = $this->find($id);

        if (! in_array($agreement->status, [AgreementStatus::DRAFT, AgreementStatus::SUSPENDED], true)) {
            throw IntellectualPropertyException::because('agreement_locked');
        }

        $this->assertReferences($data);
        $this->assertTiers($data);

        $payload = $this->payload($data);

        if (isset($payload['upfront_advance_amount'])
            && round((float) $agreement->advance_recoupment_balance, 2) === round((float) $agreement->upfront_advance_amount, 2)) {
            $payload['advance_recoupment_balance'] = round((float) $payload['upfront_advance_amount'], 2);
        }

        $agreement->update($payload);

        return $agreement->refresh();
    }

    /**
     * @throws IntellectualPropertyException agreement_has_statements
     */
    public function delete(string $id): void
    {
        $agreement = $this->find($id);

        if ($agreement->statements()->exists()) {
            throw IntellectualPropertyException::because('agreement_has_statements');
        }

        $agreement->delete();
    }

    /**
     * @throws IntellectualPropertyException agreement_invalid_transition | agreement_needs_tiers
     */
    public function changeStatus(string $id, string $status): IpLicensingAgreement
    {
        $agreement = $this->find($id);
        $target = AgreementStatus::from($status);

        if (! in_array($target->value, self::TRANSITIONS[$agreement->status->value], true)) {
            throw IntellectualPropertyException::because('agreement_invalid_transition', ['from' => $agreement->status->value, 'to' => $target->value]);
        }

        if ($target === AgreementStatus::ACTIVE && empty($agreement->royalty_rate_tiers)) {
            throw IntellectualPropertyException::because('agreement_needs_tiers');
        }

        $agreement->update(['status' => $target->value]);

        return $agreement->refresh();
    }

    /**
     * Active agreements past their expiration date become expired.
     */
    public function expireDue(CarbonImmutable $today): int
    {
        return IpLicensingAgreement::query()
            ->where('status', AgreementStatus::ACTIVE->value)
            ->whereNotNull('expiration_date')
            ->whereDate('expiration_date', '<', $today->toDateString())
            ->update(['status' => AgreementStatus::EXPIRED->value]);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function payload(array $data): array
    {
        $payload = Arr::only($data, self::FIELDS);

        if (array_key_exists('withholding_tax_regime', $payload) && $payload['withholding_tax_regime'] !== 'CUSTOM') {
            $payload['withholding_tax_rate'] = $payload['withholding_tax_rate'] ?? 0;
        }

        $payload['deductible_items_config'] = ($payload['deductible_items_config'] ?? []) + ['returns' => false, 'unconditional_discounts' => false, 'freight' => false];

        return $payload;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertReferences(array $data): void
    {
        if (isset($data['counterparty_id']) && ! Contact::query()->whereKey((string) $data['counterparty_id'])->exists()) {
            throw IntellectualPropertyException::because('counterparty_not_found', [], 404);
        }

        $families = array_values(array_unique(array_map('strval', (array) ($data['ip_family_ids'] ?? []))));

        if ($families !== [] && IpFamily::query()->whereIn('id', $families)->count() !== count($families)) {
            throw IntellectualPropertyException::because('unknown_family');
        }

        $skus = array_values(array_unique(array_map('strval', (array) ($data['covered_product_skus'] ?? []))));

        if ($skus !== []) {
            $unknown = array_diff($skus, Product::query()->whereIn('sku', $skus)->pluck('sku')->map(static fn (mixed $sku): string => (string) $sku)->all());

            if ($unknown !== []) {
                throw IntellectualPropertyException::because('unknown_sku', ['skus' => implode(', ', $unknown)]);
            }
        }
    }

    /**
     * Tiers start at zero, are contiguous and only the last one is open ended; a flat percentage has exactly one tier with a rate, a per unit royalty
     * has an amount per unit in every tier.
     *
     * @param  array<string, mixed>  $data
     */
    private function assertTiers(array $data): void
    {
        $tiers = array_values((array) ($data['royalty_rate_tiers'] ?? []));

        if ($tiers === []) {
            return;
        }

        $basis = RoyaltyBasis::from((string) $data['royalty_basis']);
        usort($tiers, static fn (array $a, array $b): int => (float) ($a['min'] ?? 0) <=> (float) ($b['min'] ?? 0));
        $expected = 0.0;

        foreach ($tiers as $index => $tier) {
            $min = (float) ($tier['min'] ?? 0);
            $max = isset($tier['max']) ? (float) $tier['max'] : null;
            $last = $index === count($tiers) - 1;
            $hasValue = $basis === RoyaltyBasis::FIXED_PER_UNIT ? isset($tier['fixed_unit_amount']) : isset($tier['rate_percent']);

            if (abs($min - $expected) > 0.0001 || ($max !== null && $max <= $min) || (! $last && $max === null) || ($last && $max !== null) || ! $hasValue) {
                throw IntellectualPropertyException::because('invalid_tiers', ['tier' => $index + 1]);
            }

            $expected = $max ?? $expected;
        }

        if ($basis === RoyaltyBasis::NET_SALES_PERCENTAGE && count($tiers) !== 1) {
            throw IntellectualPropertyException::because('invalid_tiers', ['tier' => 2]);
        }
    }

    private function nextCode(): string
    {
        $next = IpLicensingAgreement::withTrashed()->count() + 1;

        do {
            $code = sprintf('LIC-%05d', $next++);
        } while (IpLicensingAgreement::withTrashed()->where('contract_code', $code)->exists());

        return $code;
    }
}
