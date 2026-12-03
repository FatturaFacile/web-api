<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\OmnichannelMessaging\Domain\Enums\ThreadStatus;

final class ChangeThreadStatusRequest extends FormRequest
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
            'status' => ['required', 'string', Rule::in(ThreadStatus::values())],
        ];
    }
}
