<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Snapshot;

use App\Models\User;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletes;
use Illuminate\Database\Eloquent\SoftDeletingScope;
use Illuminate\Support\Facades\DB;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Models\BulkDuplicateReview;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Models\BulkOperationSnapshot;
use Modules\BulkOperations\Services\BulkMessages;
use Modules\BulkOperations\Services\Processing\RecordWriter;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;

/**
 * Atomic rollback of an import or a bulk update: records created by the operation are removed (unless business data already references
 * them, in which case nothing is touched), records it changed get their previous values back. Everything runs in one transaction.
 */
final class RollbackService
{
    private const int Page = 500;

    public function __construct(
        private readonly BulkEntityRegistry $registry,
        private readonly ReferenceInspector $references,
        private readonly RecordWriter $writer,
        private readonly BulkMessages $messages,
    ) {}

    public function rollback(BulkOperation $operation, ?User $user): BulkOperation
    {
        if (! $operation->canRollback()) {
            throw new ConflictHttpException($this->messages->issue('not_reversible'));
        }

        $entity = $this->registry->get($operation->entity_type);
        $table = (new ($entity->model))->getTable();

        $blocked = $this->blockedRecords($operation, $table);

        if ($blocked !== []) {
            $operation->mergeMetadata(['rollback_blocked_ids' => array_slice($blocked, 0, 50)]);
            $operation->save();

            throw new ConflictHttpException($this->messages->issue('rollback_blocked', ['count' => count($blocked)]));
        }

        DB::transaction(function () use ($operation, $entity, $user): void {
            $this->removeCreated($operation, $entity->model);
            $this->restoreUpdated($operation, $entity->model);

            BulkDuplicateReview::query()
                ->where('bulk_operation_id', $operation->id)
                ->where('status', BulkDuplicateReview::PENDING)
                ->update(['status' => BulkDuplicateReview::DISMISSED, 'resolved_at' => now()]);

            $operation->status = BulkOperationStatus::RolledBack;
            $operation->rolled_back_at = now();
            $operation->mergeMetadata(['rolled_back_by' => $user?->getKey()]);
            $operation->save();
        });

        return $operation->refresh();
    }

    /**
     * Created records referenced by other tables.
     *
     * @return list<string>
     */
    private function blockedRecords(BulkOperation $operation, string $table): array
    {
        $blocked = [];

        BulkOperationSnapshot::query()
            ->where('bulk_operation_id', $operation->id)
            ->where('action', BulkOperationSnapshot::CREATED)
            ->orderBy('id')
            ->chunkById(self::Page, function ($snapshots) use ($table, &$blocked): void {
                $ids = $snapshots->pluck('record_id')->map(static fn (mixed $id): string => (string) $id)->all();
                $blocked = array_merge($blocked, $this->references->referencedIds($table, $ids));
            });

        return array_values(array_unique($blocked));
    }

    /**
     * @param  class-string<Model>  $model
     */
    private function removeCreated(BulkOperation $operation, string $model): void
    {
        $softDeletes = in_array(SoftDeletes::class, class_uses_recursive($model), true);

        BulkOperationSnapshot::query()
            ->where('bulk_operation_id', $operation->id)
            ->where('action', BulkOperationSnapshot::CREATED)
            ->orderBy('id')
            ->chunkById(self::Page, function ($snapshots) use ($model, $softDeletes): void {
                $query = $model::query();

                if ($softDeletes) {
                    $query->withoutGlobalScope(SoftDeletingScope::class);
                }

                /** @var Model $record */
                foreach ($query->whereIn('id', $snapshots->pluck('record_id')->all())->get() as $record) {
                    $softDeletes ? $record->forceDelete() : $record->delete();
                }
            });
    }

    /**
     * @param  class-string<Model>  $model
     */
    private function restoreUpdated(BulkOperation $operation, string $model): void
    {
        $softDeletes = in_array(SoftDeletes::class, class_uses_recursive($model), true);

        BulkOperationSnapshot::query()
            ->where('bulk_operation_id', $operation->id)
            ->where('action', BulkOperationSnapshot::UPDATED)
            ->orderBy('id')
            ->chunkById(self::Page, function ($snapshots) use ($model, $softDeletes): void {
                $query = $model::query();

                if ($softDeletes) {
                    $query->withoutGlobalScope(SoftDeletingScope::class);
                }

                $records = $query->whereIn('id', $snapshots->pluck('record_id')->all())->get()->keyBy(static fn (Model $record): string => (string) $record->getKey());

                /** @var BulkOperationSnapshot $snapshot */
                foreach ($snapshots as $snapshot) {
                    $record = $records->get((string) $snapshot->record_id);

                    if ($record !== null) {
                        $this->writer->restore($record, (array) $snapshot->before);
                    }
                }
            });
    }
}
