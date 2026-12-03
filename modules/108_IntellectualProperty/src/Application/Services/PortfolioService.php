<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Services;

use App\Models\Contact;
use App\Models\Product;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\IntellectualProperty\Domain\Enums\IpType;
use Modules\IntellectualProperty\Domain\Exceptions\IntellectualPropertyException;
use Modules\IntellectualProperty\Models\IpFamily;
use Modules\IntellectualProperty\Models\IpNationalFiling;

/**
 * Patent families (and the other IP rights) and their national / regional filings: master data, statutory deadlines of every filing, links to the catalog
 * (Mod 060 SKUs, protected revenue) and to the intangible fixed assets (Mod 020).
 */
final class PortfolioService
{
    private const array FAMILY_FIELDS = [
        'title', 'abstract', 'ip_type', 'status', 'earliest_priority_date', 'priority_country_code', 'priority_application_number', 'rd_project_id', 'metadata',
    ];

    private const array FILING_FIELDS = [
        'jurisdiction_office', 'country_code', 'application_number', 'filing_date', 'publication_number', 'publication_date', 'registration_grant_number',
        'registration_grant_date', 'expiration_date', 'nice_class_numbers', 'trademark_mark_type', 'watch_service_active', 'opposition_deadline',
        'opposition_status', 'patent_attorney_contact_id', 'intangible_asset_id', 'status', 'notes',
    ];

    public function __construct(
        private readonly DeadlineService $deadlines,
        private readonly SalesAggregator $sales,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  ip_type, status, q
     * @return LengthAwarePaginator<int, IpFamily>
     */
    public function families(array $filters, int $perPage): LengthAwarePaginator
    {
        return IpFamily::query()
            ->withCount('filings')
            ->when($filters['ip_type'] ?? null, static fn ($query, string $type) => $query->where('ip_type', $type))
            ->when($filters['status'] ?? null, static fn ($query, string $status) => $query->where('status', $status))
            ->when($filters['q'] ?? null, static function ($query, string $term): void {
                $like = '%'.mb_strtolower($term).'%';
                $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$like])->orWhereRaw('LOWER(title) LIKE ?', [$like]));
            })
            ->orderBy('code')
            ->paginate($perPage);
    }

    /**
     * @throws IntellectualPropertyException family_not_found
     */
    public function family(string $id): IpFamily
    {
        return IpFamily::query()->find($id) ?? throw IntellectualPropertyException::because('family_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createFamily(array $data, ?string $userId): IpFamily
    {
        return DB::transaction(function () use ($data, $userId): IpFamily {
            $family = IpFamily::query()->create(Arr::only($data, self::FAMILY_FIELDS) + [
                'code' => $data['code'] ?? $this->nextFamilyCode(),
                'status' => $data['status'] ?? 'DRAFT',
                'created_by' => $userId,
            ]);

            return $family->refresh();
        });
    }

    /**
     * A change of the priority date or of the type re-dates every filing of the family.
     *
     * @param  array<string, mixed>  $data
     */
    public function updateFamily(string $id, array $data): IpFamily
    {
        return DB::transaction(function () use ($id, $data): IpFamily {
            $family = $this->family($id);
            $family->update(Arr::only($data, [...self::FAMILY_FIELDS, 'code']));

            if ($family->wasChanged(['earliest_priority_date', 'ip_type'])) {
                foreach ($family->filings as $filing) {
                    $this->deadlines->applyFilingDeadlines($filing, $family);
                    $this->deadlines->generateSchedule($filing, $family);
                }
            }

            return $family->refresh();
        });
    }

    /**
     * Calculates the deadlines and the annuity schedule of every filing of the family again.
     */
    public function refreshDeadlines(string $id): IpFamily
    {
        return DB::transaction(function () use ($id): IpFamily {
            $family = $this->family($id);

            foreach ($family->filings as $filing) {
                $this->deadlines->applyFilingDeadlines($filing, $family);
                $this->deadlines->generateSchedule($filing, $family);
            }

            return $family->refresh();
        });
    }

    public function deleteFamily(string $id): void
    {
        $family = $this->family($id);
        $family->delete();
    }

    /**
     * Links the catalog items (SKUs of the product master) the family protects.
     *
     * @param  list<string>  $skus
     *
     * @throws IntellectualPropertyException unknown_sku
     */
    public function linkProducts(string $id, array $skus): IpFamily
    {
        $family = $this->family($id);
        $skus = array_values(array_unique(array_map('strval', $skus)));
        $known = Product::query()->whereIn('sku', $skus)->pluck('sku')->map(static fn (mixed $sku): string => (string) $sku)->all();
        $unknown = array_values(array_diff($skus, $known));

        if ($unknown !== []) {
            throw IntellectualPropertyException::because('unknown_sku', ['skus' => implode(', ', $unknown)]);
        }

        $family->update(['protected_product_skus' => $skus]);

        return $family->refresh();
    }

    /**
     * Net revenue of the protected SKUs in the twelve months up to the given day, per currency.
     *
     * @return array<string, float>
     */
    public function protectedRevenue(IpFamily $family, ?CarbonImmutable $until = null): array
    {
        $until ??= CarbonImmutable::today();

        return $this->sales->revenueByCurrency($family->protected_product_skus ?? [], $until->subYear()->addDay(), $until);
    }

    /**
     * @return Collection<int, IpNationalFiling>
     */
    public function filingsOf(string $familyId): Collection
    {
        return IpNationalFiling::query()->where('ip_family_id', $familyId)->orderBy('filing_date')->get();
    }

    /**
     * @param  array<string, mixed>  $filters  family_id, office, country, status
     * @return Collection<int, IpNationalFiling>
     */
    public function filings(array $filters): Collection
    {
        return IpNationalFiling::query()
            ->with('family:id,code,title,ip_type')
            ->when($filters['family_id'] ?? null, static fn ($query, string $id) => $query->where('ip_family_id', $id))
            ->when($filters['office'] ?? null, static fn ($query, string $office) => $query->where('jurisdiction_office', $office))
            ->when($filters['country'] ?? null, static fn ($query, string $country) => $query->where('country_code', strtoupper($country)))
            ->when($filters['status'] ?? null, static fn ($query, string $status) => $query->where('status', $status))
            ->orderBy('filing_date')
            ->limit(500)
            ->get();
    }

    /**
     * @throws IntellectualPropertyException filing_not_found
     */
    public function filing(string $id): IpNationalFiling
    {
        return IpNationalFiling::query()->find($id) ?? throw IntellectualPropertyException::because('filing_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws IntellectualPropertyException nice_class_requires_trademark | attorney_not_found | asset_not_found
     */
    public function createFiling(string $familyId, array $data, ?string $userId): IpNationalFiling
    {
        $family = $this->family($familyId);
        $this->assertFilingRules($family, $data);

        return DB::transaction(function () use ($family, $data, $userId): IpNationalFiling {
            $filing = IpNationalFiling::query()->create(Arr::only($data, self::FILING_FIELDS) + [
                'ip_family_id' => (string) $family->id,
                'country_code' => strtoupper((string) $data['country_code']),
                'opposition_status' => $data['opposition_status'] ?? 'NONE',
                'status' => $data['status'] ?? 'FILED',
                'created_by' => $userId,
            ]);

            $this->deadlines->applyFilingDeadlines($filing, $family);
            $this->deadlines->generateSchedule($filing, $family);

            return $filing->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateFiling(string $id, array $data): IpNationalFiling
    {
        $filing = $this->filing($id);
        $family = $this->family((string) $filing->ip_family_id);
        $this->assertFilingRules($family, $data);

        return DB::transaction(function () use ($filing, $family, $data): IpNationalFiling {
            $payload = Arr::only($data, self::FILING_FIELDS);

            if (isset($payload['country_code'])) {
                $payload['country_code'] = strtoupper((string) $payload['country_code']);
            }

            $filing->update($payload);
            $this->deadlines->applyFilingDeadlines($filing, $family);
            $this->deadlines->generateSchedule($filing, $family);

            return $filing->refresh();
        });
    }

    public function deleteFiling(string $id): void
    {
        $this->filing($id)->delete();
    }

    /**
     * Link (or unlink with null) the intangible fixed asset the filing is capitalised in.
     *
     * @throws IntellectualPropertyException asset_not_found
     */
    public function linkAsset(string $id, ?string $assetId): IpNationalFiling
    {
        $filing = $this->filing($id);

        if ($assetId !== null && ! FixedAsset::query()->whereKey($assetId)->exists()) {
            throw IntellectualPropertyException::because('asset_not_found', [], 404);
        }

        $filing->update(['intangible_asset_id' => $assetId]);

        return $filing->refresh();
    }

    /**
     * Statutory milestones of a family: priority date, Paris Convention window and PCT national phase per filing.
     *
     * @return list<array{type: string, date: string, label_key: string, filing_id: string|null, passed: bool}>
     */
    public function timeline(string $familyId): array
    {
        $family = $this->family($familyId);
        $today = CarbonImmutable::today();
        $events = [];

        if ($family->earliest_priority_date !== null) {
            $events[] = $this->event('PRIORITY_DATE', CarbonImmutable::parse($family->earliest_priority_date), null, $today);
        }

        foreach ($this->filingsOf($familyId) as $filing) {
            $events[] = $this->event('FILING', CarbonImmutable::parse($filing->filing_date), (string) $filing->id, $today);

            foreach ([
                'PRIORITY_DEADLINE' => $filing->priority_deadline_12m_6m,
                'PCT_NATIONAL_PHASE' => $filing->pct_national_phase_deadline_30m_31m,
                'PUBLICATION' => $filing->publication_date,
                'GRANT' => $filing->registration_grant_date,
                'OPPOSITION_DEADLINE' => $filing->opposition_deadline,
                'EXPIRATION' => $filing->expiration_date,
            ] as $type => $date) {
                if ($date !== null) {
                    $events[] = $this->event($type, CarbonImmutable::parse($date), (string) $filing->id, $today);
                }
            }
        }

        usort($events, static fn (array $a, array $b): int => strcmp($a['date'], $b['date']));

        return $events;
    }

    /**
     * @return array{type: string, date: string, label_key: string, filing_id: string|null, passed: bool}
     */
    private function event(string $type, CarbonImmutable $date, ?string $filingId, CarbonImmutable $today): array
    {
        return ['type' => $type, 'date' => $date->toDateString(), 'label_key' => 'intellectualProperty.timeline.'.$type, 'filing_id' => $filingId, 'passed' => $date->lessThan($today)];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertFilingRules(IpFamily $family, array $data): void
    {
        if (! empty($data['nice_class_numbers']) && ! in_array($family->ip_type, [IpType::TRADEMARK, IpType::INDUSTRIAL_DESIGN], true)) {
            throw IntellectualPropertyException::because('nice_class_requires_trademark');
        }

        if (! empty($data['patent_attorney_contact_id']) && ! Contact::query()->whereKey((string) $data['patent_attorney_contact_id'])->exists()) {
            throw IntellectualPropertyException::because('attorney_not_found', [], 404);
        }

        if (! empty($data['intangible_asset_id']) && ! FixedAsset::query()->whereKey((string) $data['intangible_asset_id'])->exists()) {
            throw IntellectualPropertyException::because('asset_not_found', [], 404);
        }
    }

    private function nextFamilyCode(): string
    {
        $next = IpFamily::withTrashed()->count() + 1;

        do {
            $code = sprintf('IPF-%05d', $next++);
        } while (IpFamily::withTrashed()->where('code', $code)->exists());

        return $code;
    }
}
