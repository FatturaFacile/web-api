<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\AiOrchestrator\Application\Queries\GetTenantAiTokenConsumptionAndCostQuery;

/**
 * Period of the consumption report (default: the current calendar month).
 */
final class ConsumptionRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
        ];
    }

    public function toQuery(string $tenantId): GetTenantAiTokenConsumptionAndCostQuery
    {
        return new GetTenantAiTokenConsumptionAndCostQuery(
            $tenantId,
            $this->filled('from') ? $this->date('from') : null,
            $this->filled('to') ? $this->date('to') : null,
        );
    }
}
