<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\TransferPricing\Domain\Enums\AgreementStatus;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Models\AllocationRunLine;
use Modules\TransferPricing\Models\IntercompanyAgreement;

/**
 * Registry of the intercompany service agreements of the provider entity (the active tenant): OECD method, contractual mark-up, certified allocation
 * driver, shared cost centers, classification rules and the benefit test evidence.
 */
final class AgreementService
{
    /** Checklist of the benefit test (ESTV practice, OECD chapter VII): what the evidence must show. */
    public const array BENEFIT_CHECKLIST = [
        'service_actually_rendered', 'commercial_benefit_demonstrated', 'no_duplicate_service', 'no_shareholder_activity',
        'cost_base_documented', 'driver_certified', 'arm_length_markup_documented',
    ];

    public function __construct(private readonly TenantContext $tenants) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, IntercompanyAgreement>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return IntercompanyAgreement::query()
            ->when(! empty($filters['status']), fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['service_category']), fn ($query) => $query->where('service_category', (string) $filters['service_category']))
            ->when(! empty($filters['recipient_tenant_id']), fn ($query) => $query->where('recipient_tenant_id', (string) $filters['recipient_tenant_id']))
            ->when(! empty($filters['q']), function ($query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['q']).'%';
                $query->where(fn ($inner) => $inner->whereRaw('LOWER(contract_code) LIKE ?', [$term])->orWhereRaw('LOWER(title) LIKE ?', [$term]));
            })
            ->orderBy('contract_code')
            ->paginate($perPage);
    }

    public function find(string $id): IntercompanyAgreement
    {
        return IntercompanyAgreement::query()->find($id) ?? throw TransferPricingException::because('agreement_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): IntercompanyAgreement
    {
        $data['provider_tenant_id'] = (string) $this->tenants->getTenantId();
        $data['benefit_test_checklist'] ??= $this->emptyChecklist();

        return IntercompanyAgreement::query()->create($data + ['status' => AgreementStatus::DRAFT->value, 'created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): IntercompanyAgreement
    {
        $agreement = $this->find($id);
        unset($data['provider_tenant_id'], $data['status']);
        $agreement->fill($data + ['updated_by' => $userId])->save();

        return $agreement->refresh();
    }

    public function delete(string $id): void
    {
        $agreement = $this->find($id);

        if (AllocationRunLine::query()->where('agreement_id', $id)->exists()) {
            throw TransferPricingException::because('agreement_in_use');
        }

        DB::transaction(static fn () => $agreement->delete());
    }

    public function activate(string $id, ?string $userId): IntercompanyAgreement
    {
        $agreement = $this->find($id);

        if (($agreement->shared_cost_center_ids ?? []) === []) {
            throw TransferPricingException::because('shared_centers_required');
        }

        $agreement->fill(['status' => AgreementStatus::ACTIVE->value, 'updated_by' => $userId])->save();

        return $agreement->refresh();
    }

    public function suspend(string $id, ?string $userId): IntercompanyAgreement
    {
        $agreement = $this->find($id);
        $agreement->fill(['status' => AgreementStatus::SUSPENDED->value, 'updated_by' => $userId])->save();

        return $agreement->refresh();
    }

    /**
     * Records the benefit test evidence. The test is verified only when every point of the checklist is ticked.
     *
     * @param  array<string, mixed>  $data  verified, checklist, description
     */
    public function recordBenefitTest(string $id, array $data, ?string $userId): IntercompanyAgreement
    {
        $agreement = $this->find($id);
        $checklist = [];

        foreach (self::BENEFIT_CHECKLIST as $key) {
            $item = collect($data['checklist'] ?? [])->firstWhere('key', $key);
            $checklist[] = ['key' => $key, 'checked' => (bool) ($item['checked'] ?? false), 'evidence_note' => $item['evidence_note'] ?? null];
        }

        $allTicked = collect($checklist)->every(static fn (array $item): bool => $item['checked']);

        $agreement->fill([
            'benefit_test_checklist' => $checklist,
            'benefit_test_description' => $data['description'] ?? $agreement->benefit_test_description,
            'benefit_test_verified' => (bool) ($data['verified'] ?? false) && $allTicked,
            'updated_by' => $userId,
        ])->save();

        return $agreement->refresh();
    }

    public function attach(string $id, UploadedFile $file, ?string $userId): IntercompanyAgreement
    {
        $agreement = $this->find($id);
        $path = $file->storeAs('transfer-pricing/'.$agreement->tenant_id.'/'.$agreement->getKey(), $file->hashName(), 'local');
        $agreement->fill(['contract_attachment_path' => $path, 'updated_by' => $userId])->save();

        return $agreement->refresh();
    }

    public function attachmentPath(string $id): string
    {
        $path = $this->find($id)->contract_attachment_path;

        if ($path === null || ! Storage::disk('local')->exists($path)) {
            throw TransferPricingException::because('agreement_not_found', [], 404);
        }

        return $path;
    }

    /**
     * @return list<array{key: string, checked: bool, evidence_note: string|null}>
     */
    public function emptyChecklist(): array
    {
        return array_map(static fn (string $key): array => ['key' => $key, 'checked' => false, 'evidence_note' => null], self::BENEFIT_CHECKLIST);
    }

    /**
     * Names of the entities (tenants) of the agreements.
     *
     * @param  iterable<IntercompanyAgreement>  $agreements
     * @return array<string, string>
     */
    public function entityNames(iterable $agreements): array
    {
        $ids = [];

        foreach ($agreements as $agreement) {
            $ids[] = (string) $agreement->provider_tenant_id;
            $ids[] = (string) $agreement->recipient_tenant_id;
        }

        return Tenant::withoutGlobalScopes()->whereIn('id', array_values(array_unique($ids)))->pluck('name', 'id')->map(static fn (mixed $name): string => (string) $name)->all();
    }
}
