<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Handlers;

use App\Models\Quote;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\CuttingOptimizer\Application\Services\JobResetter;
use Modules\CuttingOptimizer\Domain\Enums\GrainDirection;
use Modules\CuttingOptimizer\Domain\Enums\JobStatus;
use Modules\CuttingOptimizer\Domain\Enums\OptimizationType;
use Modules\CuttingOptimizer\Domain\Enums\SourceType;
use Modules\CuttingOptimizer\Domain\Exceptions\CuttingException;
use Modules\CuttingOptimizer\Models\DemandItem;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\Manufacturing\Models\MfgProductionOrder;

/**
 * Optimization jobs and their demand items: create / change (a solved job goes back to Draft), cancel, delete and the batch import of the cut
 * pieces of several production orders (Mod 064) or of a quote.
 */
final class JobHandler
{
    use DropsNulls;

    private const array ITEM_FIELDS = [
        'label', 'quantity', 'length_mm', 'width_mm', 'thickness_mm', 'contour_json', 'left_angle_deg', 'right_angle_deg', 'grain_direction',
        'assembly_position', 'customer_reference', 'source_reference',
    ];

    private const array JOB_NULLABLE = ['alloy', 'finish', 'color', 'notes', 'source_references'];

    public function __construct(private readonly TenantContext $tenantContext, private readonly JobResetter $resetter) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): OptimizationJob
    {
        return DB::transaction(function () use ($data, $userId): OptimizationJob {
            $items = $data['demand_items'] ?? [];
            unset($data['demand_items']);
            $data = $this->dropNulls($data, self::JOB_NULLABLE);
            $data['job_code'] ??= $this->nextCode();

            if (OptimizationJob::query()->where('job_code', $data['job_code'])->exists()) {
                throw CuttingException::because('job_code_in_use');
            }

            $job = OptimizationJob::query()->create($data + ['status' => JobStatus::DRAFT->value, 'created_by' => $userId])->refresh();

            foreach ($items as $item) {
                $this->createItem($job, $item);
            }

            return $job->load('demandItems');
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): OptimizationJob
    {
        $job = $this->open($id);
        unset($data['job_code'], $data['demand_items']);
        $data = $this->dropNulls($data, self::JOB_NULLABLE);

        return DB::transaction(function () use ($job, $data): OptimizationJob {
            $this->resetter->reopen($job);
            $job->update($data);

            return $job->refresh();
        });
    }

    public function cancel(string $id): OptimizationJob
    {
        $job = OptimizationJob::query()->find($id) ?? throw CuttingException::because('job_not_found', [], 404);

        if (in_array($job->status, [JobStatus::EXECUTED, JobStatus::PARTIALLY_EXECUTED], true)) {
            throw CuttingException::because('job_executed');
        }

        DB::transaction(function () use ($job): void {
            $this->resetter->clear($job);
            $job->update(['status' => JobStatus::CANCELLED->value]);
        });

        return $job->refresh();
    }

    public function delete(string $id): void
    {
        $job = OptimizationJob::query()->find($id) ?? throw CuttingException::because('job_not_found', [], 404);

        if (in_array($job->status, [JobStatus::EXECUTED, JobStatus::PARTIALLY_EXECUTED], true)) {
            throw CuttingException::because('job_executed');
        }

        DB::transaction(function () use ($job): void {
            $this->resetter->clear($job);
            $job->demandItems()->delete();
            $job->delete();
        });
    }

    /**
     * @param  list<array<string, mixed>>  $items
     * @return list<DemandItem>
     */
    public function addItems(string $jobId, array $items): array
    {
        $job = $this->open($jobId);

        return DB::transaction(function () use ($job, $items): array {
            $this->resetter->reopen($job);

            return array_map(fn (array $item): DemandItem => $this->createItem($job, $item), $items);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateItem(string $jobId, string $itemId, array $data): DemandItem
    {
        $job = $this->open($jobId);
        $item = $job->demandItems()->find($itemId) ?? throw CuttingException::because('item_not_found', [], 404);

        DB::transaction(function () use ($job, $item, $data): void {
            $this->resetter->reopen($job);
            $item->update($this->dropNulls(array_intersect_key($data, array_flip(self::ITEM_FIELDS)), ['label', 'contour_json', 'assembly_position', 'customer_reference', 'source_reference']));
        });

        return $item->refresh();
    }

    public function deleteItem(string $jobId, string $itemId): void
    {
        $job = $this->open($jobId);
        $item = $job->demandItems()->find($itemId) ?? throw CuttingException::because('item_not_found', [], 404);

        DB::transaction(function () use ($job, $item): void {
            $this->resetter->reopen($job);
            $item->delete();
        });
    }

    /**
     * Batch import: every source (production order or quote) contributes its cut lines.
     *
     * @param  list<array{type: string, id: string, lines: list<array<string, mixed>>}>  $sources
     * @return list<DemandItem>
     *
     * @throws CuttingException source_not_found, mixed_sources
     */
    public function importSources(string $jobId, array $sources): array
    {
        $job = $this->open($jobId);

        return DB::transaction(function () use ($job, $sources): array {
            $this->resetter->reopen($job);
            $created = [];
            $types = [];
            $references = $job->source_references ?? [];

            foreach ($sources as $source) {
                $type = SourceType::from($source['type']);
                $reference = $this->reference($type, $source['id']);
                $types[$type->value] = true;
                $references[] = $reference;

                foreach ($source['lines'] as $line) {
                    $created[] = $this->createItem($job, $line + ['source_type' => $type->value, 'source_id' => $source['id'], 'source_reference' => $reference]);
                }
            }

            $job->update([
                'source_type' => count($types) === 1 ? array_key_first($types) : $job->source_type->value,
                'source_references' => array_values(array_unique($references)),
                'simulation' => $job->simulation || isset($types[SourceType::QUOTE->value]),
            ]);

            return $created;
        });
    }

    private function reference(SourceType $type, string $id): string
    {
        $tenantId = $this->tenantContext->getTenantId();

        return match ($type) {
            SourceType::PRODUCTION_ORDER => MfgProductionOrder::query()->where('tenant_id', $tenantId)->find($id)->order_number
                ?? throw CuttingException::because('source_not_found', ['id' => $id], 404),
            SourceType::QUOTE => Quote::query()->where('tenant_id', $tenantId)->find($id)->quote_number
                ?? throw CuttingException::because('source_not_found', ['id' => $id], 404),
            SourceType::STANDALONE => throw CuttingException::because('source_not_found', ['id' => $id], 404),
        };
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function createItem(OptimizationJob $job, array $data): DemandItem
    {
        if ($job->optimization_type === OptimizationType::LINEAR_1D) {
            $data['width_mm'] ??= 0;
            $data['contour_json'] = null;
        }

        $data = $this->dropNulls($data, ['label', 'contour_json', 'assembly_position', 'customer_reference', 'source_reference', 'source_id']);

        return DemandItem::query()->create([
            'job_id' => $job->id, 'source_type' => $data['source_type'] ?? SourceType::STANDALONE->value, 'source_id' => $data['source_id'] ?? null,
            'allocated_quantity' => 0,
        ] + array_intersect_key($data, array_flip(self::ITEM_FIELDS)) + ['left_angle_deg' => 90, 'right_angle_deg' => 90, 'grain_direction' => GrainDirection::NONE->value]);
    }

    private function open(string $id): OptimizationJob
    {
        $job = OptimizationJob::query()->find($id) ?? throw CuttingException::because('job_not_found', [], 404);

        if (! $job->status->isOpen()) {
            throw CuttingException::because('job_not_open', ['status' => $job->status->value]);
        }

        return $job;
    }

    private function nextCode(): string
    {
        $prefix = 'CUT-'.now()->format('Ymd').'-';
        $count = OptimizationJob::withTrashed()->where('job_code', 'like', $prefix.'%')->count();

        do {
            $code = $prefix.str_pad((string) (++$count), 4, '0', STR_PAD_LEFT);
        } while (OptimizationJob::withTrashed()->where('job_code', $code)->exists());

        return $code;
    }
}
