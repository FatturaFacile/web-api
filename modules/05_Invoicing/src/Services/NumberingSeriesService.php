<?php

declare(strict_types=1);

namespace Modules\Invoicing\Services;

use App\Models\DocumentSequence;
use App\Services\Sales\DocumentNumberingService;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;

/**
 * Management of the numbering series of the active tenant. The series keep the progressive, gapless numbering the law
 * asks for: once a series has issued a number, its prefix and next number are frozen, and the width can only grow.
 */
final class NumberingSeriesService
{
    /**
     * @param  array{document_type?: string|null, fiscal_year?: int|null}  $filters
     * @return LengthAwarePaginator<int, DocumentSequence>
     */
    public function list(array $filters, int $perPage): LengthAwarePaginator
    {
        return DocumentSequence::query()
            ->when($filters['document_type'] ?? null, fn ($q, $type) => $q->where('document_type', $type))
            ->when($filters['fiscal_year'] ?? null, fn ($q, $year) => $q->where('fiscal_year', $year))
            ->orderByDesc('fiscal_year')
            ->orderBy('document_type')
            ->paginate($perPage);
    }

    /**
     * Opens the series of a document type for a fiscal year with the prefix, width and first number the company chose.
     *
     * @param  array{document_type: string, fiscal_year: int, prefix?: string|null, padding?: int|null, next_number?: int|null}  $data
     */
    public function create(string $tenantId, array $data): DocumentSequence
    {
        return DB::transaction(function () use ($tenantId, $data): DocumentSequence {
            $exists = DocumentSequence::query()
                ->where('document_type', $data['document_type'])
                ->where('fiscal_year', $data['fiscal_year'])
                ->lockForUpdate()
                ->exists();

            if ($exists) {
                throw ValidationException::withMessages(['document_type' => __('numbering_series.errors.exists')]);
            }

            return DocumentSequence::create([
                'tenant_id' => $tenantId,
                'document_type' => $data['document_type'],
                'fiscal_year' => $data['fiscal_year'],
                'prefix' => $data['prefix'] ?? DocumentNumberingService::defaultPrefix($data['document_type']),
                'padding' => $data['padding'] ?? 4,
                'last_number' => max(0, ((int) ($data['next_number'] ?? 1)) - 1),
            ]);
        });
    }

    /**
     * @param  array{prefix?: string|null, padding?: int|null, next_number?: int|null}  $data
     */
    public function update(string $id, array $data): DocumentSequence
    {
        return DB::transaction(function () use ($id, $data): DocumentSequence {
            $series = DocumentSequence::query()->lockForUpdate()->findOrFail($id);
            $inUse = $series->last_number > 0;

            if ($inUse && isset($data['prefix']) && $data['prefix'] !== $series->prefix) {
                throw ValidationException::withMessages(['prefix' => __('numbering_series.errors.in_use')]);
            }

            if ($inUse && isset($data['next_number']) && (int) $data['next_number'] !== $series->last_number + 1) {
                throw ValidationException::withMessages(['next_number' => __('numbering_series.errors.in_use')]);
            }

            if (isset($data['padding']) && (int) $data['padding'] < $series->padding) {
                throw ValidationException::withMessages(['padding' => __('numbering_series.errors.padding_shrinks')]);
            }

            $series->fill(array_filter([
                'prefix' => $data['prefix'] ?? null,
                'padding' => $data['padding'] ?? null,
            ], static fn (mixed $value): bool => $value !== null));

            if (! $inUse && isset($data['next_number'])) {
                $series->last_number = max(0, (int) $data['next_number'] - 1);
            }

            $series->save();

            return $series;
        });
    }
}
