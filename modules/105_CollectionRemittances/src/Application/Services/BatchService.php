<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\CollectionRemittances\Domain\Enums\BatchStatus;
use Modules\CollectionRemittances\Domain\Enums\ItemStatus;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;

/**
 * Lifecycle steps of a batch outside the generation: the submission to the bank and the recall of one receivable before maturity.
 */
final class BatchService
{
    public function __construct(
        private readonly CollectionLedgerPoster $poster,
        private readonly CreditLineService $creditLines,
        private readonly RemittanceFileStore $store,
    ) {}

    /**
     * @throws CollectionException batch_not_found
     */
    public function find(string $id): CollectionRemittanceBatch
    {
        return CollectionRemittanceBatch::query()->with(['bankAccount', 'creditLine'])->find($id) ?? throw CollectionException::because('batch_not_found', [], 404);
    }

    /**
     * The file has been sent to the bank: the batch is SUBMITTED_TO_BANK and its receivables PRESENTED.
     *
     * @throws CollectionException batch_not_submittable
     */
    public function submit(string $id, ?string $userId): CollectionRemittanceBatch
    {
        $batch = $this->find($id);

        if ($batch->status !== BatchStatus::FILE_GENERATED) {
            throw CollectionException::because('batch_not_submittable', ['status' => $batch->status->value]);
        }

        DB::transaction(function () use ($batch, $userId): void {
            $batch->items()->where('status', ItemStatus::PENDING->value)->update(['status' => ItemStatus::PRESENTED->value]);
            $batch->fill(['status' => BatchStatus::SUBMITTED_TO_BANK, 'updated_by' => $userId])->save();
        });

        return $batch->refresh();
    }

    /**
     * Recall of a receivable (richiamo effetto) before the bank collects it: the books and the credit line go back as for an unpaid, without bank charges
     * and without a mark on the customer. Not possible without recourse (pro soluto).
     *
     * @throws CollectionException item_not_found, item_not_recallable, pro_soluto_no_recourse
     */
    public function recallItem(string $itemId, ?string $userId): CollectionRemittanceItem
    {
        $item = CollectionRemittanceItem::query()->find($itemId) ?? throw CollectionException::because('item_not_found', [], 404);

        if (! $item->status->isActive()) {
            throw CollectionException::because('item_not_recallable', ['status' => $item->status->value]);
        }

        $batch = $item->batch()->firstOrFail();

        DB::transaction(function () use ($item, $batch, $userId): void {
            $this->poster->postUnpaid($batch, $item, '0.00', now()->toDateString(), $userId);
            $item->status = ItemStatus::RECALLED;
            $item->save();

            if ($batch->bank_credit_line_id !== null && Calc::compare((string) $item->advance_amount, '0.00') > 0) {
                $this->creditLines->release((string) $batch->bank_credit_line_id, (string) $item->advance_amount);
            }

            $open = $batch->items()->whereIn('status', [ItemStatus::PENDING->value, ItemStatus::PRESENTED->value])->exists();

            if (! $open) {
                $returned = $batch->items()->whereIn('status', [ItemStatus::UNPAID_RETURNED->value, ItemStatus::RECALLED->value])->exists();
                $batch->status = $returned ? BatchStatus::CLOSED_WITH_UNPAIDS : BatchStatus::SETTLED;
                $batch->save();
            }
        });

        return $item->refresh();
    }

    /**
     * Content of a stored file of the batch: `main`, `assifact`, `fatturapa_cession` or `cession_bordereau`.
     *
     * @return array{name: string, content: string, mime: string}
     */
    public function file(string $id, string $kind): array
    {
        $batch = $this->find($id);
        $path = match ($kind) {
            'main' => $batch->generated_file_path,
            'assifact' => $batch->assifact_xml_file_path,
            'fatturapa_cession' => $batch->fatturapa_cession_xml_path,
            'cession_bordereau' => $batch->cession_bordereau_path,
            default => throw CollectionException::because('file_not_found', [], 404),
        };
        $name = $kind === 'main' ? (string) $batch->generated_file_name : basename((string) $path);

        return ['name' => $name, 'content' => $this->store->read($path), 'mime' => str_ends_with($name, '.xml') ? 'application/xml' : 'text/plain'];
    }
}
