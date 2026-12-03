<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class ReplyThreadRequest extends FormRequest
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
            'body' => ['required', 'string', 'min:1', 'max:4000'],
        ];
    }
}
