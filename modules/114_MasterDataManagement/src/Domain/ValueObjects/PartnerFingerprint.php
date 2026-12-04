<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\ValueObjects;

use Modules\MasterDataManagement\Domain\Services\NameNormalizer;
use Modules\MasterDataManagement\Domain\Services\PartnerKeyNormalizer;
use Modules\MasterDataManagement\Domain\Services\PhoneticEncoder;

/**
 * The comparison keys of a partner (stored or about to be saved): normalised name, phonetic key, identifier set, tax code, IBAN blind index,
 * phone and mailbox domain.
 */
final readonly class PartnerFingerprint
{
    /**
     * @param  list<string>  $identifiers  normalised VAT numbers and UIDs
     */
    public function __construct(
        public string $normalizedName,
        public string $phoneticCode,
        public array $identifiers,
        public ?string $taxCode,
        public ?string $ibanIndex,
        public ?string $phone,
        public ?string $emailDomain,
    ) {}

    /**
     * @param  array<string, mixed>  $data  contact attributes (company_name, first_name, last_name, vat_number, uid_number, fiscal_code, email, phone)
     */
    public static function fromAttributes(array $data, ?string $ibanIndex = null): self
    {
        $company = trim((string) ($data['company_name'] ?? ''));
        $name = $company !== '' ? $company : trim(((string) ($data['first_name'] ?? '')).' '.((string) ($data['last_name'] ?? '')));
        $normalized = NameNormalizer::normalize($name);

        $identifiers = [];
        foreach (['vat_number', 'uid_number'] as $field) {
            $key = PartnerKeyNormalizer::vat(isset($data[$field]) ? (string) $data[$field] : null);
            if ($key !== null) {
                $identifiers[] = $key;
            }
        }

        return new self(
            $normalized,
            PhoneticEncoder::encode($normalized),
            array_values(array_unique($identifiers)),
            PartnerKeyNormalizer::taxCode(isset($data['fiscal_code']) ? (string) $data['fiscal_code'] : null),
            $ibanIndex,
            PartnerKeyNormalizer::phone(isset($data['phone']) ? (string) $data['phone'] : null),
            PartnerKeyNormalizer::emailDomain(isset($data['email']) ? (string) $data['email'] : null),
        );
    }
}
