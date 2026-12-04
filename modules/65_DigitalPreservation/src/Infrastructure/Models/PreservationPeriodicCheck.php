<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Models;

use App\Models\Concerns\BelongsToTenant;
use App\Support\Database\Concerns\ProtectsRecords;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Modules\DigitalPreservation\Domain\Enums\PeriodicCheckType;

/**
 * Result of one periodic availability, readability or integrity check of a batch (Swiss GeBüV). Append-only.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $preservation_batch_id
 * @property PeriodicCheckType $check_type
 * @property bool $passed
 * @property int $files_checked
 * @property int $files_failed
 * @property array<string, mixed>|null $details_json
 * @property Carbon $performed_at
 * @property ?string $performed_by
 */
class PreservationPeriodicCheck extends Model
{
    use BelongsToTenant, HasUuids, ProtectsRecords;

    protected $fillable = [
        'tenant_id', 'preservation_batch_id', 'check_type', 'passed', 'files_checked', 'files_failed', 'details_json',
        'performed_at', 'performed_by',
    ];

    protected function recordProtectionViolation(string $operation): ?string
    {
        return match ($operation) {
            'update' => 'Periodic check results are append-only.',
            'delete' => 'Periodic check results cannot be deleted.',
            default => null,
        };
    }

    protected function casts(): array
    {
        return [
            'check_type' => PeriodicCheckType::class, 'passed' => 'boolean', 'files_checked' => 'integer', 'files_failed' => 'integer',
            'details_json' => 'array', 'performed_at' => 'datetime',
        ];
    }
}
