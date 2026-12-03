<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierCatalog\Domain\Enums\ImportFormat;
use Modules\SupplierCatalog\Domain\Enums\ImportStatus;

/**
 * One upload of a supplier price list and its processing: lifecycle, counters, the sample of row errors and the price diff report it produced.
 *
 * @property string $supplier_id
 * @property ImportFormat $format
 * @property ImportFormat|null $detected_format
 * @property ImportStatus $status
 * @property string $file_name
 * @property string $file_path
 * @property int $file_size
 * @property string|null $charset
 * @property string $currency
 * @property float $diff_threshold
 * @property array<string, mixed>|null $mapping
 * @property array<string, mixed>|null $options
 * @property int|null $total_rows
 * @property int $processed_rows
 * @property int $inserted_rows
 * @property int $updated_rows
 * @property int $skipped_rows
 * @property int $error_rows
 * @property list<array{line: int, message: string}>|null $error_log
 * @property string|null $error_summary
 * @property string|null $diff_report_id
 * @property CarbonInterface|null $started_at
 * @property CarbonInterface|null $finished_at
 * @property string|null $created_by
 */
final class CatalogImport extends BaseEnterpriseModel
{
    protected $table = 'supplier_catalog_imports';

    protected function casts(): array
    {
        return [
            'format' => ImportFormat::class,
            'detected_format' => ImportFormat::class,
            'status' => ImportStatus::class,
            'file_size' => 'integer',
            'diff_threshold' => 'float',
            'mapping' => 'array',
            'options' => 'array',
            'total_rows' => 'integer',
            'processed_rows' => 'integer',
            'inserted_rows' => 'integer',
            'updated_rows' => 'integer',
            'skipped_rows' => 'integer',
            'error_rows' => 'integer',
            'error_log' => 'array',
            'started_at' => 'datetime',
            'finished_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }

    /**
     * Share of the file already processed, 0-100; null while the number of articles is unknown.
     */
    public function progressPercent(): ?float
    {
        if ($this->status === ImportStatus::COMPLETED) {
            return 100.0;
        }

        if ($this->total_rows === null || $this->total_rows <= 0) {
            return null;
        }

        return round(min(99.0, $this->processed_rows / $this->total_rows * 100), 1);
    }
}
