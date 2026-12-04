<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Dto;

use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;

/**
 * A company configuration as the API describes it (`ITConfigurationResponse`, the FR / DE / BE counterparts).
 */
final readonly class ConfigurationRecord
{
    private const array FLAG_KEYS = ['receipts', 'e_receipts', 'customer_invoice', 'supplier_invoice', 'legal_storage'];

    /**
     * @param  array<string, bool>  $flags
     * @param  array<string, mixed>|null  $address
     * @param  list<array<string, mixed>>|null  $stores
     * @param  list<array<string, mixed>>|null  $apiConfigurations
     * @param  array<string, mixed>|null  $annuaire
     */
    public function __construct(
        public OpenApiCountry $country,
        public ?string $remoteId,
        public string $fiscalId,
        public ?string $vatId,
        public string $name,
        public string $email,
        public bool $active,
        public array $flags,
        public ?array $address,
        public ?array $stores,
        public ?array $apiConfigurations,
        public ?string $receiptsTaxCode,
        public ?array $annuaire,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromApi(array $data, OpenApiCountry $country): self
    {
        $flags = [];

        foreach (self::FLAG_KEYS as $key) {
            if (array_key_exists($key, $data)) {
                $flags[$key] = (bool) $data[$key];
            }
        }

        $address = $data['merchant_address'] ?? $data['address'] ?? null;

        return new self(
            country: $country,
            remoteId: isset($data['id']) ? (string) $data['id'] : null,
            fiscalId: (string) ($data['fiscal_id'] ?? ''),
            vatId: isset($data['vat_id']) ? (string) $data['vat_id'] : null,
            name: (string) ($data['name'] ?? ''),
            email: (string) ($data['email'] ?? ''),
            active: (bool) ($data['active'] ?? true),
            flags: $flags,
            address: is_array($address) ? $address : null,
            stores: is_array($data['stores'] ?? null) ? array_values(array_filter($data['stores'], 'is_array')) : null,
            apiConfigurations: is_array($data['api_configurations'] ?? null) ? array_values(array_filter($data['api_configurations'], 'is_array')) : null,
            receiptsTaxCode: isset($data['receipts_authentication']['taxCode']) ? (string) $data['receipts_authentication']['taxCode'] : null,
            annuaire: is_array($data['annuaire'] ?? null) ? $data['annuaire'] : null,
        );
    }

    /**
     * @return array<string, mixed>
     */
    public function toAttributes(): array
    {
        return [
            'country' => $this->country->value,
            'fiscal_id' => $this->fiscalId,
            'remote_id' => $this->remoteId,
            'vat_id' => $this->vatId,
            'name' => $this->name,
            'email' => $this->email,
            'active' => $this->active,
            'flags' => $this->flags,
            'address' => $this->address,
            'stores' => $this->stores,
            'api_configurations' => $this->apiConfigurations,
            'receipts_tax_code' => $this->receiptsTaxCode,
            'annuaire' => $this->annuaire,
        ];
    }
}
