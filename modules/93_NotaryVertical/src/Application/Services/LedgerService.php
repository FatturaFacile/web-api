<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\NotaryVertical\Domain\Enums\EscrowStatus;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\LedgerAccount;
use Modules\NotaryVertical\Domain\Enums\LedgerBucket;
use Modules\NotaryVertical\Domain\Enums\LedgerDirection;
use Modules\NotaryVertical\Domain\Enums\LedgerMovementType;
use Modules\NotaryVertical\Domain\Enums\MuiStatus;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Models\DeedDossier;
use Modules\NotaryVertical\Models\EscrowDeposit;
use Modules\NotaryVertical\Models\LedgerMovement;
use Modules\NotaryVertical\Models\MuiSubmission;

/**
 * Ledger of the dedicated bank account ex art. 1 cc. 63-67 L. 147/2013 (Klientengeldkonto in Switzerland) and of the ordinary studio account.
 *
 * An incoming client payment is split cent for cent: tax advances (MUI) and price escrow go to the dedicated account, professional fees and VAT to the
 * ordinary account. Tax advances are spent by the electronic F24 / MUI debit; the price escrow is released to the seller only when the transcription of
 * the deed is verified free of prejudicial formalities. Interest accrued on the dedicated account is remitted to the State (Fondo PMI).
 * All amounts are computed in cents.
 */
final class LedgerService
{
    private const array HELD_BUCKETS = [LedgerBucket::TAX_ADVANCE, LedgerBucket::PRICE_ESCROW, LedgerBucket::INTEREST];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * Registers an incoming payment split between tax advances, price escrow and professional fees.
     *
     * @param  array<string, mixed>  $data  dossier_id, amount, tax_advance, price_escrow, fees, value_date, bank_reference, counterparty, escrow_beneficiary, escrow_beneficiary_iban
     * @return list<LedgerMovement>
     *
     * @throws NotaryException dossier_not_found, payment_split_mismatch, escrow_beneficiary_required
     */
    public function registerIncomingPayment(array $data, ?string $userId): array
    {
        $dossier = DeedDossier::query()->find($data['dossier_id']) ?? throw NotaryException::because('dossier_not_found', [], 404);
        $total = $this->cents($data['amount']);
        $parts = [
            LedgerBucket::TAX_ADVANCE->value => $this->cents($data['tax_advance'] ?? 0),
            LedgerBucket::PRICE_ESCROW->value => $this->cents($data['price_escrow'] ?? 0),
            LedgerBucket::FEES->value => $this->cents($data['fees'] ?? 0),
        ];

        if ($total <= 0 || array_sum($parts) !== $total || min($parts) < 0) {
            throw NotaryException::because('payment_split_mismatch', ['amount' => $this->decimal($total), 'split' => $this->decimal(array_sum($parts))]);
        }

        if ($parts[LedgerBucket::PRICE_ESCROW->value] > 0 && empty($data['escrow_beneficiary'])) {
            throw NotaryException::because('escrow_beneficiary_required');
        }

        return DB::transaction(function () use ($dossier, $data, $parts, $userId): array {
            $group = (string) Str::uuid7();
            $dedicated = $dossier->jurisdiction === Jurisdiction::CH ? LedgerAccount::KLIENTENGELD : LedgerAccount::DEDICATED_L147;
            $movements = [];

            foreach ($parts as $bucket => $cents) {
                if ($cents === 0) {
                    continue;
                }

                $escrowId = null;

                if ($bucket === LedgerBucket::PRICE_ESCROW->value) {
                    $verified = MuiSubmission::query()->where('dossier_id', $dossier->id)->where('status', MuiStatus::TRANSCRIBED_CLEAN->value)->exists();
                    $escrowId = (string) EscrowDeposit::query()->create([
                        'tenant_id' => (string) $this->tenantContext->getTenantId(),
                        'dossier_id' => (string) $dossier->id,
                        'amount' => $this->decimal($cents),
                        'beneficiary' => (string) $data['escrow_beneficiary'],
                        'beneficiary_iban' => $data['escrow_beneficiary_iban'] ?? null,
                        'status' => ($verified ? EscrowStatus::RELEASE_AUTHORIZED : EscrowStatus::HELD)->value,
                        'clean_transcription_verified_at' => $verified ? now() : null,
                    ])->id;
                }

                $movements[] = $this->record($dossier, [
                    'movement_type' => LedgerMovementType::CLIENT_DEPOSIT,
                    'bucket' => LedgerBucket::from($bucket),
                    'account' => $bucket === LedgerBucket::FEES->value ? LedgerAccount::ORDINARY : $dedicated,
                    'direction' => LedgerDirection::IN,
                    'cents' => $cents,
                    'value_date' => $data['value_date'],
                    'bank_reference' => $data['bank_reference'] ?? null,
                    'counterparty' => $data['counterparty'] ?? null,
                    'escrow_deposit_id' => $escrowId,
                    'payment_group' => $group,
                ], $userId);
            }

            return $movements;
        });
    }

    /**
     * Matches the electronic F24 / MUI debit of the Revenue Agency (addebito telematico) against the tax advances held for the dossier.
     *
     * @param  array<string, mixed>  $data  dossier_id, mui_submission_id, amount, value_date, bank_reference
     *
     * @throws NotaryException dossier_not_found, mui_not_found, insufficient_tax_balance, mui_debit_exceeds_liquidation
     */
    public function matchMuiDebit(array $data, ?string $userId): LedgerMovement
    {
        return DB::transaction(function () use ($data, $userId): LedgerMovement {
            $dossier = DeedDossier::query()->whereKey($data['dossier_id'])->lockForUpdate()->first() ?? throw NotaryException::because('dossier_not_found', [], 404);
            $submission = MuiSubmission::query()->where('dossier_id', $dossier->id)->find($data['mui_submission_id']) ?? throw NotaryException::because('mui_not_found', [], 404);
            $cents = $this->cents($data['amount']);
            $balances = $this->balancesOf((string) $dossier->id);

            if ($cents <= 0 || $cents > $balances['tax_held']) {
                throw NotaryException::because('insufficient_tax_balance', ['held' => $this->decimal($balances['tax_held'])]);
            }

            if ($this->cents($submission->total_taxes) < $balances['tax_debited'] + $cents) {
                throw NotaryException::because('mui_debit_exceeds_liquidation', ['due' => (string) $submission->total_taxes]);
            }

            return $this->record($dossier, [
                'movement_type' => LedgerMovementType::MUI_DEBIT,
                'bucket' => LedgerBucket::TAX_ADVANCE,
                'account' => $dossier->jurisdiction === Jurisdiction::CH ? LedgerAccount::KLIENTENGELD : LedgerAccount::DEDICATED_L147,
                'direction' => LedgerDirection::OUT,
                'cents' => $cents,
                'value_date' => $data['value_date'],
                'bank_reference' => $data['bank_reference'] ?? null,
                'counterparty' => $dossier->jurisdiction === Jurisdiction::CH ? 'Cantonal tax authority' : 'Agenzia delle Entrate',
                'mui_submission_id' => (string) $submission->id,
            ], $userId);
        });
    }

    /**
     * Releases a price deposit to the seller (svincolo). Blocked until the MUI of the dossier is `transcribed_clean`, that is until the transcription is
     * verified free of prejudicial formalities.
     *
     * @param  array<string, mixed>  $data  value_date, bank_reference
     *
     * @throws NotaryException escrow_not_found, escrow_already_released, escrow_release_blocked, insufficient_escrow_balance
     */
    public function releaseEscrow(string $depositId, array $data, ?string $userId): EscrowDeposit
    {
        return DB::transaction(function () use ($depositId, $data, $userId): EscrowDeposit {
            $deposit = EscrowDeposit::query()->whereKey($depositId)->lockForUpdate()->first() ?? throw NotaryException::because('escrow_not_found', [], 404);

            if ($deposit->status === EscrowStatus::RELEASED) {
                throw NotaryException::because('escrow_already_released');
            }

            $clean = MuiSubmission::query()
                ->where('dossier_id', $deposit->dossier_id)
                ->where('status', MuiStatus::TRANSCRIBED_CLEAN->value)
                ->where('transcription_clean', true)
                ->exists();

            if (! $clean || $deposit->clean_transcription_verified_at === null) {
                throw NotaryException::because('escrow_release_blocked');
            }

            $dossier = DeedDossier::query()->whereKey($deposit->dossier_id)->lockForUpdate()->firstOrFail();
            $cents = $this->cents($deposit->amount);

            if ($this->balancesOf((string) $dossier->id)['escrow_held'] < $cents) {
                throw NotaryException::because('insufficient_escrow_balance');
            }

            $this->record($dossier, [
                'movement_type' => LedgerMovementType::ESCROW_RELEASE,
                'bucket' => LedgerBucket::PRICE_ESCROW,
                'account' => $dossier->jurisdiction === Jurisdiction::CH ? LedgerAccount::KLIENTENGELD : LedgerAccount::DEDICATED_L147,
                'direction' => LedgerDirection::OUT,
                'cents' => $cents,
                'value_date' => $data['value_date'],
                'bank_reference' => $data['bank_reference'] ?? null,
                'counterparty' => $deposit->beneficiary,
                'escrow_deposit_id' => (string) $deposit->id,
            ], $userId);

            $deposit->update(['status' => EscrowStatus::RELEASED->value, 'released_at' => now(), 'released_by' => $userId]);

            return $deposit->refresh();
        });
    }

    /**
     * Interest accrued on the dedicated account for a dossier (kept until it is remitted to the State).
     *
     * @param  array<string, mixed>  $data  dossier_id, amount, value_date, escrow_deposit_id, notes
     *
     * @throws NotaryException dossier_not_found, invalid_amount
     */
    public function accrueInterest(array $data, ?string $userId): LedgerMovement
    {
        $dossier = DeedDossier::query()->find($data['dossier_id']) ?? throw NotaryException::because('dossier_not_found', [], 404);
        $cents = $this->cents($data['amount']);

        if ($cents <= 0) {
            throw NotaryException::because('invalid_amount');
        }

        return DB::transaction(function () use ($dossier, $data, $cents, $userId): LedgerMovement {
            if (! empty($data['escrow_deposit_id'])) {
                $deposit = EscrowDeposit::query()->where('dossier_id', $dossier->id)->find($data['escrow_deposit_id']) ?? throw NotaryException::because('escrow_not_found', [], 404);
                $deposit->update(['interest_accrued' => $this->decimal($this->cents($deposit->interest_accrued) + $cents)]);
            }

            return $this->record($dossier, [
                'movement_type' => LedgerMovementType::INTEREST_ACCRUAL,
                'bucket' => LedgerBucket::INTEREST,
                'account' => $dossier->jurisdiction === Jurisdiction::CH ? LedgerAccount::KLIENTENGELD : LedgerAccount::DEDICATED_L147,
                'direction' => LedgerDirection::IN,
                'cents' => $cents,
                'value_date' => $data['value_date'],
                'escrow_deposit_id' => $data['escrow_deposit_id'] ?? null,
                'notes' => $data['notes'] ?? null,
            ], $userId);
        });
    }

    /**
     * Remittance of the interest accrued on a dossier to the State (Fondo PMI).
     *
     * @param  array<string, mixed>  $data  dossier_id, amount, value_date, bank_reference
     *
     * @throws NotaryException dossier_not_found, insufficient_interest_balance
     */
    public function remitInterest(array $data, ?string $userId): LedgerMovement
    {
        return DB::transaction(function () use ($data, $userId): LedgerMovement {
            $dossier = DeedDossier::query()->whereKey($data['dossier_id'])->lockForUpdate()->first() ?? throw NotaryException::because('dossier_not_found', [], 404);
            $cents = $this->cents($data['amount']);
            $held = $this->balancesOf((string) $dossier->id)['interest_held'];

            if ($cents <= 0 || $cents > $held) {
                throw NotaryException::because('insufficient_interest_balance', ['held' => $this->decimal($held)]);
            }

            return $this->record($dossier, [
                'movement_type' => LedgerMovementType::INTEREST_REMITTANCE,
                'bucket' => LedgerBucket::INTEREST,
                'account' => $dossier->jurisdiction === Jurisdiction::CH ? LedgerAccount::KLIENTENGELD : LedgerAccount::DEDICATED_L147,
                'direction' => LedgerDirection::OUT,
                'cents' => $cents,
                'value_date' => $data['value_date'],
                'bank_reference' => $data['bank_reference'] ?? null,
                'counterparty' => (string) config('notary_vertical.ledger.interest_remittance_fund'),
            ], $userId);
        });
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, LedgerMovement>
     */
    public function movements(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = LedgerMovement::query()->orderByDesc('value_date')->orderByDesc('created_at');

        foreach (['dossier_id', 'bucket', 'movement_type', 'account'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        return $query->paginate($perPage);
    }

    /**
     * Price escrow deposits of the practice, the ones still to be released first.
     *
     * @return Collection<int, EscrowDeposit>
     */
    public function escrows(?string $status): Collection
    {
        $query = EscrowDeposit::query()->orderByRaw("CASE status WHEN 'released' THEN 1 ELSE 0 END")->orderByDesc('created_at');

        if ($status !== null && EscrowStatus::tryFrom($status) !== null) {
            $query->where('status', $status);
        }

        return $query->get();
    }

    /** Money held on the dedicated account(s) of the practice (tax advances, price escrow and interest), in cents. */
    public function heldBalanceCents(): int
    {
        $total = 0;

        foreach ($this->flows(null) as $byBucket) {
            foreach (self::HELD_BUCKETS as $bucket) {
                $total += ($byBucket[$bucket->value]['in'] ?? 0) - ($byBucket[$bucket->value]['out'] ?? 0);
            }
        }

        return $total;
    }

    /**
     * Statement of reconciliation (prospetto di quadratura): per dossier and per client the money received, spent and still held, the MUI amounts still
     * to be debited and the total of the dedicated account against the sum of the dossiers.
     *
     * @return array<string, mixed>
     */
    public function reconciliation(): array
    {
        $flows = $this->flows(null);
        $dossiers = DeedDossier::query()->whereIn('id', array_keys($flows))->get()->keyBy('id');
        $due = MuiSubmission::query()->get()->groupBy('dossier_id')->map(fn ($rows): int => $this->cents($rows->sortByDesc('created_at')->first()->total_taxes));
        $rows = [];
        $clients = [];
        $dedicatedCents = 0;

        foreach ($flows as $dossierId => $byBucket) {
            $balances = $this->balancesFromFlows($byBucket);
            $dossier = $dossiers->get($dossierId);
            $mui = (int) ($due->get($dossierId) ?? 0);
            $held = $balances['tax_held'] + $balances['escrow_held'] + $balances['interest_held'];
            $dedicatedCents += $held;
            $row = [
                'dossier_id' => (string) $dossierId,
                'dossier_code' => $dossier?->dossier_code,
                'client_contact_id' => $dossier?->client_contact_id,
                'tax_received' => $this->decimal($balances['tax_in']),
                'tax_debited' => $this->decimal($balances['tax_debited']),
                'tax_held' => $this->decimal($balances['tax_held']),
                'mui_due' => $this->decimal($mui),
                'mui_to_debit' => $this->decimal(max(0, $mui - $balances['tax_debited'])),
                'tax_shortfall' => $this->decimal(max(0, $mui - $balances['tax_debited'] - $balances['tax_held'])),
                'escrow_received' => $this->decimal($balances['escrow_in']),
                'escrow_released' => $this->decimal($balances['escrow_out']),
                'escrow_held' => $this->decimal($balances['escrow_held']),
                'interest_accrued' => $this->decimal($balances['interest_in']),
                'interest_remitted' => $this->decimal($balances['interest_out']),
                'interest_held' => $this->decimal($balances['interest_held']),
                'held_total' => $this->decimal($held),
                'balanced' => $balances['tax_held'] >= 0 && $balances['escrow_held'] >= 0 && $balances['interest_held'] >= 0,
            ];
            $rows[] = $row;
            $clientKey = (string) ($dossier->client_contact_id ?? '');
            $clients[$clientKey] ??= ['client_contact_id' => $dossier?->client_contact_id, 'held_cents' => 0, 'tax_held_cents' => 0, 'escrow_held_cents' => 0];
            $clients[$clientKey]['held_cents'] += $held;
            $clients[$clientKey]['tax_held_cents'] += $balances['tax_held'];
            $clients[$clientKey]['escrow_held_cents'] += $balances['escrow_held'];
        }

        $names = Contact::query()->whereIn('id', array_filter(array_keys($clients)))->get()->mapWithKeys(static fn (Contact $contact): array => [
            (string) $contact->id => (string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name)),
        ]);
        $ledgerCents = $this->ledgerBalanceCents();

        return [
            'dossiers' => $rows,
            'clients' => array_values(array_map(fn (array $client): array => [
                'client_contact_id' => $client['client_contact_id'],
                'client_name' => $names->get((string) $client['client_contact_id']),
                'held_total' => $this->decimal($client['held_cents']),
                'tax_held' => $this->decimal($client['tax_held_cents']),
                'escrow_held' => $this->decimal($client['escrow_held_cents']),
            ], $clients)),
            'totals' => [
                'dedicated_account_balance' => $this->decimal($ledgerCents),
                'sum_of_dossiers' => $this->decimal($dedicatedCents),
                'difference' => $this->decimal($ledgerCents - $dedicatedCents),
                'reconciled' => $ledgerCents === $dedicatedCents && collect($rows)->every(static fn (array $row): bool => $row['balanced']),
                'unreleased_escrows' => $this->unreleasedEscrowCount(),
            ],
        ];
    }

    public function unreleasedEscrowCount(): int
    {
        return EscrowDeposit::query()->whereIn('status', [EscrowStatus::HELD->value, EscrowStatus::RELEASE_AUTHORIZED->value])->count();
    }

    /**
     * Balances of one dossier in cents.
     *
     * @return array{tax_in: int, tax_debited: int, tax_held: int, escrow_in: int, escrow_out: int, escrow_held: int, interest_in: int, interest_out: int, interest_held: int}
     */
    public function balancesOf(string $dossierId): array
    {
        return $this->balancesFromFlows($this->flows($dossierId)[$dossierId] ?? []);
    }

    /**
     * @param  array<string, array{in?: int, out?: int}>  $byBucket
     * @return array{tax_in: int, tax_debited: int, tax_held: int, escrow_in: int, escrow_out: int, escrow_held: int, interest_in: int, interest_out: int, interest_held: int}
     */
    private function balancesFromFlows(array $byBucket): array
    {
        $get = static fn (LedgerBucket $bucket, string $direction): int => (int) ($byBucket[$bucket->value][$direction] ?? 0);

        return [
            'tax_in' => $get(LedgerBucket::TAX_ADVANCE, 'in'),
            'tax_debited' => $get(LedgerBucket::TAX_ADVANCE, 'out'),
            'tax_held' => $get(LedgerBucket::TAX_ADVANCE, 'in') - $get(LedgerBucket::TAX_ADVANCE, 'out'),
            'escrow_in' => $get(LedgerBucket::PRICE_ESCROW, 'in'),
            'escrow_out' => $get(LedgerBucket::PRICE_ESCROW, 'out'),
            'escrow_held' => $get(LedgerBucket::PRICE_ESCROW, 'in') - $get(LedgerBucket::PRICE_ESCROW, 'out'),
            'interest_in' => $get(LedgerBucket::INTEREST, 'in'),
            'interest_out' => $get(LedgerBucket::INTEREST, 'out'),
            'interest_held' => $get(LedgerBucket::INTEREST, 'in') - $get(LedgerBucket::INTEREST, 'out'),
        ];
    }

    /**
     * Sum of the movements in cents per dossier, bucket and direction (dedicated buckets only).
     *
     * @return array<string, array<string, array{in?: int, out?: int}>>
     */
    private function flows(?string $dossierId): array
    {
        $query = LedgerMovement::query()
            ->whereIn('bucket', array_map(static fn (LedgerBucket $bucket): string => $bucket->value, self::HELD_BUCKETS))
            ->selectRaw('dossier_id, bucket, direction, SUM(amount) as total')
            ->groupBy('dossier_id', 'bucket', 'direction');

        if ($dossierId !== null) {
            $query->where('dossier_id', $dossierId);
        }

        $flows = [];

        foreach ($query->get() as $row) {
            $flows[(string) $row->dossier_id][$row->bucket->value][$row->direction->value] = $this->cents($row->getAttributes()['total']);
        }

        return $flows;
    }

    /** Balance of the dedicated accounts computed from the raw movements (not from the per dossier buckets). */
    private function ledgerBalanceCents(): int
    {
        $balance = 0;

        foreach (LedgerMovement::query()->where('account', '!=', LedgerAccount::ORDINARY->value)->selectRaw('direction, SUM(amount) as total')->groupBy('direction')->get() as $row) {
            $cents = $this->cents($row->getAttributes()['total']);
            $balance += $row->direction === LedgerDirection::IN ? $cents : -$cents;
        }

        return $balance;
    }

    /**
     * @param  array{movement_type: LedgerMovementType, bucket: LedgerBucket, account: LedgerAccount, direction: LedgerDirection, cents: int, value_date: mixed, bank_reference?: string|null, counterparty?: string|null, mui_submission_id?: string|null, escrow_deposit_id?: string|null, payment_group?: string|null, notes?: string|null}  $movement
     */
    private function record(DeedDossier $dossier, array $movement, ?string $userId): LedgerMovement
    {
        return LedgerMovement::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'dossier_id' => (string) $dossier->id,
            'contact_id' => $dossier->client_contact_id,
            'movement_type' => $movement['movement_type']->value,
            'bucket' => $movement['bucket']->value,
            'account' => $movement['account']->value,
            'direction' => $movement['direction']->value,
            'amount' => $this->decimal($movement['cents']),
            'value_date' => $movement['value_date'],
            'bank_reference' => $movement['bank_reference'] ?? null,
            'counterparty' => $movement['counterparty'] ?? null,
            'mui_submission_id' => $movement['mui_submission_id'] ?? null,
            'escrow_deposit_id' => $movement['escrow_deposit_id'] ?? null,
            'payment_group' => $movement['payment_group'] ?? null,
            'notes' => $movement['notes'] ?? null,
            'created_by' => $userId,
        ]);
    }

    private function cents(float|int|string|null $amount): int
    {
        return (int) round((float) $amount * 100);
    }

    private function decimal(int $cents): string
    {
        return ($cents < 0 ? '-' : '').intdiv(abs($cents), 100).'.'.str_pad((string) (abs($cents) % 100), 2, '0', STR_PAD_LEFT);
    }
}
