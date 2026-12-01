<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Invoicing\Models\ReceivableAllocation;
use Modules\Invoicing\Models\ReceivableItem;
use Modules\Invoicing\Services\Receivables\ReceivableReconciliationService;
use Modules\Treasury\Models\BankAccount;
use Modules\Treasury\Models\SddCollectionBatch;
use Modules\Treasury\Models\SddCollectionItem;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Services\TreasuryLedgerAccounts;
use Modules\Treasury\Services\TreasuryLedgerPoster;

/**
 * SEPA Direct Debit collection batches: open customer receivables under active mandates, one scheme and one collection
 * date per batch. `draft` -> `exported` (pain.008 file validated against the schema; the mandates move from FRST to RCUR)
 * -> `submitted` -> `settled` (collections booked, receivables settled) | `partially_returned` / `returned` (R-transactions).
 */
final readonly class SddCollectionBatchService
{
    public const string SOURCE_COLLECTION = 'sdd_collection_item';

    private const string CREDITOR_ID_PATTERN = '/^[A-Z]{2}\d{2}[A-Z0-9]{3}[A-Za-z0-9]{1,28}$/';

    public function __construct(
        private SddPreNotificationService $notifications,
        private SddSequenceResolver $sequences,
        private SddMandateService $mandates,
        private Pain008XmlBuilder $builder,
        private Pain008SchemaValidator $schema,
        private TreasuryLedgerAccounts $accounts,
        private TreasuryLedgerPoster $poster,
        private ReceivableReconciliationService $receivables,
        private TenantContext $tenantContext,
    ) {}

    /**
     * @return Collection<int, SddCollectionBatch>
     */
    public function list(?string $status = null): Collection
    {
        return SddCollectionBatch::query()->when($status, fn ($query, string $value) => $query->where('status', $value))->latest('collection_date')->latest('created_at')->get();
    }

    /**
     * Creates a draft batch from open receivables.
     *
     * @param  array{bank_account_id: string, scheme: string, collection_date: string, receivable_item_ids: list<string>, creditor_identifier?: string|null, cbi_cuc?: string|null, waive_prenotification?: bool}  $data
     *
     * @throws ValidationException when a receivable cannot be collected or the collection date is not valid
     */
    public function create(array $data, ?string $userId, ?CarbonImmutable $today = null): SddCollectionBatch
    {
        $today ??= CarbonImmutable::today();
        $date = CarbonImmutable::parse($data['collection_date'])->startOfDay();
        $tenantId = (string) $this->tenantContext->getTenantId();
        $account = BankAccount::query()->whereKey($data['bank_account_id'])->where('is_active', true)->firstOrFail();
        $creditorId = strtoupper(trim((string) ($data['creditor_identifier'] ?? TreasuryLedgerAccounts::preference($tenantId, 'banking', 'sdd', 'creditor_identifier') ?? '')));
        $waived = (bool) ($data['waive_prenotification'] ?? false);

        $this->assertDate($date, $today);

        if (preg_match(self::CREDITOR_ID_PATTERN, $creditorId) !== 1) {
            throw ValidationException::withMessages(['creditor_identifier' => __('treasury_sdd.errors.creditor_id_invalid')]);
        }

        $rows = collect($this->notifications->candidates($date, $data['scheme']))->keyBy(static fn (array $row): string => (string) $row['receivable']->id);
        $problems = [];
        $selected = [];

        foreach (array_values(array_unique($data['receivable_item_ids'])) as $index => $id) {
            $row = $rows->get($id);

            if ($row === null) {
                $problems["receivable_item_ids.{$index}"][] = __('treasury_sdd.errors.receivable_not_collectable');

                continue;
            }

            if (! $waived && ! $row['notice_valid']) {
                $problems["receivable_item_ids.{$index}"][] = __('treasury_sdd.errors.prenotification_missing', ['document' => (string) $row['receivable']->document_number]);

                continue;
            }

            $selected[] = $row;
        }

        if ($problems !== []) {
            throw ValidationException::withMessages($problems);
        }

        if ($selected === []) {
            throw ValidationException::withMessages(['receivable_item_ids' => __('treasury_sdd.errors.empty_batch')]);
        }

        return DB::transaction(function () use ($data, $userId, $date, $tenantId, $account, $creditorId, $waived, $selected): SddCollectionBatch {
            $total = '0.00';

            foreach ($selected as $row) {
                $total = bcadd($total, $row['amount'], 2);
            }

            $batch = SddCollectionBatch::create([
                'tenant_id' => $tenantId,
                'bank_account_id' => $account->id,
                'batch_reference' => 'SDD-'.$date->format('Ymd').'-'.strtoupper(Str::random(6)),
                'scheme' => $data['scheme'],
                'collection_date' => $date->toDateString(),
                'creditor_identifier' => $creditorId,
                'cbi_cuc' => isset($data['cbi_cuc']) ? strtoupper((string) $data['cbi_cuc']) : null,
                'status' => SddCollectionBatch::DRAFT,
                'currency' => 'EUR',
                'items_count' => count($selected),
                'total_amount' => $total,
                'prenotification_waived' => $waived,
                'created_by' => $userId,
            ]);

            foreach ($selected as $row) {
                /** @var SddMandate $mandate */
                $mandate = $row['mandate'];
                /** @var ReceivableItem $receivable */
                $receivable = $row['receivable'];
                SddCollectionItem::create([
                    'tenant_id' => $tenantId,
                    'sdd_collection_batch_id' => $batch->id,
                    'mandate_id' => $mandate->id,
                    'receivable_item_id' => $receivable->id,
                    'prenotification_id' => $row['notification']?->id,
                    'amount' => $row['amount'],
                    'sequence_type' => $this->sequences->resolve($mandate),
                    'end_to_end_id' => 'E2E'.strtoupper(Str::random(20)),
                    'remittance_info' => mb_substr(trim(__('treasury_sdd.remittance', ['document' => (string) $receivable->document_number])), 0, 140),
                    'status' => SddCollectionItem::PENDING,
                ]);
            }

            return $batch->load('items');
        });
    }

    /**
     * Builds and stores the pain.008 file. Each mandate is read again: the sequence type is the one of the moment of the
     * export, so a mandate used by an earlier file is `RCUR` here, and a mandate revoked since the batch was prepared is
     * refused.
     *
     * @throws ValidationException when a mandate is no longer collectable, a notice is missing or the file is not valid
     */
    public function export(SddCollectionBatch $batch, ?CarbonImmutable $now = null): SddCollectionBatch
    {
        $now ??= CarbonImmutable::now();

        return DB::transaction(function () use ($batch, $now): SddCollectionBatch {
            $batch = SddCollectionBatch::query()->lockForUpdate()->findOrFail($batch->id);

            if ($batch->status === SddCollectionBatch::EXPORTED) {
                return $batch->load('items');
            }

            if ($batch->status !== SddCollectionBatch::DRAFT) {
                throw ValidationException::withMessages(['status' => __('treasury_sdd.errors.batch_not_draft')]);
            }

            $date = $batch->collection_date->toImmutable();
            $this->assertDate($date, $now->startOfDay());
            $account = BankAccount::query()->findOrFail($batch->bank_account_id);
            $items = $batch->items()->get();
            $mandates = SddMandate::query()->whereIn('id', $items->pluck('mandate_id'))->lockForUpdate()->get()->keyBy('id');
            $transactions = [];
            $problems = [];

            foreach ($items as $item) {
                $mandate = $mandates->get($item->mandate_id);
                $receivable = ReceivableItem::query()->find($item->receivable_item_id);

                if ($mandate === null || ! $mandate->isCollectable($date) || $receivable === null) {
                    $problems['items'][] = __('treasury_sdd.errors.mandate_not_collectable', ['reference' => (string) $mandate?->mandate_reference]);

                    continue;
                }

                if (! $batch->prenotification_waived && $this->notifications->validNotice($mandate, $receivable, $date) === null) {
                    $problems['items'][] = __('treasury_sdd.errors.prenotification_missing', ['document' => (string) $receivable->document_number]);

                    continue;
                }

                $sequence = $this->sequences->resolve($mandate);
                $item->update(['sequence_type' => $sequence]);
                $transactions[] = new Pain008Transaction(
                    endToEndId: (string) $item->end_to_end_id,
                    amount: (string) $item->amount,
                    sequenceType: $sequence,
                    mandateId: (string) $mandate->mandate_reference,
                    signatureDate: $mandate->signature_date->toDateString(),
                    debtorName: (string) $mandate->debtor_name,
                    debtorIban: (string) $mandate->debtor_iban,
                    debtorBic: $mandate->debtor_bic,
                    remittanceInfo: $item->remittance_info,
                    amendment: $mandate->previous_mandate_reference !== null || $mandate->previous_debtor_iban !== null
                        ? ['original_mandate_id' => $mandate->previous_mandate_reference, 'original_debtor_iban' => $mandate->previous_debtor_iban]
                        : null,
                );
            }

            if ($problems !== []) {
                throw ValidationException::withMessages($problems);
            }

            $messageId = 'MSG'.$now->format('YmdHis').strtoupper(Str::random(8));
            $xml = $this->builder->build(new Pain008Message(
                messageId: $messageId,
                createdAt: $now,
                scheme: (string) $batch->scheme,
                collectionDate: $date,
                creditorName: (string) Tenant::query()->whereKey($batch->tenant_id)->value('legal_name'),
                creditorIban: (string) $account->iban,
                creditorIdentifier: (string) $batch->creditor_identifier,
                transactions: $transactions,
                currency: (string) $batch->currency,
                creditorBic: $account->bic_swift !== null ? (string) $account->bic_swift : null,
                cuc: $batch->cbi_cuc,
            ));
            $this->schema->validate($xml);

            foreach ($mandates as $mandate) {
                $sequence = data_get($items->firstWhere('mandate_id', $mandate->id), 'sequence_type', SddSequenceResolver::RECURRENT);
                $this->sequences->markSubmitted($mandate, $date, (string) $sequence, $this->mandates);
            }

            $batch->update([
                'status' => SddCollectionBatch::EXPORTED,
                'message_id' => $messageId,
                'xml_content' => $xml,
                'xml_sha256' => hash('sha256', $xml),
                'exported_at' => $now,
            ]);

            return $batch->refresh()->load('items');
        });
    }

    /**
     * The collection date must be a TARGET business day at least one business day after today (the minimum presentation
     * time of the Core and B2B schemes since the abolition of the D-5 rule).
     *
     * @throws ValidationException
     */
    private function assertDate(CarbonImmutable $date, CarbonImmutable $today): void
    {
        if (! SddCollectionDates::isBusinessDay($date)) {
            throw ValidationException::withMessages(['collection_date' => __('treasury_sdd.errors.collection_date_not_business_day')]);
        }

        if ($date->lessThan(SddCollectionDates::addBusinessDays($today, 1))) {
            throw ValidationException::withMessages(['collection_date' => __('treasury_sdd.errors.collection_date_too_soon')]);
        }
    }

    /**
     * @throws ValidationException when the batch has not been exported
     */
    public function submit(SddCollectionBatch $batch, ?CarbonImmutable $now = null): SddCollectionBatch
    {
        if ($batch->status !== SddCollectionBatch::EXPORTED) {
            throw ValidationException::withMessages(['status' => __('treasury_sdd.errors.batch_not_exported')]);
        }

        $batch->update(['status' => SddCollectionBatch::SUBMITTED, 'submitted_at' => $now ?? CarbonImmutable::now()]);

        return $batch->refresh();
    }

    /**
     * Cancels a batch that was not sent: the mandates return to the state they had before the export.
     *
     * @throws ValidationException when the batch was already sent to the bank
     */
    public function cancel(SddCollectionBatch $batch): SddCollectionBatch
    {
        if (! in_array($batch->status, [SddCollectionBatch::DRAFT, SddCollectionBatch::EXPORTED], true)) {
            throw ValidationException::withMessages(['status' => __('treasury_sdd.errors.batch_sent')]);
        }

        return DB::transaction(function () use ($batch): SddCollectionBatch {
            $batch = SddCollectionBatch::query()->lockForUpdate()->findOrFail($batch->id);

            if ($batch->status === SddCollectionBatch::EXPORTED) {
                $items = $batch->items()->get();

                foreach ($items->groupBy('mandate_id') as $mandateId => $group) {
                    $mandate = SddMandate::query()->find($mandateId);

                    if ($mandate !== null) {
                        $this->sequences->markCancelled($mandate, (string) $group->first()->sequence_type);
                    }
                }
            }

            $batch->update(['status' => SddCollectionBatch::CANCELLED]);
            $batch->items()->update(['status' => SddCollectionItem::RETURNED, 'return_reason_code' => 'CANC']);

            return $batch->refresh();
        });
    }

    /**
     * Books the collection when the bank has credited the batch: debit of the bank account against the customers, and
     * the payment applied to every receivable still pending. Repeating the call books nothing twice.
     *
     * @throws ValidationException when the batch was not submitted or the ledger refuses the posting
     */
    public function settle(SddCollectionBatch $batch, ?string $date, ?string $userId): SddCollectionBatch
    {
        return DB::transaction(function () use ($batch, $date, $userId): SddCollectionBatch {
            $batch = SddCollectionBatch::query()->lockForUpdate()->findOrFail($batch->id);

            if ($batch->status === SddCollectionBatch::SETTLED) {
                return $batch->load('items');
            }

            if ($batch->status !== SddCollectionBatch::SUBMITTED) {
                throw ValidationException::withMessages(['status' => __('treasury_sdd.errors.batch_not_submitted')]);
            }

            $tenantId = (string) $batch->tenant_id;
            $valueDate = $date ?? $batch->collection_date->toDateString();
            $bank = $this->accounts->bank(BankAccount::query()->findOrFail($batch->bank_account_id), 'bank_account_id');
            $customers = $this->accounts->configured($tenantId, 'sdd_receivables_account_code', 'bank_account_id');

            foreach ($batch->items()->where('status', SddCollectionItem::PENDING)->get() as $item) {
                $description = __('treasury_sdd.posting.collection', ['batch' => $batch->batch_reference, 'reference' => (string) $item->end_to_end_id]);
                $this->poster->post($tenantId, self::SOURCE_COLLECTION, (string) $item->id, $valueDate, (string) $batch->batch_reference, $description, [
                    ['account' => $bank, 'debit' => (string) $item->amount, 'credit' => '0.00', 'description' => $description],
                    ['account' => $customers, 'debit' => '0.00', 'credit' => (string) $item->amount, 'description' => $description],
                ], false, $userId);
                $this->receivables->allocate((string) $item->receivable_item_id, ReceivableAllocation::TypePayment, (string) $item->amount, $valueDate, null, (string) $item->end_to_end_id, $description, $userId);
                $item->update(['status' => SddCollectionItem::COLLECTED]);
            }

            $batch->update(['status' => SddCollectionBatch::SETTLED]);

            return $batch->refresh()->load('items');
        });
    }
}
