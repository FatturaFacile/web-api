<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Rules;

use Closure;
use Illuminate\Contracts\Validation\ValidationRule;
use Modules\PublicAdministration\Application\Services\PaDictionary;
use Modules\PublicAdministration\Domain\Services\PaCodeValidator;

/**
 * Formal validation of a code of the public administration invoicing: `cig` (10 characters), `cup` (15 characters), `ipa` (Codice Univoco Ufficio, 6
 * characters) or `nso_endpoint` (PEPPOL scheme and identifier). The message is the text of the translation seeders (PA.ERR.<kind>_invalid).
 */
final class ValidPaCode implements ValidationRule
{
    public function __construct(private readonly string $kind) {}

    public function validate(string $attribute, mixed $value, Closure $fail): void
    {
        if ($value === null || $value === '') {
            return;
        }

        $code = (string) $value;
        $valid = match ($this->kind) {
            'cig' => PaCodeValidator::isValidCig($code),
            'cup' => PaCodeValidator::isValidCup($code),
            'ipa' => PaCodeValidator::isValidIpaCode($code),
            'nso_endpoint' => PaCodeValidator::isValidNsoEndpoint($code),
            default => false,
        };

        if (! $valid) {
            $fail(app(PaDictionary::class)->error($this->kind.'_invalid', ['code' => $code]));
        }
    }
}
