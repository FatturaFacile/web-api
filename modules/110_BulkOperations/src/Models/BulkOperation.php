<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Models;

use App\Models\User;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Domain\Enums\BulkOperationType;

/**
 * One import, export, bulk update or merge, with the counters the progress endpoint serves while the queue works.
 *
 * @property string|null $user_id
 * @property BulkOperationType $type
 * @property string $entity_type
 * @property BulkOperationStatus $status
 * @property int $total_rows
 * @property int $processed_rows
 * @property int $success_rows
 * @property int $error_rows
 * @property int $duplicate_rows
 * @property string|null $file_disk
 * @property string|null $file_path
 * @property string|null $file_name
 * @property string|null $output_path
 * @property string|null $error_report_path
 * @property string|null $failure_reason
 * @property array<string, mixed>|null $metadata
 * @property CarbonInterface|null $started_at
 * @property CarbonInterface|null $completed_at
 * @property CarbonInterface|null $rolled_back_at
 */
final class BulkOperation extends BaseEnterpriseModel
{
    protected $table = 'bulk_operations';

    protected function casts(): array
    {
        return [
            'type' => BulkOperationType::class,
            'status' => BulkOperationStatus::class,
            'total_rows' => 'integer',
            'processed_rows' => 'integer',
            'success_rows' => 'integer',
            'error_rows' => 'integer',
            'duplicate_rows' => 'integer',
            'metadata' => 'array',
            'started_at' => 'datetime',
            'completed_at' => 'datetime',
            'rolled_back_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class, 'user_id');
    }

    /**
     * @return HasMany<BulkOperationSnapshot, $this>
     */
    public function snapshots(): HasMany
    {
        return $this->hasMany(BulkOperationSnapshot::class, 'bulk_operation_id');
    }

    /**
     * @return HasMany<BulkOperationError, $this>
     */
    public function errors(): HasMany
    {
        return $this->hasMany(BulkOperationError::class, 'bulk_operation_id')->orderBy('row_number');
    }

    /**
     * @return HasMany<BulkDuplicateReview, $this>
     */
    public function duplicateReviews(): HasMany
    {
        return $this->hasMany(BulkDuplicateReview::class, 'bulk_operation_id')->orderBy('row_number');
    }

    public function meta(string $key, mixed $default = null): mixed
    {
        return data_get($this->metadata ?? [], $key, $default);
    }

    /**
     * @param  array<string, mixed>  $values  merged into the metadata (first level keys)
     */
    public function mergeMetadata(array $values): void
    {
        $this->metadata = array_merge($this->metadata ?? [], $values);
    }

    public function progressPercent(): int
    {
        if ($this->status === BulkOperationStatus::Completed || $this->status === BulkOperationStatus::RolledBack) {
            return 100;
        }

        if ($this->total_rows <= 0) {
            return 0;
        }

        return (int) min(100, floor($this->processed_rows * 100 / $this->total_rows));
    }

    public function canRollback(): bool
    {
        return $this->type->isReversible()
            && $this->status === BulkOperationStatus::Completed
            && $this->success_rows > 0
            && $this->rolled_back_at === null;
    }
}
