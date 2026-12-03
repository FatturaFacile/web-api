<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\DigitalPreservation\Application\Commands\CreatePreservationBatchCommand;
use Modules\DigitalPreservation\Application\Handlers\CreatePreservationBatchHandler;
use Modules\DigitalPreservation\Domain\Enums\BatchStatus;
use Modules\DigitalPreservation\Domain\Enums\DocumentCategory;
use Modules\DigitalPreservation\Domain\Exceptions\PreservationException;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatchItem;

/**
 * Hand-over of the cryptographic bundle of a certified message to the digital preservation (Mod 025): on demand (one envelope into a draft batch of the
 * `certified_mail` category) or automatically (the mailbox archives to the conservator through the scheduled batches). The state of the message follows
 * its batch: `batched` while the batch is open or sealed, `preserved` once it was dispatched to the conservator, with the receipt hash of the bundle.
 */
final class PreservationService
{
    public function __construct(private readonly CreatePreservationBatchHandler $batches, private readonly CertifiedMailPreservationSource $source) {}

    /**
     * @throws CertifiedMailException when the message is already preserved or the bundle cannot be batched
     */
    public function preserve(string $messageId): CertifiedMessage
    {
        $message = CertifiedMessage::query()->find($messageId) ?? throw CertifiedMailException::notFound('message_not_found');

        if (in_array($message->preservation_state, [PreservationState::Batched, PreservationState::Preserved], true)) {
            throw CertifiedMailException::invalid('already_preserved');
        }

        $message->forceFill(['preservation_state' => PreservationState::Pending])->save();
        $date = $message->received_at ?? $message->created_at;

        try {
            $this->batches->handle(new CreatePreservationBatchCommand(DocumentCategory::CertifiedMail, $date, $date, null, [(string) $message->getKey()]));
        } catch (PreservationException) {
            $message->forceFill(['preservation_state' => PreservationState::None])->save();

            throw CertifiedMailException::invalid('preservation_failed');
        }

        $this->syncStates();

        return $message->refresh();
    }

    /**
     * Aligns the preservation state of the messages with the batches that took them: batch id, state and the hash of the bundle.
     *
     * @return int number of messages updated
     */
    public function syncStates(): int
    {
        $items = PreservationBatchItem::query()->where('preservable_type', 'certified_message')->get(['preservable_id', 'preservation_batch_id'])->unique('preservable_id');
        $updated = 0;

        foreach ($items as $item) {
            $message = CertifiedMessage::query()->find($item->preservable_id);
            $batch = PreservationBatch::query()->find($item->preservation_batch_id);

            if ($message === null || $batch === null) {
                continue;
            }

            $state = in_array($batch->status, [BatchStatus::Dispatched, BatchStatus::Confirmed], true) ? PreservationState::Preserved : PreservationState::Batched;

            if ($message->preservation_state === $state && $message->preservation_batch_id === (string) $batch->getKey()) {
                continue;
            }

            $message->loadMissing('receipts');
            $message->forceFill([
                'preservation_state' => $state,
                'preservation_batch_id' => (string) $batch->getKey(),
                'preserved_at' => $state === PreservationState::Preserved ? ($batch->dispatched_at ?? now()) : null,
                'preservation_hash' => $this->source->bundleHash($message),
            ])->save();
            $updated++;
        }

        return $updated;
    }
}
