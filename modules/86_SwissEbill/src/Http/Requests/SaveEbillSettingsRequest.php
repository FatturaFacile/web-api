<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SwissEbill\Domain\Enums\EbillProvider;
use Modules\SwissEbill\Http\Requests\Concerns\EbillSettingRules;
use Modules\SwissEbill\Models\EbillSetting;

/**
 * Settings of the default issuer of the company.
 */
final class SaveEbillSettingsRequest extends FormRequest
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
        return $this->settingRules(EbillSetting::query()->orderByDesc('is_default')->orderBy('created_at')->value('provider') ?? EbillProvider::SandboxSimulator->value);
    }
}
