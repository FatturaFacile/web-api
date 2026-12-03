<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\OmnichannelMessaging\Http\Requests\Concerns\AccountRules;

final class UpdateAccountRequest extends FormRequest
{
    use AccountRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->accountRules(false);
        // The channel of an account never changes: its templates, threads and credentials belong to it.
        unset($rules['channel_type']);

        return $rules;
    }
}
