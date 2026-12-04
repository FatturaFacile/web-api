<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\OmnichannelMessaging\Http\Requests\Concerns\AccountRules;

final class StoreAccountRequest extends FormRequest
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
        return $this->accountRules(true);
    }
}
