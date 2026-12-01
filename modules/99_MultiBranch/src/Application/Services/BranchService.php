<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\MultiBranch\Domain\Compliance\ComplianceStrategyResolver;
use Modules\MultiBranch\Domain\Compliance\IMultiBranchComplianceStrategy;
use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\SectionalDocumentSequence;

/**
 * Branches / local units of the company: CRUD with the compliance rules of the jurisdiction of the tenant (Switzerland: BUR-REE / ZEFIX; Italy: REA).
 */
final class BranchService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ComplianceStrategyResolver $strategies,
        private readonly BranchDictionary $dictionary,
        private readonly ActiveBranchContext $context,
    ) {}

    public function jurisdiction(): FiscalJurisdiction
    {
        return FiscalJurisdiction::fromCountry($this->tenantContext->getTenant()?->country);
    }

    public function strategy(): IMultiBranchComplianceStrategy
    {
        return $this->strategies->for($this->jurisdiction());
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CompanyBranchLocation>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $visible = $this->context->branchIds();

        return CompanyBranchLocation::query()
            ->with('vatActivity')
            ->when($visible !== null, static fn (Builder $query) => $query->whereIn('id', $visible))
            ->when(isset($filters['search']) && $filters['search'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(branch_code) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(address_city) LIKE ?', [$term]));
            })
            ->when(isset($filters['is_active']), static fn (Builder $query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(isset($filters['branch_type']), static fn (Builder $query) => $query->where('branch_type', $filters['branch_type']))
            ->orderByDesc('is_headquarters')
            ->orderBy('branch_code')
            ->paginate($perPage);
    }

    public function find(string $id): CompanyBranchLocation
    {
        $branch = CompanyBranchLocation::query()->with('vatActivity')->find($id);

        if ($branch === null || ! $this->context->canAccess($id)) {
            throw MultiBranchRuleViolation::because('branch_not_found', [], 404);
        }

        return $branch;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): CompanyBranchLocation
    {
        $data = $this->normalize($data) + ['address_country' => $this->jurisdiction() === FiscalJurisdiction::Ch ? 'CH' : 'IT'];
        $this->assertCompliant($data);

        return DB::transaction(function () use ($data, $userId): CompanyBranchLocation {
            if ($data['is_headquarters'] ?? false) {
                $this->releaseHeadquarters(null);
            }

            return CompanyBranchLocation::create($data + ['tenant_id' => $this->tenantContext->getTenantId(), 'created_by' => $userId])->load('vatActivity');
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): CompanyBranchLocation
    {
        $branch = $this->find($id);
        $data = $this->normalize($data);
        $this->assertCompliant(array_merge($branch->attributesToArray(), $data), $id);

        return DB::transaction(function () use ($branch, $data, $id): CompanyBranchLocation {
            if (($data['is_headquarters'] ?? false) === true) {
                $this->releaseHeadquarters($id);
            }

            $branch->update($data);

            return $branch->refresh()->load('vatActivity');
        });
    }

    public function delete(string $id): void
    {
        $branch = $this->find($id);

        if ($this->hasIssuedDocuments($id)) {
            throw MultiBranchRuleViolation::because('branch_has_documents', [], 409);
        }

        DB::transaction(function () use ($branch): void {
            SectionalDocumentSequence::query()->where('branch_id', $branch->id)->delete();
            $branch->delete();
        });
    }

    /**
     * Header, footer, language and payment details of the branch for the documents it issues.
     *
     * @return array<string, mixed>
     */
    public function letterhead(string $id): array
    {
        $branch = $this->find($id);

        return $this->strategy()->resolveLetterhead($branch->attributesToArray());
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function normalize(array $data): array
    {
        foreach (['branch_code', 'canton_code', 'rea_office_province', 'address_country'] as $key) {
            if (isset($data[$key]) && is_string($data[$key])) {
                $data[$key] = strtoupper(trim($data[$key]));
            }
        }

        if (isset($data['qr_iban']) && is_string($data['qr_iban'])) {
            $data['qr_iban'] = strtoupper((string) preg_replace('/\s+/', '', $data['qr_iban']));
        }

        foreach (['bur_ree_establishment_id', 'zefix_branch_uid', 'qr_iban', 'canton_code', 'rea_office_province', 'rea_local_unit_number'] as $key) {
            if (array_key_exists($key, $data) && $data[$key] === '') {
                $data[$key] = null;
            }
        }

        return $data;
    }

    /**
     * @param  array<string, mixed>  $branch
     */
    private function assertCompliant(array $branch, ?string $ignoreId = null): void
    {
        $issues = $this->strategy()->validateBranch($branch);
        $locale = auth()->user()->locale ?? app()->getLocale();
        $errors = [];

        foreach ($issues as $issue) {
            $errors[$issue['field']][] = $this->dictionary->text($locale, 'BRANCH.ERR.'.$issue['code']);
        }

        if (($branch['separate_vat_activity_art36_id'] ?? null) !== null && $this->jurisdiction() === FiscalJurisdiction::Ch) {
            $errors['separate_vat_activity_art36_id'][] = $this->dictionary->text($locale, 'BRANCH.ERR.art36_not_applicable_ch');
        }

        if ($errors !== []) {
            throw ValidationException::withMessages($errors);
        }
    }

    private function releaseHeadquarters(?string $exceptId): void
    {
        CompanyBranchLocation::query()
            ->where('is_headquarters', true)
            ->when($exceptId !== null, static fn (Builder $query) => $query->whereKeyNot($exceptId))
            ->update(['is_headquarters' => false]);
    }

    private function hasIssuedDocuments(string $branchId): bool
    {
        if (SectionalDocumentSequence::query()->where('branch_id', $branchId)->where('current_last_number', '>', 0)->exists()) {
            return true;
        }

        foreach (['invoices', 'sales_orders', 'delivery_notes', 'stock_movements', 'journal_entries'] as $table) {
            if (DB::table($table)->where('branch_id', $branchId)->exists()) {
                return true;
            }
        }

        return false;
    }
}
