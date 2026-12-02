<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MasterProductionSchedule\Domain\Enums\ForecastSource;

/**
 * Imports forecast (or quotas) and firm orders into a horizon.
 */
final class ImportMpsDemandRequest extends FormRequest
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
            'source' => ['sometimes', Rule::enum(ForecastSource::class)],
            'sync_on_hand' => ['sometimes', 'boolean'],
            'recalculate' => ['sometimes', 'boolean'],
        ];
    }
}
