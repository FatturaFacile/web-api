<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Rules;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;

/**
 * The fields of a movement a rule can read: the text the pattern runs on and the numbers the conditions compare.
 */
final readonly class RuleSubject
{
    /**
     * @param  array<string, mixed>  $structuredRemittance
     */
    public function __construct(
        public string $description,
        public ?string $reference,
        public ?string $counterpartyName,
        public ?string $counterpartyIban,
        public string $amount,
        public string $currency,
        public ?string $feeAmount = null,
        public array $structuredRemittance = [],
    ) {}

    public static function fromLine(ParsedLine $line): self
    {
        return new self(
            $line->description, $line->externalTxRef, $line->counterpartyName, $line->counterpartyIban, $line->amount, $line->currency,
            $line->feeAmount, $line->structuredRemittance,
        );
    }

    /**
     * @param  array<string, mixed>  $data  A sample line of the rule tester (description, reference, counterparty_name, counterparty_iban, amount, currency).
     */
    public static function fromArray(array $data): self
    {
        return new self(
            (string) ($data['description'] ?? ''),
            isset($data['reference']) ? (string) $data['reference'] : null,
            isset($data['counterparty_name']) ? (string) $data['counterparty_name'] : null,
            isset($data['counterparty_iban']) ? (string) $data['counterparty_iban'] : null,
            isset($data['amount']) && is_numeric($data['amount']) ? (string) $data['amount'] : '0',
            strtoupper((string) ($data['currency'] ?? '')),
            isset($data['fee_amount']) && is_numeric($data['fee_amount']) ? (string) $data['fee_amount'] : null,
            (array) ($data['structured_remittance'] ?? []),
        );
    }

    public function text(MatchField $field): string
    {
        return match ($field) {
            MatchField::DESCRIPTION => $this->description,
            MatchField::REFERENCE => $this->referenceText(),
            MatchField::COUNTERPARTY_NAME => (string) $this->counterpartyName,
            MatchField::COUNTERPARTY_IBAN => (string) $this->counterpartyIban,
            MatchField::ANY => implode(' | ', array_filter([$this->description, $this->referenceText(), $this->counterpartyName, $this->counterpartyIban], static fn (?string $part): bool => $part !== null && $part !== '')),
        };
    }

    private function referenceText(): string
    {
        $parts = [(string) $this->reference];

        foreach (['customer_reference', 'bank_reference'] as $key) {
            if (isset($this->structuredRemittance[$key]) && is_string($this->structuredRemittance[$key])) {
                $parts[] = $this->structuredRemittance[$key];
            }
        }

        foreach ((array) ($this->structuredRemittance['tags'] ?? []) as $tag => $value) {
            if (in_array($tag, ['EREF', 'KREF', 'MREF', 'CRED', 'BREF', 'RREF'], true) && is_string($value)) {
                $parts[] = $value;
            }
        }

        return trim(implode(' ', array_filter($parts, static fn (string $part): bool => $part !== '')));
    }
}
