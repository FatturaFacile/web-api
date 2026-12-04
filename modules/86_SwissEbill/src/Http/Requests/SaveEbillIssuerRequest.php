<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SwissEbill\Domain\Enums\EbillProvider;
use Modules\SwissEbill\Http\Requests\Concerns\EbillSettingRules;
use Modules\SwissEbill\Models\EbillSetting;

/**
 * Creates (POST) or changes (PUT) one issuer of the company: the same fields as the default settings.
 */
final class SaveEbillIssuerRequest extends FormRequest
{
    use EbillSettingRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $id = $this->route('id');
        $stored = is_string($id) ? EbillSetting::query()->whereKey($id)->value('provider') : null;

        return $this->settingRules($stored ?? EbillProvider::SandboxSimulator->value);
    }
}
