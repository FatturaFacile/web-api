<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Services;

use Illuminate\Support\Collection;
use Modules\DigitalPreservation\Domain\Exceptions\PreservationException;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatchItem;

/**
 * Per-document Merkle inclusion proof (audit path): lets a third party verify with the document hash and a few sibling
 * hashes that the document belongs to a sealed batch, without access to the other documents.
 */
final readonly class MerkleInclusionProofService
{
    public function __construct(private MerkleTreeHasher $merkle) {}

    /**
     * @return array{algorithm: string, batch_number: string, item_id: string, document_uuid: string, sequence: int, leaf_index: int, leaf_count: int, leaf_sha256: string, root_sha256: string, proof: list<array{position: 'left'|'right', hash: string}>, verified: bool}
     *
     * @throws PreservationException when the batch is not sealed
     */
    public function forItem(PreservationBatchItem $item): array
    {
        $batch = PreservationBatch::findOrFail($item->preservation_batch_id);

        return $this->forItemOfBatch($batch, $item, $batch->items()->get());
    }

    /**
     * @param  Collection<int, PreservationBatchItem>  $batchItems  all items of the batch, in sequence order
     * @return array{algorithm: string, batch_number: string, item_id: string, document_uuid: string, sequence: int, leaf_index: int, leaf_count: int, leaf_sha256: string, root_sha256: string, proof: list<array{position: 'left'|'right', hash: string}>, verified: bool}
     *
     * @throws PreservationException when the batch is not sealed
     */
    public function forItemOfBatch(PreservationBatch $batch, PreservationBatchItem $item, Collection $batchItems): array
    {
        if (! $batch->status->isFrozen() || $batch->merkle_root_sha256 === null) {
            throw new PreservationException('A Merkle inclusion proof exists only for a sealed batch.');
        }

        $leaves = array_values($batchItems->pluck('sha256_hash')->all());
        $index = $batchItems->values()->search(static fn (PreservationBatchItem $candidate): bool => $candidate->id === $item->id);

        if ($index === false) {
            throw new PreservationException('The document does not belong to this batch.');
        }

        $proof = $this->merkle->proof($leaves, (int) $index);

        return [
            'algorithm' => 'SHA-256', 'batch_number' => $batch->batch_number, 'item_id' => $item->id, 'document_uuid' => $item->document_uuid,
            'sequence' => $item->sequence, 'leaf_index' => (int) $index, 'leaf_count' => count($leaves), 'leaf_sha256' => $item->sha256_hash,
            'root_sha256' => $batch->merkle_root_sha256, 'proof' => $proof,
            'verified' => $this->merkle->verifyProof($item->sha256_hash, $proof, $batch->merkle_root_sha256),
        ];
    }
}
