<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Queries;

use Generator;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\AiGovernance\Models\AiAuditLog;

/**
 * Search and export of the transparency register of a company (EU AI Act and nLPD evidence).
 */
final class AuditLogQuery
{
    private const array EXPORT_COLUMNS = [
        'chain_sequence', 'created_at', 'correlation_id', 'user_id', 'feature_code', 'data_sensitivity_class', 'action_category', 'provider_used', 'model_used',
        'region_code', 'is_sovereign_route', 'pii_entities_detected_count', 'status', 'requires_hitl', 'hitl_status', 'hitl_reviewed_by', 'hitl_reviewed_at',
        'latency_ms', 'previous_hash', 'payload_hash',
    ];

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, AiAuditLog>
     */
    public function paginate(string $tenantId, array $filters, int $perPage): LengthAwarePaginator
    {
        return $this->filtered($tenantId, $filters)->orderByDesc('chain_sequence')->paginate($perPage);
    }

    public function find(string $tenantId, string $id): AiAuditLog
    {
        return AiAuditLog::query()->where('tenant_id', $tenantId)->findOrFail($id);
    }

    /**
     * @return list<string>
     */
    public function exportColumns(): array
    {
        return self::EXPORT_COLUMNS;
    }

    /**
     * Rows of the export in chain order, one array per record (no free text beyond the counts and the hashes).
     *
     * @param  array<string, mixed>  $filters
     * @return Generator<int, list<string>>
     */
    public function exportRows(string $tenantId, array $filters): Generator
    {
        foreach ($this->filtered($tenantId, $filters)->orderBy('chain_sequence')->lazy(500) as $log) {
            $row = [];

            foreach (self::EXPORT_COLUMNS as $column) {
                $value = $log->getAttribute($column);
                $value = match (true) {
                    $value instanceof \BackedEnum => $value->value,
                    $value instanceof \DateTimeInterface => $value->format('c'),
                    is_bool($value) => $value ? '1' : '0',
                    default => $value,
                };
                $row[] = $this->safeCell((string) ($value ?? ''));
            }

            yield $row;
        }
    }

    /**
     * Cells that a spreadsheet would run as a formula are neutralised.
     */
    public function safeCell(string $value): string
    {
        return $value !== '' && in_array($value[0], ['=', '+', '-', '@', "\t", "\r"], true) ? "'".$value : $value;
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<AiAuditLog>
     */
    private function filtered(string $tenantId, array $filters): Builder
    {
        return AiAuditLog::query()
            ->where('tenant_id', $tenantId)
            ->when(! empty($filters['status']), static fn (Builder $q) => $q->where('status', $filters['status']))
            ->when(! empty($filters['hitl_status']), static fn (Builder $q) => $q->where('hitl_status', $filters['hitl_status']))
            ->when(! empty($filters['feature_code']), static fn (Builder $q) => $q->where('feature_code', $filters['feature_code']))
            ->when(! empty($filters['data_sensitivity_class']), static fn (Builder $q) => $q->where('data_sensitivity_class', $filters['data_sensitivity_class']))
            ->when(! empty($filters['provider_used']), static fn (Builder $q) => $q->where('provider_used', $filters['provider_used']))
            ->when(! empty($filters['user_id']), static fn (Builder $q) => $q->where('user_id', $filters['user_id']))
            ->when(isset($filters['requires_hitl']) && $filters['requires_hitl'] !== '', static fn (Builder $q) => $q->where('requires_hitl', filter_var($filters['requires_hitl'], FILTER_VALIDATE_BOOLEAN)))
            ->when(! empty($filters['from']), static fn (Builder $q) => $q->where('created_at', '>=', $filters['from']))
            ->when(! empty($filters['to']), static fn (Builder $q) => $q->where('created_at', '<=', $filters['to'].' 23:59:59'))
            ->when(! empty($filters['q']), static fn (Builder $q) => $q->where('correlation_id', 'like', '%'.addcslashes((string) $filters['q'], '%_\\').'%'));
    }
}
