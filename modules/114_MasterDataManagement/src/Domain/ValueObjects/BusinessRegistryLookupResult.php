<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\ValueObjects;

use Modules\MasterDataManagement\Domain\Enums\LegalForm;
use Modules\MasterDataManagement\Domain\Enums\RegistrySource;
use Modules\MasterDataManagement\Domain\Enums\VatActiveStatus;

/**
 * One company as certified by an official registry (ZEFIX / UID-Register, Registro Imprese / INI-PEC or EU VIES), normalised to the
 * shape the partner master data uses.
 */
final readonly class BusinessRegistryLookupResult
{
    public function __construct(
        public RegistrySource $registrySource,
        public string $legalName,
        public ?string $uidCheNumber = null,
        public ?string $italianVatNumber = null,
        public ?string $taxCodeCodiceFiscale = null,
        public ?string $reaNumberAndProvince = null,
        public ?string $shareCapital = null,
        public LegalForm $legalForm = LegalForm::Other,
        public VatActiveStatus $vatActiveStatus = VatActiveStatus::Unknown,
        public ?string $sdiRecipientCode7 = null,
        public ?string $pecAddress = null,
        public RegisteredAddress $registeredAddress = new RegisteredAddress,
        public float $relevance = 0.0,
        public ?string $euVatNumber = null,
    ) {}

    public function withRelevance(float $relevance): self
    {
        return new self(
            $this->registrySource, $this->legalName, $this->uidCheNumber, $this->italianVatNumber, $this->taxCodeCodiceFiscale,
            $this->reaNumberAndProvince, $this->shareCapital, $this->legalForm, $this->vatActiveStatus, $this->sdiRecipientCode7,
            $this->pecAddress, $this->registeredAddress, $relevance, $this->euVatNumber,
        );
    }

    /**
     * Merges the information of another result for the same company (for instance VIES validity into the Registro Imprese record).
     * Values already present win; the other result only fills the gaps.
     */
    public function enrichedWith(self $other): self
    {
        $status = $this->vatActiveStatus === VatActiveStatus::Unknown ? $other->vatActiveStatus : $this->vatActiveStatus;

        return new self(
            $this->registrySource,
            $this->legalName !== '' ? $this->legalName : $other->legalName,
            $this->uidCheNumber ?? $other->uidCheNumber,
            $this->italianVatNumber ?? $other->italianVatNumber,
            $this->taxCodeCodiceFiscale ?? $other->taxCodeCodiceFiscale,
            $this->reaNumberAndProvince ?? $other->reaNumberAndProvince,
            $this->shareCapital ?? $other->shareCapital,
            $this->legalForm === LegalForm::Other ? $other->legalForm : $this->legalForm,
            $status,
            $this->sdiRecipientCode7 ?? $other->sdiRecipientCode7,
            $this->pecAddress ?? $other->pecAddress,
            $other->registeredAddress->completeness() > $this->registeredAddress->completeness() ? $other->registeredAddress : $this->registeredAddress,
            max($this->relevance, $other->relevance),
            $this->euVatNumber ?? $other->euVatNumber,
        );
    }

    /**
     * Identity used to collapse the same company returned by several registries.
     */
    public function identityKey(): string
    {
        $key = $this->uidCheNumber ?? $this->italianVatNumber ?? $this->euVatNumber ?? $this->taxCodeCodiceFiscale;

        return $key !== null ? strtoupper((string) preg_replace('/[^A-Za-z0-9]/', '', $key)) : 'name:'.mb_strtolower($this->legalName);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'registry_source' => $this->registrySource->value,
            'legal_name' => $this->legalName,
            'uid_che_number' => $this->uidCheNumber,
            'italian_vat_number' => $this->italianVatNumber,
            'eu_vat_number' => $this->euVatNumber,
            'tax_code_codice_fiscale' => $this->taxCodeCodiceFiscale,
            'rea_number_and_province' => $this->reaNumberAndProvince,
            'share_capital' => $this->shareCapital,
            'legal_form' => $this->legalForm->value,
            'vat_active_status' => $this->vatActiveStatus->value,
            'sdi_recipient_code' => $this->sdiRecipientCode7,
            'pec_address' => $this->pecAddress,
            'registered_address' => $this->registeredAddress->toArray(),
            'relevance' => round($this->relevance, 4),
        ];
    }
}
