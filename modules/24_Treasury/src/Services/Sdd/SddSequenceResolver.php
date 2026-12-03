<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use Carbon\CarbonImmutable;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Models\SddMandateEvent;

/**
 * The sequence type (`SeqTp`) of the next collection of a mandate: `OOFF` for a one-off mandate, `FNAL` when the
 * mandate is marked as final, `FRST` until a collection has been submitted under it and `RCUR` afterwards. The mandate
 * moves from `FRST` to `RCUR` on its own the moment a collection file that carries it is exported.
 */
final class SddSequenceResolver
{
    public const string FIRST = 'FRST';

    public const string RECURRENT = 'RCUR';

    public const string FINAL = 'FNAL';

    public const string ONE_OFF = 'OOFF';

    public function resolve(SddMandate $mandate): string
    {
        return match (true) {
            $mandate->sequence_mode === SddMandate::ONE_OFF => self::ONE_OFF,
            $mandate->is_final => self::FINAL,
            $mandate->first_submitted_at === null => self::FIRST,
            default => self::RECURRENT,
        };
    }

    /**
     * Records that a collection of the mandate is submitted on `$collectionDate`: the mandate has been used, so from now
     * on its collections are recurrent, and a pending amendment has been announced to the debtor bank.
     */
    public function markSubmitted(SddMandate $mandate, CarbonImmutable $collectionDate, string $sequenceType, SddMandateService $mandates): void
    {
        $first = $mandate->first_submitted_at === null;
        $mandate->update([
            'first_submitted_at' => $mandate->first_submitted_at ?? CarbonImmutable::now(),
            'collections_count' => $mandate->collections_count + 1,
            'last_collection_date' => $collectionDate->toDateString(),
            'previous_mandate_reference' => null,
            'previous_debtor_iban' => null,
        ]);

        if ($first) {
            $mandates->log($mandate, SddMandateEvent::FIRST_COLLECTION, ['collection_date' => $collectionDate->toDateString(), 'sequence_type' => $sequenceType], null);
        }
    }

    /**
     * Undoes `markSubmitted` when an exported file is cancelled before it was sent.
     */
    public function markCancelled(SddMandate $mandate, string $sequenceType): void
    {
        $count = max(0, $mandate->collections_count - 1);
        $mandate->update([
            'collections_count' => $count,
            'first_submitted_at' => $count === 0 && $sequenceType === self::FIRST ? null : $mandate->first_submitted_at,
        ]);
    }
}
