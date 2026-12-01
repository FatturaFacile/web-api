<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use App\Exceptions\BusinessRuleException;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SupplierPortal\SelfBilling\Enums\AgreementStatus;
use Modules\SupplierPortal\SelfBilling\Enums\FiscalRegime;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingEvent;

/**
 * Lifecycle of the self-billing agreements. Approval is maker-checker: the user who wrote or submitted an agreement can
 * never approve or reject it, and an agreement cannot be approved before the supplier's acceptance is on file (a signed
 * document or an electronic acceptance on the portal). Only an ACTIVE agreement bills.
 */
final readonly class SelfBillingAgreementService
{
    public function __construct(private SelfBillingHistory $history, private SelfBillingArtifactStore $store) {}

    /**
     * @param  array<string, mixed>  $data  validated payload of the request
     */
    public function create(string $tenantId, array $data, ?string $actorId): SelfBillingAgreement
    {
        $this->assertNoOverlap($tenantId, $data, null);

        return DB::transaction(function () use ($tenantId, $data, $actorId): SelfBillingAgreement {
            $agreement = SelfBillingAgreement::query()->create([
                ...$this->attributes($data),
                'tenant_id' => $tenantId,
                'agreement_number' => (string) ($data['agreement_number'] ?? 'SBA-'.strtoupper(substr(str_replace('-', '', (string) Str::uuid()), 0, 10))),
                'status' => AgreementStatus::Draft->value,
                'series_next_number' => max(1, (int) ($data['series_start_number'] ?? 1)),
                'created_by' => $actorId,
            ]);
            $this->history->record(SelfBillingEvent::AgreementSubject, $agreement, 'agreement_created', null, AgreementStatus::Draft->value, $actorId);

            return $agreement;
        });
    }

    /**
     * Changes a DRAFT agreement. The numbering series cannot change once a document was numbered with it.
     *
     * @param  array<string, mixed>  $data
     */
    public function update(SelfBillingAgreement $agreement, array $data, ?string $actorId): SelfBillingAgreement
    {
        $this->assertStatus($agreement, [AgreementStatus::Draft], 'agreement_not_editable');
        $this->assertNoOverlap((string) $agreement->tenant_id, [...$agreement->only(['supplier_id', 'source_type', 'effective_from', 'effective_to']), ...$data], $agreement->id);

        return DB::transaction(function () use ($agreement, $data, $actorId): SelfBillingAgreement {
            $agreement->forceFill($this->attributes($data));

            if (isset($data['agreement_number'])) {
                $agreement->agreement_number = (string) $data['agreement_number'];
            }

            if (isset($data['series_start_number'])) {
                $agreement->series_next_number = max(1, (int) $data['series_start_number']);
            }

            $agreement->save();
            $this->history->record(SelfBillingEvent::AgreementSubject, $agreement, 'agreement_updated', $agreement->status, $agreement->status, $actorId);

            return $agreement;
        });
    }

    public function delete(SelfBillingAgreement $agreement, ?string $actorId): void
    {
        $this->assertStatus($agreement, [AgreementStatus::Draft], 'agreement_not_editable');

        if ($agreement->runs()->exists()) {
            throw new BusinessRuleException(__('self_billing.errors.agreement_has_runs'));
        }

        DB::transaction(function () use ($agreement, $actorId): void {
            $this->history->record(SelfBillingEvent::AgreementSubject, $agreement, 'agreement_deleted', $agreement->status, null, $actorId);
            $agreement->delete();
        });
    }

    public function submit(SelfBillingAgreement $agreement, ?string $actorId): SelfBillingAgreement
    {
        return $this->transition($agreement, AgreementStatus::PendingApproval, 'agreement_submitted', $actorId, ['submitted_by' => $actorId, 'submitted_at' => now(), 'status_reason' => null]);
    }

    /**
     * Approves a pending agreement (maker-checker) and activates it; a recurring agreement is scheduled from the first day
     * it can bill.
     */
    public function approve(SelfBillingAgreement $agreement, ?string $actorId): SelfBillingAgreement
    {
        $this->assertChecker($agreement, $actorId);

        if (! $agreement->isAccepted()) {
            throw new BusinessRuleException(__('self_billing.errors.acceptance_required'));
        }

        $this->assertNoOverlap((string) $agreement->tenant_id, $agreement->only(['supplier_id', 'source_type', 'effective_from', 'effective_to']), $agreement->id);
        $today = CarbonImmutable::today();
        $first = $agreement->effective_from->greaterThan($today) ? CarbonImmutable::parse($agreement->effective_from->toDateString()) : $today;

        return $this->transition($agreement, AgreementStatus::Active, 'agreement_approved', $actorId, [
            'decided_by' => $actorId,
            'decided_at' => now(),
            'status_reason' => null,
            'next_run_on' => $agreement->frequencyEnum()->value === 'MANUAL' ? null : $first->toDateString(),
        ]);
    }

    public function reject(SelfBillingAgreement $agreement, string $reason, ?string $actorId): SelfBillingAgreement
    {
        $this->assertChecker($agreement, $actorId);

        return $this->transition($agreement, AgreementStatus::Draft, 'agreement_rejected', $actorId, ['decided_by' => $actorId, 'decided_at' => now(), 'status_reason' => $reason, 'submitted_by' => null, 'submitted_at' => null], ['reason' => 'recorded']);
    }

    public function suspend(SelfBillingAgreement $agreement, string $reason, ?string $actorId): SelfBillingAgreement
    {
        return $this->transition($agreement, AgreementStatus::Suspended, 'agreement_suspended', $actorId, ['status_reason' => $reason]);
    }

    public function resume(SelfBillingAgreement $agreement, ?string $actorId): SelfBillingAgreement
    {
        if ($agreement->effective_to !== null && $agreement->effective_to->toDateString() < CarbonImmutable::today()->toDateString()) {
            throw new BusinessRuleException(__('self_billing.errors.agreement_outside_validity'));
        }

        return $this->transition($agreement, AgreementStatus::Active, 'agreement_resumed', $actorId, ['status_reason' => null]);
    }

    public function terminate(SelfBillingAgreement $agreement, string $reason, ?string $actorId): SelfBillingAgreement
    {
        return $this->transition($agreement, AgreementStatus::Terminated, 'agreement_terminated', $actorId, ['status_reason' => $reason, 'next_run_on' => null]);
    }

    /**
     * Records the evidence of a signed acceptance handed over on paper or by mail: the signing date, a reference and,
     * optionally, the scanned document.
     */
    public function recordAcceptance(SelfBillingAgreement $agreement, string $signedOn, string $reference, ?UploadedFile $document, ?string $actorId): SelfBillingAgreement
    {
        $this->assertStatus($agreement, [AgreementStatus::Draft, AgreementStatus::PendingApproval], 'agreement_not_editable');
        $path = null;

        if ($document !== null) {
            $path = $document->storeAs("self-billing/{$agreement->tenant_id}/agreements/{$agreement->id}", Str::uuid()->toString().'.'.$document->getClientOriginalExtension(), $this->store->disk());
            $path = $path === false ? null : $path;
        }

        return DB::transaction(function () use ($agreement, $signedOn, $reference, $path, $actorId): SelfBillingAgreement {
            $agreement->forceFill([
                'acceptance_signed_on' => $signedOn,
                'acceptance_reference' => $reference,
                'acceptance_document_path' => $path ?? $agreement->acceptance_document_path,
                'acceptance_source' => 'MANUAL',
            ])->save();
            $this->history->record(SelfBillingEvent::AgreementSubject, $agreement, 'acceptance_recorded', $agreement->status, $agreement->status, $actorId, ['reference' => $reference, 'has_document' => $path !== null]);

            return $agreement;
        });
    }

    /**
     * The supplier accepts the procedure electronically on its portal: the moment, the address and the portal access it
     * used are kept as evidence. An agreement that is only a draft cannot be accepted, and an acceptance is given once.
     */
    public function acceptElectronically(SelfBillingAgreement $agreement, ?string $ip, ?string $userAgent, ?string $portalAccessId, ?string $label): SelfBillingAgreement
    {
        $this->assertStatus($agreement, [AgreementStatus::PendingApproval, AgreementStatus::Active, AgreementStatus::Suspended], 'agreement_not_acceptable');

        if ($agreement->accepted_at !== null) {
            throw new BusinessRuleException(__('self_billing.errors.already_accepted'));
        }

        return DB::transaction(function () use ($agreement, $ip, $userAgent, $portalAccessId, $label): SelfBillingAgreement {
            $now = now();
            $agreement->forceFill([
                'accepted_at' => $now,
                'accepted_ip' => $ip,
                'accepted_user_agent' => $userAgent !== null ? mb_substr($userAgent, 0, 255) : null,
                'accepted_portal_access_id' => $portalAccessId,
                'accepted_by_label' => $label,
                'acceptance_source' => 'PORTAL',
                'acceptance_signed_on' => $agreement->acceptance_signed_on ?? $now->toDateString(),
                'acceptance_reference' => $agreement->acceptance_reference ?? 'PORTAL-'.$now->format('YmdHis'),
            ])->save();
            $this->history->record(SelfBillingEvent::AgreementSubject, $agreement, 'acceptance_electronic', $agreement->status, $agreement->status, $portalAccessId, ['portal_access' => $portalAccessId], 'SUPPLIER');

            return $agreement;
        });
    }

    /**
     * Marks the ACTIVE agreements whose validity ended before $today as EXPIRED. Returns how many.
     */
    public function expireDue(CarbonImmutable $today): int
    {
        $expired = 0;

        $due = SelfBillingAgreement::query()
            ->where('status', AgreementStatus::Active->value)
            ->whereNotNull('effective_to')
            ->whereDate('effective_to', '<', $today->toDateString())
            ->get();

        foreach ($due as $agreement) {
            $this->transition($agreement, AgreementStatus::Expired, 'agreement_expired', null, ['next_run_on' => null], [], 'SYSTEM');
            $expired++;
        }

        return $expired;
    }

    /**
     * Active recurring agreements whose next run is due on $today, oldest due first.
     *
     * @return \Illuminate\Database\Eloquent\Collection<int, SelfBillingAgreement>
     */
    public function dueForRun(CarbonImmutable $today): \Illuminate\Database\Eloquent\Collection
    {
        return SelfBillingAgreement::query()
            ->where('status', AgreementStatus::Active->value)
            ->where('frequency', '!=', 'MANUAL')
            ->whereNotNull('next_run_on')
            ->whereDate('next_run_on', '<=', $today->toDateString())
            ->whereDate('effective_from', '<=', $today->toDateString())
            ->where(static fn (Builder $query) => $query->whereNull('effective_to')->orWhereDate('effective_to', '>=', $today->toDateString()))
            ->orderBy('next_run_on')
            ->get();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        $isItaly = ($data['fiscal_regime'] ?? null) === FiscalRegime::It->value;

        return array_filter([
            'supplier_id' => $data['supplier_id'] ?? null,
            'fiscal_regime' => $data['fiscal_regime'] ?? null,
            'document_type' => $isItaly ? ($data['document_type'] ?? 'TD01') : null,
            'source_type' => $data['source_type'] ?? null,
            'frequency' => $data['frequency'] ?? null,
            'effective_from' => $data['effective_from'] ?? null,
            'series_prefix' => $data['series_prefix'] ?? null,
            'series_yearly_reset' => $data['series_yearly_reset'] ?? null,
            'series_padding' => $data['series_padding'] ?? null,
            'currency' => isset($data['currency']) ? strtoupper((string) $data['currency']) : null,
            'document_language' => $data['document_language'] ?? null,
            'supplier_fiscal_regime' => $data['supplier_fiscal_regime'] ?? null,
            'default_vat_rate' => $data['default_vat_rate'] ?? null,
            'default_vat_nature' => $data['default_vat_nature'] ?? null,
            'vat_legal_reference' => $data['vat_legal_reference'] ?? null,
            'payment_terms_days' => $data['payment_terms_days'] ?? null,
            'payment_terms_code' => $data['payment_terms_code'] ?? null,
            'notes' => $data['notes'] ?? null,
        ], static fn (mixed $value): bool => $value !== null) + [
            'effective_to' => $data['effective_to'] ?? null,
        ];
    }

    /**
     * @param  list<AgreementStatus>  $allowed
     */
    private function assertStatus(SelfBillingAgreement $agreement, array $allowed, string $error): void
    {
        if (! in_array($agreement->statusEnum(), $allowed, true)) {
            throw new BusinessRuleException(__('self_billing.errors.'.$error, ['status' => $agreement->status]));
        }
    }

    private function assertChecker(SelfBillingAgreement $agreement, ?string $actorId): void
    {
        if ($actorId !== null && ((string) $agreement->created_by === $actorId || (string) $agreement->submitted_by === $actorId)) {
            throw new BusinessRuleException(__('self_billing.errors.maker_checker'));
        }
    }

    /**
     * No two agreements of the same supplier and source type that are pending, active or suspended may overlap in time.
     *
     * @param  array<string, mixed>  $data
     */
    private function assertNoOverlap(string $tenantId, array $data, ?string $ignoreId): void
    {
        $from = (string) ($data['effective_from'] instanceof \DateTimeInterface ? $data['effective_from']->format('Y-m-d') : $data['effective_from']);
        $to = ($data['effective_to'] ?? null) === null ? null : (string) ($data['effective_to'] instanceof \DateTimeInterface ? $data['effective_to']->format('Y-m-d') : $data['effective_to']);

        $overlap = SelfBillingAgreement::query()
            ->where('tenant_id', $tenantId)
            ->where('supplier_id', (string) $data['supplier_id'])
            ->where('source_type', (string) $data['source_type'])
            ->whereIn('status', [AgreementStatus::PendingApproval->value, AgreementStatus::Active->value, AgreementStatus::Suspended->value])
            ->when($ignoreId !== null, static fn (Builder $query) => $query->where('id', '!=', $ignoreId))
            ->where(static fn (Builder $query) => $query->whereNull('effective_to')->orWhereDate('effective_to', '>=', $from))
            ->when($to !== null, static fn (Builder $query) => $query->whereDate('effective_from', '<=', (string) $to))
            ->exists();

        if ($overlap) {
            throw new BusinessRuleException(__('self_billing.errors.agreement_overlap'));
        }
    }

    /**
     * @param  array<string, mixed>  $attributes
     * @param  array<string, mixed>  $payload
     */
    private function transition(SelfBillingAgreement $agreement, AgreementStatus $target, string $event, ?string $actorId, array $attributes = [], array $payload = [], string $actorType = 'USER'): SelfBillingAgreement
    {
        $from = $agreement->statusEnum();

        if (! $from->canTransitionTo($target)) {
            throw new BusinessRuleException(__('self_billing.errors.transition_invalid', ['from' => $from->value, 'to' => $target->value]));
        }

        return DB::transaction(function () use ($agreement, $target, $event, $actorId, $attributes, $payload, $from, $actorType): SelfBillingAgreement {
            $agreement->forceFill([...$attributes, 'status' => $target->value])->save();
            $this->history->record(SelfBillingEvent::AgreementSubject, $agreement, $event, $from->value, $target->value, $actorId, $payload, $actorType);

            return $agreement;
        });
    }
}
