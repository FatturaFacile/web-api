<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiOrchestrator\Application\Commands\SetTenantAiDataResidencyCommand;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;

/**
 * Data residency mode of the whole company.
 */
final class SetResidencyRequest extends FormRequest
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
        return ['data_residency_mode' => ['required', Rule::in(DataResidencyMode::values())]];
    }

    public function toCommand(string $tenantId, ?string $userId): SetTenantAiDataResidencyCommand
    {
        return new SetTenantAiDataResidencyCommand($tenantId, $userId, DataResidencyMode::from((string) $this->input('data_residency_mode')));
    }
}
