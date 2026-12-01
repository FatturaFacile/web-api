<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;

/**
 * The work queue of the personnel office: corrections with the original punches, anomalies and the overtime to close.
 *
 * @property array<string, mixed> $resource
 */
final class ApprovalsResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $queue = $this->resource;

        return [
            'year' => $queue['year'],
            'month' => $queue['month'],
            'corrections' => $queue['corrections']->map(static fn (AttendanceCorrectionRequest $correction): array => [
                'request' => new CorrectionResource($correction),
                'original_events' => ClockEventResource::collection($queue['original_events']->get($correction->employee_id.'|'.$correction->work_date->format('Y-m-d'), collect())),
            ])->values()->all(),
            'anomalies' => TimesheetResource::collection($queue['anomalies']),
            'overtime' => $queue['overtime']->map(static fn (array $row): array => ['employee' => new EmployeeSummaryResource($row['employee'])] + array_diff_key($row, ['employee' => true]))->all(),
        ];
    }
}
