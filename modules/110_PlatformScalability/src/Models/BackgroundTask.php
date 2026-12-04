<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\PlatformScalability\Support\TaskStatus;

/**
 * A long running operation moved to a queue, tracked so the user interface can poll its progress and download its result.
 *
 * @property string|null $user_id
 * @property string $type
 * @property string $queue
 * @property TaskStatus $status
 * @property string|null $idempotency_key
 * @property string|null $title
 * @property int $progress
 * @property int|null $total_rows
 * @property int $processed_rows
 * @property int $failed_rows
 * @property int $attempts
 * @property array<string, mixed>|null $parameters
 * @property array<string, mixed>|null $result
 * @property string|null $error_code
 * @property string|null $error_message
 * @property string|null $input_path
 * @property string|null $artifact_disk
 * @property string|null $artifact_path
 * @property string|null $artifact_name
 * @property string|null $artifact_mime
 * @property string|null $error_report_path
 * @property CarbonInterface|null $started_at
 * @property CarbonInterface|null $finished_at
 * @property CarbonInterface|null $cancel_requested_at
 * @property CarbonInterface|null $expires_at
 */
final class BackgroundTask extends BaseEnterpriseModel
{
    protected $table = 'background_tasks';

    protected function casts(): array
    {
        return [
            'status' => TaskStatus::class,
            'parameters' => 'array',
            'result' => 'array',
            'progress' => 'integer',
            'total_rows' => 'integer',
            'processed_rows' => 'integer',
            'failed_rows' => 'integer',
            'attempts' => 'integer',
            'started_at' => 'datetime',
            'finished_at' => 'datetime',
            'cancel_requested_at' => 'datetime',
            'expires_at' => 'datetime',
        ];
    }

    public function hasArtifact(): bool
    {
        return $this->artifact_path !== null && $this->artifact_path !== '';
    }
}
