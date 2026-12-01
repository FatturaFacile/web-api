<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Models\SddMandateEvent;
use Modules\Treasury\Services\IbanValidator;

/**
 * Lifecycle of the SEPA Direct Debit mandates of the customers. Every change appends an entry to the immutable consent
 * log: the signature, each amendment (with the previous IBAN and reference, as the SEDA modification needs), suspension,
 * reactivation, revocation and expiry. A revoked or expired mandate never comes back; a new mandate is signed instead.
 */
final readonly class SddMandateService
{
    public function __construct(private IbanValidator $ibans, private TenantContext $tenantContext) {}

    /**
     * @return Collection<int, SddMandate>
     */
    public function list(?string $status = null, ?string $scheme = null, ?string $customerId = null): Collection
    {
        return SddMandate::query()
            ->when($status, fn ($query, string $value) => $query->where('status', $value))
            ->when($scheme, fn ($query, string $value) => $query->where('scheme', $value))
            ->when($customerId, fn ($query, string $value) => $query->where('customer_id', $value))
            ->latest('signature_date')
            ->get();
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws ValidationException when the IBAN is invalid or the mandate reference is already used
     */
    public function create(array $data, ?string $userId): SddMandate
    {
        $iban = $this->iban((string) $data['debtor_iban']);
        $tenantId = (string) $this->tenantContext->getTenantId();
        $reference = strtoupper(trim((string) $data['mandate_reference']));

        if (SddMandate::query()->where('mandate_reference', $reference)->exists()) {
            throw ValidationException::withMessages(['mandate_reference' => __('treasury_sdd.errors.reference_taken')]);
        }

        return DB::transaction(function () use ($data, $userId, $iban, $tenantId, $reference): SddMandate {
            $mandate = SddMandate::create([
                'tenant_id' => $tenantId,
                'customer_id' => $data['customer_id'],
                'bank_account_id' => $data['bank_account_id'] ?? null,
                'mandate_reference' => $reference,
                'scheme' => $data['scheme'],
                'sequence_mode' => $data['sequence_mode'] ?? SddMandate::RECURRENT,
                'status' => SddMandate::ACTIVE,
                'signature_date' => $data['signature_date'],
                'valid_until' => $data['valid_until'] ?? null,
                'debtor_name' => trim((string) $data['debtor_name']),
                'debtor_iban' => $iban,
                'debtor_bic' => isset($data['debtor_bic']) ? strtoupper((string) $data['debtor_bic']) : null,
                'creditor_identifier' => isset($data['creditor_identifier']) ? strtoupper(trim((string) $data['creditor_identifier'])) : null,
                'notice_days' => (int) ($data['notice_days'] ?? 14),
                'created_by' => $userId,
            ]);
            $this->log($mandate, SddMandateEvent::CONSENT, ['scheme' => $mandate->scheme, 'signature_date' => $mandate->signature_date->toDateString(), 'debtor_iban' => $iban], $userId);

            return $mandate;
        });
    }

    /**
     * Amends the debtor account, name or the mandate reference (a SEDA modification). The previous values are kept on
     * the mandate and in the log, and the alignment with the debtor bank is required again.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws ValidationException when the mandate is no longer in force
     */
    public function amend(SddMandate $mandate, array $data, ?string $userId): SddMandate
    {
        $this->assertInForce($mandate);

        return DB::transaction(function () use ($mandate, $data, $userId): SddMandate {
            $changes = [];
            $before = ['debtor_iban' => $mandate->debtor_iban, 'mandate_reference' => $mandate->mandate_reference, 'debtor_name' => $mandate->debtor_name];

            if (isset($data['debtor_iban'])) {
                $iban = $this->iban((string) $data['debtor_iban']);

                if ($iban !== $mandate->debtor_iban) {
                    $changes['previous_debtor_iban'] = $mandate->debtor_iban;
                    $changes['debtor_iban'] = $iban;
                }
            }

            if (isset($data['debtor_bic'])) {
                $changes['debtor_bic'] = strtoupper((string) $data['debtor_bic']);
            }

            if (isset($data['debtor_name']) && trim((string) $data['debtor_name']) !== $mandate->debtor_name) {
                $changes['debtor_name'] = trim((string) $data['debtor_name']);
            }

            if (isset($data['mandate_reference']) && strtoupper(trim((string) $data['mandate_reference'])) !== $mandate->mandate_reference) {
                $reference = strtoupper(trim((string) $data['mandate_reference']));

                if (SddMandate::query()->where('mandate_reference', $reference)->exists()) {
                    throw ValidationException::withMessages(['mandate_reference' => __('treasury_sdd.errors.reference_taken')]);
                }

                $changes['previous_mandate_reference'] = $mandate->mandate_reference;
                $changes['mandate_reference'] = $reference;
            }

            if (isset($data['notice_days'])) {
                $changes['notice_days'] = (int) $data['notice_days'];
            }

            if ($changes === []) {
                return $mandate;
            }

            // A changed identifier or account has to be aligned with the debtor bank again.
            $aligned = array_intersect_key($changes, ['debtor_iban' => 1, 'mandate_reference' => 1]) === [];
            $mandate->update($changes + [
                'amendment_count' => $mandate->amendment_count + 1,
                'seda_status' => $aligned ? $mandate->seda_status : SddMandate::SEDA_NOT_SENT,
            ]);
            $this->log($mandate, SddMandateEvent::AMENDED, ['before' => $before, 'changes' => $changes], $userId);

            return $mandate->refresh();
        });
    }

    /**
     * @throws ValidationException when the mandate is not active
     */
    public function suspend(SddMandate $mandate, ?string $reason, ?string $userId): SddMandate
    {
        if ($mandate->status !== SddMandate::ACTIVE) {
            throw ValidationException::withMessages(['status' => __('treasury_sdd.errors.not_active')]);
        }

        return DB::transaction(function () use ($mandate, $reason, $userId): SddMandate {
            $mandate->update(['status' => SddMandate::SUSPENDED, 'suspended_at' => CarbonImmutable::now()]);
            $this->log($mandate, SddMandateEvent::SUSPENDED, ['reason' => $reason], $userId);

            return $mandate->refresh();
        });
    }

    /**
     * @throws ValidationException when the mandate is not suspended
     */
    public function reactivate(SddMandate $mandate, ?string $userId): SddMandate
    {
        if ($mandate->status !== SddMandate::SUSPENDED) {
            throw ValidationException::withMessages(['status' => __('treasury_sdd.errors.not_suspended')]);
        }

        return DB::transaction(function () use ($mandate, $userId): SddMandate {
            $mandate->update(['status' => SddMandate::ACTIVE, 'suspended_at' => null]);
            $this->log($mandate, SddMandateEvent::REACTIVATED, [], $userId);

            return $mandate->refresh();
        });
    }

    /**
     * @throws ValidationException when the mandate is already revoked or expired
     */
    public function revoke(SddMandate $mandate, string $reason, ?string $userId, string $event = SddMandateEvent::REVOKED): SddMandate
    {
        $this->assertInForce($mandate);

        return DB::transaction(function () use ($mandate, $reason, $userId, $event): SddMandate {
            $mandate->update(['status' => SddMandate::REVOKED, 'revoked_at' => CarbonImmutable::now(), 'revocation_reason' => mb_substr($reason, 0, 255)]);
            $this->log($mandate, $event, ['reason' => $reason], $userId);

            return $mandate->refresh();
        });
    }

    /**
     * Expires the active mandates that were not used for 36 months (EPC rule) or whose validity ended.
     *
     * @return int number of mandates expired
     */
    public function expireStale(?CarbonImmutable $today = null): int
    {
        $today ??= CarbonImmutable::today();
        $expired = 0;

        $mandates = SddMandate::query()->whereIn('status', [SddMandate::ACTIVE, SddMandate::SUSPENDED])->get();

        foreach ($mandates as $mandate) {
            $lastUse = $mandate->last_collection_date ?? $mandate->signature_date;
            $ended = $mandate->valid_until !== null && $mandate->valid_until->lessThan($today);

            if (! $ended && $lastUse->addMonths(36)->greaterThanOrEqualTo($today)) {
                continue;
            }

            DB::transaction(function () use ($mandate, $ended): void {
                $mandate->update(['status' => SddMandate::EXPIRED]);
                $this->log($mandate, SddMandateEvent::EXPIRED, ['reason' => $ended ? 'valid_until' : 'unused_36_months'], null);
            });
            $expired++;
        }

        return $expired;
    }

    /**
     * Attaches the signed mandate document.
     */
    public function attachDocument(SddMandate $mandate, UploadedFile $file, ?string $userId): SddMandate
    {
        $name = basename((string) $file->getClientOriginalName());
        $path = $file->storeAs('sdd/mandates/'.$mandate->tenant_id, $mandate->id.'-'.$name, 'local');

        return DB::transaction(function () use ($mandate, $name, $path, $userId): SddMandate {
            $mandate->update(['document_name' => $name, 'document_path' => (string) $path]);
            $this->log($mandate, SddMandateEvent::DOCUMENT_ATTACHED, ['name' => $name], $userId);

            return $mandate->refresh();
        });
    }

    /**
     * Appends an entry to the consent log of the mandate.
     *
     * @param  array<string, mixed>  $payload
     */
    public function log(SddMandate $mandate, string $event, array $payload, ?string $userId): SddMandateEvent
    {
        return SddMandateEvent::create([
            'tenant_id' => $mandate->tenant_id,
            'mandate_id' => $mandate->id,
            'event' => $event,
            'payload' => $payload,
            'actor_id' => $userId,
            'occurred_at' => CarbonImmutable::now(),
        ]);
    }

    /**
     * @throws ValidationException
     */
    private function assertInForce(SddMandate $mandate): void
    {
        if (! in_array($mandate->status, [SddMandate::ACTIVE, SddMandate::SUSPENDED], true)) {
            throw ValidationException::withMessages(['status' => __('treasury_sdd.errors.not_in_force')]);
        }
    }

    /**
     * @throws ValidationException
     */
    private function iban(string $value): string
    {
        $iban = $this->ibans->normalize($value);

        if (! $this->ibans->isValid($iban)) {
            throw ValidationException::withMessages(['debtor_iban' => __('treasury_sdd.errors.iban_invalid')]);
        }

        return $iban;
    }
}
