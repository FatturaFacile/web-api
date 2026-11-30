<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;

/**
 * Move a certified message to a triage status (archive it, mark it as a false positive, reopen it).
 */
final class TriageRequest extends FormRequest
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
        return ['triage_status' => ['required', Rule::enum(TriageStatus::class)]];
    }
}
