<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IntellectualProperty\Domain\Enums\AgreementStatus;

/**
 * Activate, suspend or terminate a licensing agreement.
 */
final class AgreementStatusRequest extends FormRequest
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
        return ['status' => ['required', Rule::enum(AgreementStatus::class)]];
    }
}
