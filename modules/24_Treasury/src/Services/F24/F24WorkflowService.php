<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Validation\ValidationException;
use InvalidArgumentException;
use Modules\Treasury\Models\BankAccount;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Models\F24TaxCredit;

/**
 * The electronic filing of an F24 after it has been validated: telematic export (Entratel flow), submission, and the
 * quietanza that settles it (ledger closure) or the rejection that sends it back to the draft state.
 *
 * `draft` -> `validated` -> `generated` (exported) -> `submitted` -> `settled` | `rejected`.
 */
final readonly class F24WorkflowService
{
    private const string SUPPLIER_CODE = 'FATTFACILE';

    public function __construct(
        private F24DelegationService $delegations,
        private F24EntratelFileBuilder $builder,
        private F24SettlementPoster $poster,
        private TenantContext $tenantContext,
    ) {}

    /**
     * Exports the delegation as the Entratel flow after the formal checks of the telematic channel.
     *
     * @throws ValidationException when the delegation is not exportable or does not pass the checks
     */
    public function export(F24Delegation $delegation, ?CarbonImmutable $now = null): F24Delegation
    {
        $now ??= CarbonImmutable::now();

        return DB::transaction(function () use ($delegation, $now): F24Delegation {
            $delegation = F24Delegation::query()->lockForUpdate()->findOrFail($delegation->id)->load('lines');

            if (! in_array($delegation->status, [F24Delegation::DRAFT, F24Delegation::VALIDATED], true)) {
                throw ValidationException::withMessages(['status' => __('treasury_flows.f24.not_editable')]);
            }

            $issues = $this->delegations->issues($delegation, $now->startOfDay(), true);

            if ($issues !== []) {
                throw $this->delegations->exception($issues);
            }

            $content = $this->builder->build($delegation, $delegation->lines, $this->payerIban($delegation), self::SUPPLIER_CODE, $this->supplierFiscalCode(), $now);
            $delegation->update([
                'status' => F24Delegation::GENERATED,
                'export_format' => F24Delegation::FORMAT_ENTRATEL,
                'entratel_file_name' => 'IT'.$delegation->taxpayer_fiscal_code.'_F24_'.$delegation->payment_date->format('Ymd').'.f24',
                'entratel_content' => $content,
                'entratel_hash' => hash('sha256', $content),
                'validated_at' => $delegation->validated_at ?? $now,
                'generated_at' => $now,
                'exported_at' => $now,
            ]);

            return $delegation->refresh()->load('lines');
        });
    }

    /**
     * @throws ValidationException when the delegation has not been exported
     */
    public function submit(F24Delegation $delegation, ?string $reference, ?CarbonImmutable $now = null): F24Delegation
    {
        if ($delegation->status !== F24Delegation::GENERATED) {
            throw ValidationException::withMessages(['status' => __('treasury_flows.f24.not_generated')]);
        }

        $delegation->update([
            'status' => F24Delegation::SUBMITTED,
            'submitted_at' => $now ?? CarbonImmutable::now(),
            'submission_reference' => $reference,
        ]);

        return $delegation->refresh();
    }

    /**
     * Registers the quietanza and closes the ledger: liabilities settled, credits offset, bank outflow booked, VAT and
     * withholding deadlines marked paid, credit register consumed. Repeating the call for a settled form changes nothing.
     *
     * @param  array{quietanza_date: string, quietanza_protocol: string, quietanza_bank_reference?: string|null}  $data
     *
     * @throws ValidationException when the form was not exported or the ledger refuses the posting
     */
    public function registerQuietanza(F24Delegation $delegation, array $data, ?UploadedFile $receipt, ?string $userId): F24Delegation
    {
        $settled = DB::transaction(function () use ($delegation, $data, $userId): F24Delegation {
            $delegation = F24Delegation::query()->lockForUpdate()->findOrFail($delegation->id)->load('lines');

            if ($delegation->status === F24Delegation::SETTLED) {
                return $delegation;
            }

            if (! in_array($delegation->status, [F24Delegation::GENERATED, F24Delegation::SUBMITTED], true)) {
                throw ValidationException::withMessages(['status' => __('treasury_flows.f24.not_exported')]);
            }

            $date = CarbonImmutable::parse($data['quietanza_date'])->toDateString();
            $delegation->fill([
                'quietanza_date' => $date,
                'quietanza_protocol' => $data['quietanza_protocol'],
                'quietanza_bank_reference' => $data['quietanza_bank_reference'] ?? null,
            ]);
            $journals = $this->poster->settle($delegation, $delegation->lines, $date, $userId);
            $this->consumeCredits($delegation);
            $delegation->fill([
                'status' => F24Delegation::SETTLED,
                'settled_at' => CarbonImmutable::now(),
                'settled_by' => $userId,
                'submitted_at' => $delegation->submitted_at ?? CarbonImmutable::now(),
                'settlement_journal_id' => $journals['settlement_journal_id'],
                'compensation_journal_id' => $journals['compensation_journal_id'],
            ])->save();

            return $delegation->refresh()->load('lines');
        });

        // The receipt file is stored once the ledger is closed: a failed posting leaves no orphan file behind.
        if ($receipt !== null && $settled->quietanza_file_path === null) {
            $settled->update($this->store($settled, $receipt));
        }

        return $settled->refresh()->load('lines');
    }

    /**
     * The bank or the channel rejected the flow: the form returns to the draft state to be corrected and exported again.
     *
     * @throws ValidationException when the form is not waiting for the outcome of the channel
     */
    public function reject(F24Delegation $delegation, string $reason, ?CarbonImmutable $now = null): F24Delegation
    {
        if (! in_array($delegation->status, [F24Delegation::GENERATED, F24Delegation::SUBMITTED], true)) {
            throw ValidationException::withMessages(['status' => __('treasury_flows.f24.not_exported')]);
        }

        $delegation->update([
            'status' => F24Delegation::REJECTED,
            'rejected_at' => $now ?? CarbonImmutable::now(),
            'rejection_reason' => $reason,
        ]);

        return $delegation->refresh();
    }

    /**
     * Returns a rejected form to the draft state, dropping the flow that was refused.
     *
     * @throws ValidationException when the form was not rejected
     */
    public function reopen(F24Delegation $delegation): F24Delegation
    {
        if ($delegation->status !== F24Delegation::REJECTED) {
            throw ValidationException::withMessages(['status' => __('treasury_flows.f24.not_rejected')]);
        }

        $delegation->update([
            'status' => F24Delegation::DRAFT,
            'export_format' => null,
            'file_name' => null,
            'file_content' => null,
            'file_hash' => null,
            'entratel_file_name' => null,
            'entratel_content' => null,
            'entratel_hash' => null,
            'generated_at' => null,
            'exported_at' => null,
            'submitted_at' => null,
            'submission_reference' => null,
            'validated_at' => null,
        ]);

        return $delegation->refresh()->load('lines');
    }

    private function consumeCredits(F24Delegation $delegation): void
    {
        foreach ($delegation->lines as $line) {
            if (bccomp((string) $line->credit_amount, '0', 2) !== 1) {
                continue;
            }

            $credit = F24TaxCredit::query()
                ->where('tax_code', $line->tax_code)
                ->where('reference_year', (string) $line->reference_year)
                ->lockForUpdate()
                ->first();

            $credit?->update(['used_amount' => bcadd((string) $credit->used_amount, (string) $line->credit_amount, 2)]);
        }
    }

    /**
     * @return array{quietanza_file_name: string, quietanza_file_path: string}
     */
    private function store(F24Delegation $delegation, UploadedFile $receipt): array
    {
        $name = basename((string) $receipt->getClientOriginalName());
        $path = $receipt->storeAs('f24/quietanza/'.$delegation->tenant_id, $delegation->id.'-'.$name, 'local');

        return ['quietanza_file_name' => $name, 'quietanza_file_path' => (string) $path];
    }

    public function receiptPath(F24Delegation $delegation): ?string
    {
        $path = (string) $delegation->quietanza_file_path;

        return $path !== '' && Storage::disk('local')->exists($path) ? $path : null;
    }

    private function payerIban(F24Delegation $delegation): string
    {
        $account = $delegation->bank_account_id === null ? null : BankAccount::query()->find($delegation->bank_account_id);

        if ($account === null && bccomp((string) $delegation->total_payable, '0', 2) === 1) {
            throw new InvalidArgumentException('The delegation has no debit account.');
        }

        return (string) $account?->iban;
    }

    private function supplierFiscalCode(): string
    {
        return (string) Tenant::query()->whereKey($this->tenantContext->getTenantId())->value('fiscal_code');
    }
}
