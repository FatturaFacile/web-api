<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GrantsInnovation\Domain\Enums\GseStatus;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * GSE ex-ante / ex-post communication (protocol, date and outcome).
 */
final class GseCommunicationRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'protocol' => ['required', 'string', 'max:80'],
            'date' => ['required', 'date'],
            'status' => ['required', Rule::enum(GseStatus::class)],
        ];
    }
}
