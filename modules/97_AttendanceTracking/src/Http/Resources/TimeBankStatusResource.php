<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * @property array<string, mixed> $resource
 */
final class TimeBankStatusResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $status = $this->resource;

        return [
            'employee' => new EmployeeSummaryResource($status['employee']),
            'ledger' => new TimeBankLedgerResource($status['ledger']),
            'transactions' => TimeBankTransactionResource::collection($status['transactions']),
            'meal_vouchers_month' => $status['meal_vouchers_month'],
            'telework' => $status['telework'],
        ];
    }
}
