<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Commands;

/**
 * Generation of the declaration of conformity (EU MDR 2017/745 or PPE 2016/425), the UDI labels and the multilingual filter leaflet of a model.
 */
final readonly class GenerateEyewearComplianceDocumentsCommand
{
    public function __construct(
        public string $modelId,
        public ?string $issuedOn = null,
        public ?array $locales = null,
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId = null): self
    {
        return new self(
            modelId: (string) $data['model_id'],
            issuedOn: isset($data['issued_on']) && $data['issued_on'] !== '' ? (string) $data['issued_on'] : null,
            locales: isset($data['locales']) && is_array($data['locales']) && $data['locales'] !== [] ? array_values(array_map('strval', $data['locales'])) : null,
            userId: $userId,
        );
    }
}
