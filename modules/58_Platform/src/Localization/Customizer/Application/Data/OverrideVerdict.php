<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Data;

use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\ValueObjects\ProtectionDecision;

/**
 * The verdict on one proposed override: it can be saved, saved with a fiscal warning (acknowledged), or is rejected with a reason.
 */
final readonly class OverrideVerdict
{
    public const string VALID = 'valid';

    public const string WARNING = 'warning';

    public const string REJECTED = 'rejected';

    /**
     * @param  list<array{code: string, placeholder: string|null}>  $errors  placeholder errors of a rejected text
     */
    public function __construct(
        public string $status,
        public string $key,
        public CustomizerLocale $locale,
        public string $value,
        public ?string $reason = null,
        public array $errors = [],
        public ?ProtectionDecision $protection = null,
        public ?string $defaultValue = null,
        public string $moduleScope = '',
    ) {}

    public function isRejected(): bool
    {
        return $this->status === self::REJECTED;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'resource_key' => $this->key,
            'locale_code' => $this->locale->value,
            'value' => $this->value,
            'status' => $this->status,
            'reason' => $this->reason,
            'errors' => $this->errors,
            'fiscal_protection_mode' => $this->protection?->mode?->clientName(),
            'protection_reason_key' => $this->protection?->reasonKey,
            'module_scope' => $this->moduleScope,
        ];
    }
}
