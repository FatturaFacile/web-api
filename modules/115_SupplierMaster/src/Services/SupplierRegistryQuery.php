<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Modules\Procurement\Enums\SupplierQualificationStatus;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\SupplierDocument;
use Modules\SupplierMaster\Models\SupplierProfile;

/**
 * The supplier registry: filterable, sortable list of suppliers with the master data summary, the qualification status,
 * the rating tier, the certification alerts and the purchase order block flag.
 */
final readonly class SupplierRegistryQuery
{
    private const array Sortable = ['company_name', 'supplier_code', 'rating_score', 'qualification_status', 'created_at'];

    /** @var array<string, list<string>> master (form) status => procurement qualification statuses */
    private const array MasterStatuses = [
        'draft' => ['prospect'],
        'pending_review' => ['in_qualification'],
        'qualified' => ['qualified', 'conditional', 'preferred'],
        'suspended' => ['suspended', 'expired'],
        'blacklisted' => ['blacklisted', 'disqualified'],
    ];

    public function __construct(
        private SupplierEligibilityService $eligibility,
        private CertificationService $certifications,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  country, qualification_status, rating_tier, certification (expiring|expired), po_blocked, search
     * @return Builder<Supplier>
     */
    public function builder(array $filters, string $sort = 'company_name', string $direction = 'asc'): Builder
    {
        $query = Supplier::query();

        if (filled($filters['country'] ?? null)) {
            $country = strtoupper((string) $filters['country']);
            $query->whereIn('id', SupplierProfile::query()->where('country_code', $country)->select('supplier_id'));
        }

        if (filled($filters['qualification_status'] ?? null)) {
            $query->whereIn('qualification_status', self::MasterStatuses[$filters['qualification_status']] ?? [(string) $filters['qualification_status']]);
        }

        if (filled($filters['rating_tier'] ?? null)) {
            $query->whereNotNull('rating_score')->where('rating', strtoupper((string) $filters['rating_tier']));
        }

        if (filled($filters['certification'] ?? null)) {
            $today = now()->toDateString();
            $limit = now()->addDays((int) config('supplier_master.expiring_soon_days', 30))->toDateString();
            $documents = SupplierDocument::query()->select('supplier_id')->whereNotNull('expires_at');

            $query->whereIn('id', $filters['certification'] === 'expired'
                ? $documents->whereDate('expires_at', '<', $today)
                : $documents->whereDate('expires_at', '>=', $today)->whereDate('expires_at', '<=', $limit));
        }

        if (filled($filters['search'] ?? null)) {
            $term = '%'.mb_strtolower(trim((string) $filters['search'])).'%';
            $query->where(static function (Builder $builder) use ($term): void {
                $builder->whereRaw('LOWER(company_name) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(supplier_code) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(COALESCE(vat_number, \'\')) LIKE ?', [$term]);
            });
        }

        if (filter_var($filters['po_blocked'] ?? null, FILTER_VALIDATE_BOOLEAN)) {
            $blocked = $this->blockedIds();
            $query->whereIn('id', $blocked === [] ? ['00000000-0000-0000-0000-000000000000'] : $blocked);
        }

        return $query->orderBy(in_array($sort, self::Sortable, true) ? $sort : 'company_name', $direction === 'desc' ? 'desc' : 'asc')->orderBy('id');
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, array<string, mixed>>
     */
    public function paginate(array $filters, string $sort, string $direction, int $perPage): LengthAwarePaginator
    {
        $page = $this->builder($filters, $sort, $direction)->paginate($perPage);
        $rows = $this->rows(collect($page->items()));

        return new LengthAwarePaginator($rows->all(), $page->total(), $page->perPage(), $page->currentPage(), ['path' => request()->url()]);
    }

    /**
     * @param  Collection<int, Supplier>  $suppliers
     * @return Collection<int, array<string, mixed>>
     */
    public function rows(Collection $suppliers): Collection
    {
        $ids = $suppliers->pluck('id')->all();
        $profiles = SupplierProfile::query()->whereIn('supplier_id', $ids)->get()->keyBy('supplier_id');
        $today = now()->toDateString();
        $limit = now()->addDays((int) config('supplier_master.expiring_soon_days', 30))->toDateString();
        $documents = SupplierDocument::query()->whereIn('supplier_id', $ids)->whereNotNull('expires_at')->get(['supplier_id', 'expires_at'])->groupBy('supplier_id');

        /** @var Collection<int, array<string, mixed>> $rows */
        $rows = $suppliers->map(function (Supplier $supplier) use ($profiles, $documents, $today, $limit): array {
            /** @var SupplierProfile|null $profile */
            $profile = $profiles->get($supplier->id);
            $docs = $documents->get($supplier->id, collect());
            $block = $this->eligibility->blockSummary($supplier);

            return [
                'id' => (string) $supplier->id,
                'supplier_code' => (string) $supplier->supplier_code,
                'company_name' => (string) $supplier->company_name,
                'trade_name' => $profile?->trade_name,
                'country_code' => $profile instanceof SupplierProfile ? $profile->country_code : $this->certifications->countryOf($supplier),
                'supplier_type' => $profile?->supplier_type,
                'currency' => (string) $supplier->currency,
                'vat_number' => $supplier->vat_number,
                'uid_number' => $profile?->uid_number,
                'partita_iva' => $profile?->partita_iva,
                'codice_fiscale' => $profile?->codice_fiscale,
                'iban' => $profile?->iban,
                'is_qr_iban' => (bool) $profile?->is_qr_iban,
                'qualification_status' => (string) $supplier->qualification_status,
                'master_status' => self::masterStatus((string) $supplier->qualification_status),
                'rating_score' => $supplier->rating_score === null ? null : (float) $supplier->rating_score,
                'rating_tier' => $supplier->rating_score === null ? null : (string) $supplier->rating,
                'expired_certifications' => $docs->filter(static fn ($document): bool => $document->expires_at->toDateString() < $today)->count(),
                'expiring_certifications' => $docs->filter(static fn ($document): bool => $document->expires_at->toDateString() >= $today && $document->expires_at->toDateString() <= $limit)->count(),
                'po_blocked' => $block['blocked'],
                'po_block_reasons' => $block['reasons'],
            ];
        })->values();

        return $rows;
    }

    public static function masterStatus(string $qualificationStatus): string
    {
        foreach (self::MasterStatuses as $master => $statuses) {
            if (in_array($qualificationStatus, $statuses, true)) {
                return $master;
            }
        }

        return SupplierQualificationStatus::tryFrom($qualificationStatus) === null ? 'draft' : $qualificationStatus;
    }

    /**
     * @return list<string>
     */
    private function blockedIds(): array
    {
        $blocked = [];

        Supplier::query()->orderBy('id')->each(function (Supplier $supplier) use (&$blocked): void {
            if ($this->eligibility->blockSummary($supplier)['blocked']) {
                $blocked[] = (string) $supplier->id;
            }
        });

        return $blocked;
    }
}
