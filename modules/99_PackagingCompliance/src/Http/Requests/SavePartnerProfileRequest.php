<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;

/**
 * The environmental (CONAI) status of a customer; the habitual exporter states the plafond percentage and the reference of the declaration (Mod. 6.5).
 */
final class SavePartnerProfileRequest extends FormRequest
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
        $exporter = ConaiStatus::EsportatoreAbitualeMod65->value;

        return [
            'conai_status' => ['required', Rule::enum(ConaiStatus::class)],
            'exemption_plafond_percentage' => [Rule::requiredIf(fn (): bool => $this->input('conai_status') === $exporter), 'nullable', 'numeric', 'min:0', 'max:100'],
            'exemption_protocol_reference' => [Rule::requiredIf(fn (): bool => $this->input('conai_status') === $exporter), 'nullable', 'string', 'max:120'],
            'exemption_valid_until' => ['nullable', 'date'],
            'display_mode' => ['nullable', Rule::enum(DisplayMode::class)],
        ];
    }
}
