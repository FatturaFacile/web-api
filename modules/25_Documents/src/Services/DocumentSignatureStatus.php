<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use Illuminate\Support\Collection;
use Modules\ElectronicSignature\Models\SignatureEnvelope;

/**
 * Signature state of documents, read from the envelopes of the electronic signature module (eIDAS / ZertES). A document
 * is `signed` once an envelope on it is completed, `pending` while one is open, `declined` / `expired` / `cancelled`
 * when the latest envelope ended that way, and `none` otherwise.
 */
final class DocumentSignatureStatus
{
    public const string None = 'none';

    /**
     * @var list<string>
     */
    public const array States = ['none', 'pending', 'signed', 'declined', 'expired', 'cancelled'];

    /**
     * @param  Collection<int, string>|list<string>  $documentIds
     * @return array<string, array{status: string, envelope_id: ?string, level: ?string, jurisdiction: ?string}>
     */
    public function forDocuments(Collection|array $documentIds): array
    {
        $ids = collect($documentIds)->map(static fn (mixed $id): string => (string) $id)->unique()->values();
        $result = $ids->mapWithKeys(static fn (string $id): array => [$id => ['status' => self::None, 'envelope_id' => null, 'level' => null, 'jurisdiction' => null]])->all();

        if ($ids->isEmpty()) {
            return $result;
        }

        $envelopes = SignatureEnvelope::query()
            ->where('signable_type', 'document')
            ->whereIn('signable_id', $ids->all())
            ->orderBy('created_at')
            ->get(['id', 'signable_id', 'status', 'required_level', 'jurisdiction']);

        foreach ($envelopes as $envelope) {
            $key = (string) $envelope->signable_id;
            $status = $this->map((string) ($envelope->status->value ?? $envelope->status));

            // A completed envelope wins; otherwise the latest one decides.
            if ($result[$key]['status'] === 'signed' && $status !== 'signed') {
                continue;
            }

            $result[$key] = [
                'status' => $status,
                'envelope_id' => (string) $envelope->id,
                'level' => (string) ($envelope->required_level->value ?? $envelope->required_level),
                'jurisdiction' => (string) ($envelope->jurisdiction->value ?? $envelope->jurisdiction),
            ];
        }

        return $result;
    }

    /**
     * Ids of the documents in a given signature state, for the search filter.
     *
     * @return list<string>
     */
    public function documentIdsWithEnvelopeStatus(string $state): array
    {
        $statuses = match ($state) {
            'signed' => ['completed'],
            'pending' => ['draft', 'pending', 'partially_signed'],
            'declined' => ['declined'],
            'expired' => ['expired'],
            'cancelled' => ['cancelled'],
            default => [],
        };

        return SignatureEnvelope::query()
            ->where('signable_type', 'document')
            ->whereIn('status', $statuses)
            ->pluck('signable_id')
            ->map(static fn (mixed $id): string => (string) $id)
            ->unique()
            ->values()
            ->all();
    }

    private function map(string $envelopeStatus): string
    {
        return match ($envelopeStatus) {
            'completed' => 'signed',
            'draft', 'pending', 'partially_signed' => 'pending',
            'declined' => 'declined',
            'expired' => 'expired',
            'cancelled' => 'cancelled',
            default => self::None,
        };
    }
}
