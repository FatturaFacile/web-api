<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\CorporateInsurance\Domain\Enums\ClaimCostType;
use Modules\CorporateInsurance\Domain\Enums\ClaimStatus;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;
use Modules\CorporateInsurance\Domain\Exceptions\InsuranceException;
use Modules\CorporateInsurance\Domain\Services\ClaimSettlementCalculator;
use Modules\CorporateInsurance\Domain\Services\Money;
use Modules\CorporateInsurance\Models\ClaimCost;
use Modules\CorporateInsurance\Models\CorporateClaim;
use Modules\CorporateInsurance\Models\CoveredAsset;

/**
 * Claim dossiers: opening, the cost ledger (repair orders, supplier invoices, appraisal fees), the loss adjuster appraisal with the deductible and
 * uncovered share of the policy, the insurer decision and the indemnity: the receivable is booked at the approval, every bank receipt is reconciled
 * against it and the dossier closes when the net indemnity is collected.
 */
final class ClaimService
{
    private const array FIELDS = [
        'policy_id', 'claim_number', 'direction', 'asset_type', 'asset_id', 'event_date', 'notified_at', 'description', 'location', 'authority_report',
        'currency', 'initial_damage_estimate', 'cost_center_id', 'repair_order_reference', 'loss_adjuster_name',
    ];

    private const array REPAIR_TYPES = [ClaimCostType::RepairInternal, ClaimCostType::RepairSupplierInvoice];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly PolicyService $policies,
        private readonly ClaimSettlementCalculator $calculator,
        private readonly InsuranceLedgerPoster $poster,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  direction, status, policy_id, q
     * @return LengthAwarePaginator<int, CorporateClaim>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = $this->withTotals(CorporateClaim::query()->with('policy:id,policy_number,insurer_name,category'));

        foreach (['direction', 'status', 'policy_id'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['q'])) {
            $needle = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static function (Builder $inner) use ($needle): void {
                $inner->whereRaw('LOWER(dossier_code) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(COALESCE(claim_number, \'\')) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(description) LIKE ?', [$needle]);
            });
        }

        return $query->orderByDesc('event_date')->orderByDesc('dossier_code')->paginate($perPage);
    }

    /**
     * @throws InsuranceException claim_not_found
     */
    public function find(string $id): CorporateClaim
    {
        $claim = $this->withTotals(CorporateClaim::query()->with(['policy', 'costs' => static fn ($costs) => $costs->orderBy('cost_date')->orderBy('created_at')]))->find($id);

        return $claim ?? throw InsuranceException::because('claim_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws InsuranceException policy_not_found|claim_outside_cover
     */
    public function create(array $data, ?string $userId): CorporateClaim
    {
        $policy = $this->policies->find((string) $data['policy_id']);

        if (CarbonImmutable::parse((string) $data['event_date'])->lessThan($policy->effective_date) || CarbonImmutable::parse((string) $data['event_date'])->greaterThanOrEqualTo($policy->expiration_date)) {
            throw InsuranceException::because('claim_outside_cover');
        }

        $assetLabel = $this->assetLabel($policy->id, $data);

        $claim = DB::transaction(fn (): CorporateClaim => CorporateClaim::query()->create(Arr::only($data, self::FIELDS) + [
            'company_id' => (string) $this->tenantContext->getTenantId(),
            'dossier_code' => $this->nextDossier(),
            'status' => ClaimStatus::Open->value,
            'asset_label' => $assetLabel,
            'currency' => $data['currency'] ?? $policy->currency,
            'created_by' => $userId,
        ]));

        return $this->find((string) $claim->id);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws InsuranceException claim_closed
     */
    public function update(string $id, array $data, ?string $userId): CorporateClaim
    {
        $claim = $this->find($id);
        $this->assertWorkable($claim, [ClaimStatus::Open, ClaimStatus::UnderAppraisal]);

        $values = Arr::except(Arr::only($data, self::FIELDS), ['policy_id', 'direction']);

        if (isset($values['event_date'])) {
            $policy = $claim->policy;

            if (CarbonImmutable::parse((string) $values['event_date'])->lessThan($policy->effective_date) || CarbonImmutable::parse((string) $values['event_date'])->greaterThanOrEqualTo($policy->expiration_date)) {
                throw InsuranceException::because('claim_outside_cover');
            }
        }

        $claim->update($values + ['updated_by' => $userId]);

        return $this->find($id);
    }

    /**
     * @throws InsuranceException claim_not_deletable
     */
    public function delete(string $id): void
    {
        $claim = $this->find($id);

        if ($claim->status !== ClaimStatus::Open || $claim->costs->isNotEmpty()) {
            throw InsuranceException::because('claim_not_deletable');
        }

        $claim->delete();
    }

    /**
     * Record the appraisal of the loss adjuster and work out the deductible, the uncovered share and the net indemnity against the policy terms.
     *
     * @param  array<string, mixed>  $data  recognized_amount, appraisal_date, loss_adjuster_name
     *
     * @throws InsuranceException claim_closed
     */
    public function appraise(string $id, array $data, ?string $userId): CorporateClaim
    {
        $claim = $this->find($id);
        $this->assertWorkable($claim, [ClaimStatus::Open, ClaimStatus::UnderAppraisal]);

        $policy = $claim->policy;
        $settlement = $this->calculator->settle(
            (string) $data['recognized_amount'],
            (string) $policy->deductible_fixed,
            (string) $policy->uncovered_percentage,
            (string) $policy->uncovered_min,
            $policy->uncovered_max === null ? null : (string) $policy->uncovered_max,
            $this->limitFor($claim),
        );

        $claim->update([
            'status' => ClaimStatus::UnderAppraisal->value,
            'appraisal_recognized_amount' => $settlement['recognized'],
            'appraisal_date' => $data['appraisal_date'] ?? now()->toDateString(),
            'loss_adjuster_name' => $data['loss_adjuster_name'] ?? $claim->loss_adjuster_name,
            'deductible_applied' => $settlement['deductible'],
            'uncovered_applied' => $settlement['uncovered'],
            'net_indemnity_expected' => $settlement['net_indemnity'],
            'updated_by' => $userId,
        ]);

        return $this->find($id);
    }

    /**
     * The settlement breakdown of the current appraisal, for the deductible panel of the dossier.
     *
     * @return array{recognized: string, deductible: string, uncovered: string, retained: string, limit: string|null, limit_applied: bool, net_indemnity: string}
     *
     * @throws InsuranceException appraisal_missing
     */
    public function breakdown(string $id): array
    {
        $claim = $this->find($id);

        if ($claim->appraisal_recognized_amount === null) {
            throw InsuranceException::because('appraisal_missing');
        }

        $policy = $claim->policy;

        return $this->calculator->settle(
            (string) $claim->appraisal_recognized_amount,
            (string) $policy->deductible_fixed,
            (string) $policy->uncovered_percentage,
            (string) $policy->uncovered_min,
            $policy->uncovered_max === null ? null : (string) $policy->uncovered_max,
            $this->limitFor($claim),
        );
    }

    /**
     * The insurer approves: the dossier is approved and the indemnity receivable is booked (a claim with nothing to pay closes at once).
     *
     * @throws InsuranceException appraisal_missing|claim_not_appraised
     */
    public function approve(string $id, ?string $approvedOn, ?string $userId): CorporateClaim
    {
        return DB::transaction(function () use ($id, $approvedOn, $userId): CorporateClaim {
            $claim = CorporateClaim::query()->lockForUpdate()->find($id) ?? throw InsuranceException::because('claim_not_found', [], 404);

            if ($claim->status !== ClaimStatus::UnderAppraisal) {
                throw InsuranceException::because('claim_not_appraised', ['status' => $claim->status->value]);
            }

            if ($claim->appraisal_recognized_amount === null) {
                throw InsuranceException::because('appraisal_missing');
            }

            $date = $approvedOn ?? now()->toDateString();
            $net = Money::round((string) $claim->net_indemnity_expected);
            $values = ['status' => ClaimStatus::Approved->value, 'approved_at' => $date, 'updated_by' => $userId];

            if (Money::isPositive($net)) {
                $entry = $this->poster->postClaimReceivable($claim, $net, $date, $userId);
                $values['receivable_journal_entry_id'] = (string) $entry->id;
            } else {
                $values['status'] = ClaimStatus::Closed->value;
                $values['closed_at'] = $date;
            }

            $claim->update($values);

            return $this->find($id);
        });
    }

    /**
     * @throws InsuranceException claim_closed
     */
    public function reject(string $id, string $reason, ?string $userId): CorporateClaim
    {
        $claim = $this->find($id);
        $this->assertWorkable($claim, [ClaimStatus::Open, ClaimStatus::UnderAppraisal]);
        $claim->update(['status' => ClaimStatus::Rejected->value, 'rejection_reason' => $reason, 'closed_at' => now()->toDateString(), 'updated_by' => $userId]);

        return $this->find($id);
    }

    /**
     * Record the bank receipt of an indemnity: Dr bank / Cr insurer receivable, a receipt line in the cost ledger and the settlement status.
     *
     * @param  array<string, mixed>  $data  amount, received_date, bank_account_id, document_reference
     *
     * @throws InsuranceException claim_not_approved|settlement_exceeds_expected
     */
    public function settleIndemnity(string $id, array $data, ?string $userId): CorporateClaim
    {
        return DB::transaction(function () use ($id, $data, $userId): CorporateClaim {
            $claim = CorporateClaim::query()->lockForUpdate()->find($id) ?? throw InsuranceException::because('claim_not_found', [], 404);

            if (! in_array($claim->status, [ClaimStatus::Approved, ClaimStatus::PartiallySettled], true) || $claim->receivable_journal_entry_id === null) {
                throw InsuranceException::because('claim_not_approved', ['status' => $claim->status->value]);
            }

            $amount = Money::round((string) $data['amount']);
            $outstanding = bcsub(Money::round((string) $claim->net_indemnity_expected), Money::round((string) $claim->indemnity_collected), 2);

            if (bccomp($amount, $outstanding, 2) > 0) {
                throw InsuranceException::because('settlement_exceeds_expected', ['outstanding' => $outstanding]);
            }

            $date = (string) ($data['received_date'] ?? now()->toDateString());
            $entry = $this->poster->postClaimReceipt($claim, $amount, $date, $data['bank_account_id'] ?? null, $userId);

            ClaimCost::query()->create([
                'company_id' => (string) $claim->company_id,
                'claim_id' => $claim->id,
                'cost_type' => ClaimCostType::SettlementReceipt->value,
                'description' => 'Indemnity receipt '.$claim->dossier_code,
                'cost_date' => $date,
                'amount' => $amount,
                'document_reference' => $data['document_reference'] ?? null,
                'journal_entry_id' => (string) $entry->id,
                'created_by' => $userId,
            ]);

            $collected = bcadd(Money::round((string) $claim->indemnity_collected), $amount, 2);
            $closed = bccomp($collected, Money::round((string) $claim->net_indemnity_expected), 2) >= 0;

            $claim->update([
                'indemnity_collected' => $collected,
                'status' => ($closed ? ClaimStatus::Closed : ClaimStatus::PartiallySettled)->value,
                'closed_at' => $closed ? $date : null,
                'updated_by' => $userId,
            ]);

            return $this->find($id);
        });
    }

    /**
     * Add a cost line (internal repair order, supplier repair invoice, appraisal fee or other) to the ledger of the dossier.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws InsuranceException claim_closed
     */
    public function addCost(string $id, array $data, ?string $userId): ClaimCost
    {
        $claim = $this->find($id);

        if (in_array($claim->status, [ClaimStatus::Closed, ClaimStatus::Rejected], true)) {
            throw InsuranceException::because('claim_closed');
        }

        return ClaimCost::query()->create(Arr::only($data, ['cost_type', 'description', 'cost_date', 'amount', 'supplier_id', 'cost_center_id', 'document_reference']) + [
            'company_id' => (string) $claim->company_id,
            'claim_id' => $claim->id,
            'created_by' => $userId,
        ]);
    }

    /**
     * @throws InsuranceException cost_not_found|cost_not_removable
     */
    public function removeCost(string $claimId, string $costId): void
    {
        $cost = ClaimCost::query()->where('claim_id', $claimId)->find($costId) ?? throw InsuranceException::because('cost_not_found', [], 404);

        if ($cost->cost_type === ClaimCostType::SettlementReceipt || $cost->journal_entry_id !== null) {
            throw InsuranceException::because('cost_not_removable');
        }

        $cost->delete();
    }

    /**
     * Store a photo, appraisal, invoice or report of the dossier; the metadata stays on the claim.
     *
     * @return array<string, mixed>
     *
     * @throws InsuranceException claim_closed
     */
    public function addAttachment(string $id, UploadedFile $file, string $kind, ?string $userId): array
    {
        $claim = $this->find($id);

        if ($claim->status === ClaimStatus::Rejected) {
            throw InsuranceException::because('claim_closed');
        }

        $attachmentId = (string) Str::uuid7();
        $name = Str::limit(preg_replace('/[^\w.\- ]+/u', '_', $file->getClientOriginalName()) ?? 'file', 120, '');
        $path = $file->storeAs('corporate-insurance/'.$claim->tenant_id.'/claims/'.$claim->id, $attachmentId.'-'.$name);

        $meta = [
            'id' => $attachmentId,
            'name' => $name,
            'kind' => $kind,
            'mime' => (string) $file->getClientMimeType(),
            'size_bytes' => (int) $file->getSize(),
            'path' => (string) $path,
            'uploaded_at' => now()->toIso8601String(),
            'uploaded_by' => $userId,
        ];

        $claim->update(['attachments' => [...($claim->attachments ?? []), $meta], 'updated_by' => $userId]);

        return $meta;
    }

    /**
     * @throws InsuranceException attachment_not_found
     */
    public function removeAttachment(string $id, string $attachmentId, ?string $userId): void
    {
        $claim = $this->find($id);
        $attachments = collect($claim->attachments ?? []);
        $target = $attachments->firstWhere('id', $attachmentId) ?? throw InsuranceException::because('attachment_not_found', [], 404);

        $claim->update(['attachments' => $attachments->reject(static fn (array $item): bool => $item['id'] === $attachmentId)->values()->all(), 'updated_by' => $userId]);
        Storage::delete((string) $target['path']);
    }

    /**
     * @return array{path: string, name: string, mime: string}
     *
     * @throws InsuranceException attachment_not_found
     */
    public function attachment(string $id, string $attachmentId): array
    {
        $claim = $this->find($id);
        $target = collect($claim->attachments ?? [])->firstWhere('id', $attachmentId);

        if ($target === null || ! Storage::exists((string) $target['path'])) {
            throw InsuranceException::because('attachment_not_found', [], 404);
        }

        return ['path' => (string) $target['path'], 'name' => (string) $target['name'], 'mime' => (string) ($target['mime'] ?? 'application/octet-stream')];
    }

    /**
     * The cap of the settlement: the sub-limit of the covered asset the claim refers to when the policy has one, else the ceiling of the policy.
     */
    private function limitFor(CorporateClaim $claim): ?string
    {
        if ($claim->asset_type !== null && $claim->asset_id !== null) {
            $link = CoveredAsset::query()->where('policy_id', $claim->policy_id)->where('asset_type', $claim->asset_type->value)->where('asset_id', $claim->asset_id)->first();

            if ($link?->sub_limit !== null) {
                return (string) $link->sub_limit;
            }
        }

        $ceiling = $claim->policy->ceiling_amount;

        return $ceiling === null ? null : (string) $ceiling;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assetLabel(string $policyId, array $data): ?string
    {
        if (empty($data['asset_type']) || empty($data['asset_id'])) {
            return null;
        }

        $link = CoveredAsset::query()->where('policy_id', $policyId)->where('asset_type', CoveredAssetType::from((string) $data['asset_type'])->value)->where('asset_id', (string) $data['asset_id'])->first();

        return $link?->asset_label;
    }

    /**
     * @param  list<ClaimStatus>  $allowed
     *
     * @throws InsuranceException claim_closed
     */
    private function assertWorkable(CorporateClaim $claim, array $allowed): void
    {
        if (! in_array($claim->status, $allowed, true)) {
            throw InsuranceException::because('claim_closed', ['status' => $claim->status->value]);
        }
    }

    /**
     * @param  Builder<CorporateClaim>  $query
     * @return Builder<CorporateClaim>
     */
    private function withTotals(Builder $query): Builder
    {
        $repair = array_map(static fn (ClaimCostType $type): string => $type->value, self::REPAIR_TYPES);

        return $query->withSum(['costs as repair_cost_total' => static fn ($costs) => $costs->whereIn('cost_type', $repair)], 'amount')
            ->withSum(['costs as appraisal_fee_total' => static fn ($costs) => $costs->where('cost_type', ClaimCostType::AppraisalFee->value)], 'amount');
    }

    /**
     * Dossier code SIN-YYYY-000001, numbered per company and year (soft deleted dossiers keep their number).
     */
    private function nextDossier(): string
    {
        $year = now()->format('Y');
        $count = CorporateClaim::query()->withTrashed()->where('dossier_code', 'like', "SIN-{$year}-%")->count();

        return sprintf('SIN-%s-%06d', $year, $count + 1);
    }
}
