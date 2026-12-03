<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Support\BulkStorage;

/**
 * @mixin BulkOperation
 */
final class BulkOperationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var BulkOperation $operation */
        $operation = $this->resource;
        $storage = app(BulkStorage::class);
        $options = $operation->meta('options');
        $dryRun = $operation->meta('dry_run');

        return [
            'id' => $operation->id,
            'type' => $operation->type->value,
            'entity_type' => $operation->entity_type,
            'status' => $operation->status->value,
            'total_rows' => $operation->total_rows,
            'processed_rows' => $operation->processed_rows,
            'success_rows' => $operation->success_rows,
            'error_rows' => $operation->error_rows,
            'duplicate_rows' => $operation->duplicate_rows,
            'progress_percent' => $operation->progressPercent(),
            'file_name' => $operation->file_name,
            'has_error_report' => $storage->exists($operation->error_report_path),
            'has_output_file' => $storage->exists($operation->output_path),
            'can_rollback' => $operation->canRollback(),
            'is_finished' => $operation->status->isFinished(),
            'options' => is_array($options) ? $options : $operation->meta('export'),
            'summary' => $operation->meta('summary'),
            'dry_run' => is_array($dryRun) ? $dryRun : null,
            'failure_reason' => $operation->failure_reason,
            'started_at' => $operation->started_at?->toIso8601String(),
            'completed_at' => $operation->completed_at?->toIso8601String(),
            'created_at' => $operation->created_at?->toIso8601String(),
            'user' => $operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null,
        ];
    }
}
