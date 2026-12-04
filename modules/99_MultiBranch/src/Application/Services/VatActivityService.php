<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\Art36InternalTransfer;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\SectionalDocumentSequence;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;

/**
 * Separate VAT activities of Art. 36 DPR 633/72 (Italian tenants): ATECO activity, regime and pro-rata percentage of the deduction.
 */
final class VatActivityService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, SeparateVatActivityArt36>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return SeparateVatActivityArt36::query()
            ->when(isset($filters['is_active']), static fn (Builder $query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->orderByDesc('is_main_activity')
            ->orderBy('activity_code')
            ->paginate($perPage);
    }

    /**
     * @return LengthAwarePaginator<int, Art36InternalTransfer>
     */
    public function transfers(int $perPage): LengthAwarePaginator
    {
        return Art36InternalTransfer::query()->with(['fromActivity', 'toActivity'])->orderByDesc('transfer_date')->orderByDesc('document_number')->paginate($perPage);
    }

    public function find(string $id): SeparateVatActivityArt36
    {
        return SeparateVatActivityArt36::query()->find($id) ?? throw MultiBranchRuleViolation::because('art36_activity_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): SeparateVatActivityArt36
    {
        $this->assertItalian();
        $data = $this->normalize($data);

        return DB::transaction(function () use ($data, $userId): SeparateVatActivityArt36 {
            if ($data['is_main_activity'] ?? false) {
                $this->releaseMain(null);
            }

            return SeparateVatActivityArt36::create($data + ['tenant_id' => $this->tenantContext->getTenantId(), 'created_by' => $userId]);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): SeparateVatActivityArt36
    {
        $this->assertItalian();
        $activity = $this->find($id);
        $data = $this->normalize($data);

        return DB::transaction(function () use ($activity, $data, $id): SeparateVatActivityArt36 {
            if (($data['is_main_activity'] ?? false) === true) {
                $this->releaseMain($id);
            }

            $activity->update($data);

            return $activity->refresh();
        });
    }

    public function delete(string $id): void
    {
        $activity = $this->find($id);

        $used = CompanyBranchLocation::query()->where('separate_vat_activity_art36_id', $id)->exists()
            || SectionalDocumentSequence::query()->where('separate_vat_activity_art36_id', $id)->where('current_last_number', '>', 0)->exists()
            || Art36InternalTransfer::query()->where('from_activity_id', $id)->orWhere('to_activity_id', $id)->exists()
            || DB::table('it_vat_register_entries')->where('separate_vat_activity_art36_id', $id)->exists();

        if ($used) {
            throw MultiBranchRuleViolation::because('art36_activity_in_use', [], 409);
        }

        SectionalDocumentSequence::query()->where('separate_vat_activity_art36_id', $id)->delete();
        $activity->delete();
    }

    private function assertItalian(): void
    {
        if (FiscalJurisdiction::fromCountry($this->tenantContext->getTenant()?->country) !== FiscalJurisdiction::It) {
            throw MultiBranchRuleViolation::because('art36_not_applicable_ch', [], 422);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function normalize(array $data): array
    {
        if (isset($data['activity_code']) && is_string($data['activity_code'])) {
            $data['activity_code'] = strtoupper(trim($data['activity_code']));
        }

        if (array_key_exists('ateco_code', $data) && ($data['ateco_code'] === '' || $data['ateco_code'] === null)) {
            $data['ateco_code'] = null;
        }

        return $data;
    }

    private function releaseMain(?string $exceptId): void
    {
        SeparateVatActivityArt36::query()
            ->where('is_main_activity', true)
            ->when($exceptId !== null, static fn (Builder $query) => $query->whereKeyNot($exceptId))
            ->update(['is_main_activity' => false]);
    }
}
