<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\ValueObjects;

use Modules\MasterDataManagement\Domain\Enums\RegistryQueryType;
use Modules\MasterDataManagement\Domain\Enums\RegistryScope;
use Modules\MasterDataManagement\Domain\Validators\ItalianFiscalCodeValidator;
use Modules\MasterDataManagement\Domain\Validators\ItalianVatValidator;
use Modules\MasterDataManagement\Domain\Validators\SwissUidValidator;

/**
 * A classified registry search: what the user typed, what kind of key it is and which registries it is allowed to reach.
 */
final readonly class RegistryLookupQuery
{
    private const array EU_COUNTRIES = ['AT', 'BE', 'BG', 'CY', 'CZ', 'DE', 'DK', 'EE', 'EL', 'ES', 'FI', 'FR', 'HR', 'HU', 'IE', 'IT', 'LT', 'LU', 'LV', 'MT', 'NL', 'PL', 'PT', 'RO', 'SE', 'SI', 'SK', 'XI'];

    /**
     * @param  string  $normalized  the canonical key (UID, VAT with its country prefix, fiscal code) or the trimmed free text
     */
    public function __construct(
        public string $raw,
        public RegistryQueryType $type,
        public string $normalized,
        public RegistryScope $scope = RegistryScope::Auto,
        public ?string $country = null,
        public ?string $canton = null,
        public int $limit = 10,
    ) {}

    /**
     * Detects the type of the text: Swiss UID (with or without a VAT suffix), VAT number (EU country prefix), Italian fiscal code or a company name.
     */
    public static function detect(string $text, RegistryScope $scope = RegistryScope::Auto, ?string $country = null, ?string $canton = null, int $limit = 10): self
    {
        $raw = trim($text);
        $country = $country !== null && $country !== '' ? strtoupper($country) : null;
        $compact = strtoupper((string) preg_replace('/[\s.\-]/', '', $raw));

        if (SwissUidValidator::looksLikeUid($raw)) {
            $uid = SwissUidValidator::normalize($raw);

            return new self($raw, RegistryQueryType::SwissUid, $uid ?? $raw, $scope, 'CH', $canton, $limit);
        }

        if (preg_match('/^([A-Z]{2})([A-Z0-9+*]{2,12})$/', $compact, $match) === 1 && in_array($match[1], self::EU_COUNTRIES, true) && preg_match_all('/\d/', $match[2]) >= 5) {
            return new self($raw, RegistryQueryType::Vat, $compact, $scope, $match[1], $canton, $limit);
        }

        if (ItalianFiscalCodeValidator::looksLikeFiscalCode($raw)) {
            return new self($raw, RegistryQueryType::TaxCode, $compact, $scope, 'IT', $canton, $limit);
        }

        if (preg_match('/^\d{11}$/', $compact) === 1 && ($country === 'IT' || $country === null)) {
            $type = ItalianVatValidator::isValid($compact) ? RegistryQueryType::Vat : RegistryQueryType::TaxCode;

            return new self($raw, $type, $type === RegistryQueryType::Vat ? 'IT'.$compact : $compact, $scope, 'IT', $canton, $limit);
        }

        return new self($raw, RegistryQueryType::CompanyName, $raw, $scope, $country, $canton, $limit);
    }

    /**
     * Whether the registry of the country is inside the scope chosen by the user.
     */
    public function allowsCountry(string $registryCountry): bool
    {
        return match ($this->scope) {
            RegistryScope::Auto => true,
            RegistryScope::Switzerland => $registryCountry === 'CH',
            RegistryScope::Italy => $registryCountry === 'IT',
            RegistryScope::EuVies => $registryCountry === 'EU',
        };
    }

    public function cacheKey(): string
    {
        return hash('sha256', implode('|', [$this->type->value, mb_strtolower($this->normalized), $this->scope->value, (string) $this->country, (string) $this->canton, $this->limit]));
    }
}
