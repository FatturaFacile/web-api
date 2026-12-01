<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Support;

/**
 * Name, tax identifiers, seat and bank details of one party of a self-billed document, as the document prints them.
 */
final readonly class SelfBillingParty
{
    public function __construct(
        public string $name,
        public ?string $firstName,
        public ?string $lastName,
        public ?string $vatNumber,
        public ?string $fiscalCode,
        public ?string $uid,
        public ?string $street,
        public ?string $postalCode,
        public ?string $city,
        public ?string $province,
        public string $country,
        public ?string $iban,
        public ?string $qrIban,
        public ?string $email,
        public ?string $language,
        public ?string $sdiCode = null,
        public ?string $pec = null,
    ) {}

    public function isPerson(): bool
    {
        return $this->firstName !== null && $this->lastName !== null && $this->firstName !== '' && $this->lastName !== '';
    }

    /**
     * @return array<string, string|null>
     */
    public function toArray(): array
    {
        return [
            'name' => $this->name,
            'vat_number' => $this->vatNumber,
            'fiscal_code' => $this->fiscalCode,
            'uid' => $this->uid,
            'street' => $this->street,
            'postal_code' => $this->postalCode,
            'city' => $this->city,
            'province' => $this->province,
            'country' => $this->country,
            'iban' => $this->iban,
            'qr_iban' => $this->qrIban,
            'email' => $this->email,
        ];
    }
}
