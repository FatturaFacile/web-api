<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

/**
 * The tax treatment a strategy resolved for a line: the code that goes on the document (and the code the rate was read from when the two differ, as for
 * OSS and the Swiss mail-order regime), the allocated lines, the Natura / ESTV ciphers, the invoice wording and the handling flags.
 */
final readonly class TaxTreatment
{
    /**
     * @param  list<string>  $flags
     * @param  list<string>  $warnings  codes translated as TAXENG.WARN.<code>
     * @param  list<string>  $notes  codes translated as TAXENG.NOTE.<code>
     * @param  array<string, string>  $legalWordings  mandatory invoice wording by locale
     */
    public function __construct(
        public RuleMatch $match,
        public string $regime,
        public VatCodeData $vatCode,
        public VatCodeData $rateVatCode,
        public ProRataResult $proRata,
        public ?string $sdiNaturaCode,
        public ?string $estvFormCode,
        public array $legalWordings,
        public array $flags,
        public array $warnings,
        public array $notes,
        public string $destinationCountry,
    ) {}

    /**
     * A copy with more flags, warnings and notes (duplicates dropped).
     *
     * @param  list<string>  $flags
     * @param  list<string>  $warnings
     * @param  list<string>  $notes
     */
    public function withExtras(array $flags = [], array $warnings = [], array $notes = []): self
    {
        return new self(
            $this->match,
            $this->regime,
            $this->vatCode,
            $this->rateVatCode,
            $this->proRata,
            $this->sdiNaturaCode,
            $this->estvFormCode,
            $this->legalWordings,
            array_values(array_unique([...$this->flags, ...$flags])),
            array_values(array_unique([...$this->warnings, ...$warnings])),
            array_values(array_unique([...$this->notes, ...$notes])),
            $this->destinationCountry,
        );
    }

    public function hasFlag(string $flag): bool
    {
        return in_array($flag, $this->flags, true);
    }
}
