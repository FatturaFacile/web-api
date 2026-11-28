<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\WorkOrderStatus;

final class WorkOrderStatusRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'status' => ['required', Rule::enum(WorkOrderStatus::class)],
            'assigned_to' => ['nullable', 'string', 'max:160'],
        ];
    }
}
