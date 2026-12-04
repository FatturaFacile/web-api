<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use Modules\BulkOperations\Domain\Enums\DedupeStrategy;
use Modules\BulkOperations\Domain\Enums\UpdateMode;

/**
 * Options of an import run: how the file columns map to entity fields, how duplicates are detected and resolved and which normalizers
 * are applied. Stored in the operation metadata so the queued chunks and the dry-run read the same settings the user previewed.
 */
final readonly class ImportOptions
{
    /**
     * @param  array<string, string|null>  $mapping  file column header => entity field (null = column ignored)
     * @param  list<string>|null  $normalizations  enabled normalizer codes; null = the tenant defaults
     */
    public function __construct(
        public string $entity,
        public array $mapping,
        public ?string $dedupeKey = null,
        public DedupeStrategy $strategy = DedupeStrategy::Skip,
        public UpdateMode $updateMode = UpdateMode::MergeNonEmpty,
        public ?array $normalizations = null,
        public string $delimiter = ',',
        public string $encoding = 'UTF-8',
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        return new self(
            entity: (string) $data['entity'],
            mapping: array_map(static fn (mixed $field): ?string => is_string($field) && $field !== '' ? $field : null, (array) ($data['mapping'] ?? [])),
            dedupeKey: isset($data['dedupe_key']) && $data['dedupe_key'] !== '' ? (string) $data['dedupe_key'] : null,
            strategy: DedupeStrategy::tryFrom((string) ($data['dedupe_strategy'] ?? '')) ?? DedupeStrategy::Skip,
            updateMode: UpdateMode::tryFrom((string) ($data['update_mode'] ?? '')) ?? UpdateMode::MergeNonEmpty,
            normalizations: isset($data['normalizations']) ? array_values(array_map('strval', (array) $data['normalizations'])) : null,
            delimiter: (string) ($data['delimiter'] ?? ','),
            encoding: (string) ($data['encoding'] ?? 'UTF-8'),
        );
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'entity' => $this->entity,
            'mapping' => $this->mapping,
            'dedupe_key' => $this->dedupeKey,
            'dedupe_strategy' => $this->strategy->value,
            'update_mode' => $this->updateMode->value,
            'normalizations' => $this->normalizations,
            'delimiter' => $this->delimiter,
            'encoding' => $this->encoding,
        ];
    }
}
