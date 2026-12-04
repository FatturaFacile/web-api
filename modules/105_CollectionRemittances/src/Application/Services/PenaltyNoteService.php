<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Models\PenaltyDebitNote;

/**
 * The expense recovery debit notes of the unpaids: DRAFT when created by the return, ISSUED when sent to the customer, PAID when recovered.
 */
final class PenaltyNoteService
{
    /**
     * @throws CollectionException penalty_note_not_found
     */
    public function find(string $id): PenaltyDebitNote
    {
        return PenaltyDebitNote::query()->find($id) ?? throw CollectionException::because('penalty_note_not_found', [], 404);
    }

    /**
     * @throws CollectionException penalty_note_invalid_status
     */
    public function issue(string $id, ?string $userId): PenaltyDebitNote
    {
        $note = $this->find($id);

        if ($note->status !== 'DRAFT') {
            throw CollectionException::because('penalty_note_invalid_status', ['status' => $note->status]);
        }

        $note->fill(['status' => 'ISSUED', 'issue_date' => now()->toDateString(), 'updated_by' => $userId])->save();

        return $note->refresh();
    }

    /**
     * @throws CollectionException penalty_note_invalid_status
     */
    public function markPaid(string $id, ?string $userId): PenaltyDebitNote
    {
        $note = $this->find($id);

        if ($note->status !== 'ISSUED') {
            throw CollectionException::because('penalty_note_invalid_status', ['status' => $note->status]);
        }

        $note->fill(['status' => 'PAID', 'updated_by' => $userId])->save();

        return $note->refresh();
    }
}
