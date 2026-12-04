<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Http\Requests\ResolvesLocalizationScope;

/**
 * Base of the customizer form requests: the administrators of the tenant only (owners, administrators, ERP consultants), and the
 * camelCase flags of the issue (`dryRun`, `acknowledgeFiscalWarning`, `overwriteManualOverrides`) accepted next to the snake_case ones.
 */
abstract class CustomizerRequest extends FormRequest
{
    use ResolvesLocalizationScope;

    private const array FLAGS = [
        'dryRun' => 'dry_run',
        'acknowledgeFiscalWarning' => 'acknowledge_fiscal_warning',
        'overwriteManualOverrides' => 'overwrite_manual_overrides',
        'overriddenOnly' => 'overridden_only',
        'fiscalProtected' => 'fiscal_protected',
        'moduleScope' => 'module_scope',
    ];

    public function authorize(): bool
    {
        return $this->mayWrite();
    }

    protected function prepareForValidation(): void
    {
        $merge = [];

        foreach (self::FLAGS as $camel => $snake) {
            if ($this->has($camel) && ! $this->has($snake)) {
                $merge[$snake] = $this->input($camel);
            }
        }

        if ($merge !== []) {
            $this->merge($merge);
        }
    }

    /**
     * @return list<string>
     */
    protected function customizerLocales(): array
    {
        return CustomizerLocale::values();
    }

    public function flag(string $name, bool $default = false): bool
    {
        return $this->has($name) ? $this->boolean($name) : $default;
    }
}
