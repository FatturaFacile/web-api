<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\RedactionMode;

/**
 * Text submitted to the redaction sandbox of the DPO.
 */
final class TestRedactionRequest extends FormRequest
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
            'text' => ['required', 'string', 'max:20000'],
            'data_sensitivity_class' => ['nullable', Rule::in(DataSensitivityClass::values())],
            'feature_code' => ['nullable', Rule::in(FeatureCode::values())],
            'redaction_mode' => ['nullable', Rule::in(RedactionMode::values())],
            'action_category' => ['nullable', Rule::in(ActionCategory::values())],
        ];
    }
}
