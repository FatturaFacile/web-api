<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use BackedEnum;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Enums\FiscalJurisdiction;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\Fiscal\FiscalStrategyResolver;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;

/** Create, change, list and delete the consignment / approval agreements. */
final class AgreementService
{
    public function __construct(private readonly FiscalStrategyResolver $strategies, private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $filters  direction, status, partner_id
     */
    public function paginate(array $filters, int $perPage = 25): LengthAwarePaginator
    {
        return ConsignmentAndApprovalStockAgreement::query()
            ->with(['partner', 'virtualWarehouse', 'lots'])
            ->when(! empty($filters['direction']), static fn ($query) => $query->where('direction', $filters['direction']))
            ->when(! empty($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
            ->when(! empty($filters['partner_id']), static fn ($query) => $query->where('partner_id', $filters['partner_id']))
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    public function find(string $id): ConsignmentAndApprovalStockAgreement
    {
        return ConsignmentAndApprovalStockAgreement::query()->with(['partner', 'virtualWarehouse', 'lots'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): ConsignmentAndApprovalStockAgreement
    {
        $partner = Contact::query()->findOrFail($data['partner_id']);
        $this->assertThresholds($data['min_stock_threshold'] ?? null, $data['max_stock_threshold'] ?? null);

        $jurisdiction = isset($data['fiscal_jurisdiction'])
            ? FiscalJurisdiction::from((string) $data['fiscal_jurisdiction'])
            : $this->strategies->jurisdictionFor($this->tenantContext->getTenant()?->country);

        return ConsignmentAndApprovalStockAgreement::create([
            'tenant_id' => $this->tenantContext->getTenantId(),
            'agreement_number' => 'CSA-'.now()->format('Y').'-'.strtoupper(substr(str_replace('-', '', (string) Str::uuid7()), -6)),
            'partner_id' => $partner->id,
            'direction' => $data['direction'],
            'agreement_type' => $data['agreement_type'],
            'fiscal_jurisdiction' => $jurisdiction->value,
            'statutory_max_days_limit' => $data['statutory_max_days_limit'] ?? 365,
            'auto_invoice_on_expiry' => $data['auto_invoice_on_expiry'] ?? true,
            'min_stock_threshold' => $data['min_stock_threshold'] ?? null,
            'max_stock_threshold' => $data['max_stock_threshold'] ?? null,
            'status' => AgreementStatus::Active->value,
            'created_by' => $userId,
        ])->load(['partner', 'virtualWarehouse']);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): ConsignmentAndApprovalStockAgreement
    {
        $agreement = ConsignmentAndApprovalStockAgreement::query()->findOrFail($id);

        $structural = array_intersect_key($data, array_flip(['partner_id', 'direction', 'agreement_type', 'fiscal_jurisdiction']));
        $changed = array_filter($structural, static function (mixed $value, string $key) use ($agreement): bool {
            $current = $agreement->{$key};

            return (string) ($current instanceof BackedEnum ? $current->value : $current) !== (string) $value;
        }, ARRAY_FILTER_USE_BOTH);

        if ($changed !== [] && $agreement->lots()->exists()) {
            throw ConsignmentRuleViolation::because('AGREEMENT_HAS_LOTS');
        }

        $min = array_key_exists('min_stock_threshold', $data) ? $data['min_stock_threshold'] : $agreement->min_stock_threshold;
        $max = array_key_exists('max_stock_threshold', $data) ? $data['max_stock_threshold'] : $agreement->max_stock_threshold;
        $this->assertThresholds($min, $max);

        if (isset($data['status']) && $data['status'] === AgreementStatus::Terminated->value && $this->hasOpenLots($agreement)) {
            throw ConsignmentRuleViolation::because('AGREEMENT_HAS_OPEN_LOTS');
        }

        $agreement->fill(array_intersect_key($data, array_flip([
            'partner_id', 'direction', 'agreement_type', 'fiscal_jurisdiction', 'statutory_max_days_limit', 'auto_invoice_on_expiry',
            'min_stock_threshold', 'max_stock_threshold', 'status',
        ])))->save();

        return $agreement->refresh()->load(['partner', 'virtualWarehouse']);
    }

    public function delete(string $id): void
    {
        $agreement = ConsignmentAndApprovalStockAgreement::query()->findOrFail($id);

        if ($agreement->lots()->exists()) {
            throw ConsignmentRuleViolation::because('AGREEMENT_HAS_LOTS');
        }

        DB::transaction(static fn () => $agreement->delete());
    }

    private function hasOpenLots(ConsignmentAndApprovalStockAgreement $agreement): bool
    {
        return $agreement->lots()->whereIn('status', LotStatus::openValues())->where('remaining_open_qty_at_partner', '>', 0)->exists();
    }

    private function assertThresholds(mixed $min, mixed $max): void
    {
        if ($min !== null && $max !== null && (float) $max < (float) $min) {
            throw ConsignmentRuleViolation::because('MAX_BELOW_MIN');
        }
    }
}
