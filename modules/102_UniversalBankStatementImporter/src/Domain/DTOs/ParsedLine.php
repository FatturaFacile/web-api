<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\DTOs;

/**
 * One normalized movement read from a statement. Amounts are decimal strings (never floats); `amount` is signed (credit positive) and is the
 * amount booked on the account, so a fee withheld by the provider is kept apart in `feeAmount` (a positive number) and the gross is amount + fee.
 */
final readonly class ParsedLine
{
    /**
     * @param  array<string, mixed>  $structuredRemittance  Parsed SEPA tags, QR / SCOR references and provider specific codes.
     * @param  array<string, mixed>  $raw  The source record (fields of the MT940 block, the CSV row...).
     * @param  list<string>  $errors  Reasons the row could not be fully read (it is then reported but never imported).
     */
    public function __construct(
        public int $lineNumber,
        public string $bookingDate,
        public string $valueDate,
        public string $amount,
        public string $currency,
        public ?string $originalAmount = null,
        public ?string $originalCurrency = null,
        public ?string $exchangeRate = null,
        public ?string $feeAmount = null,
        public string $description = '',
        public array $structuredRemittance = [],
        public ?string $externalTxRef = null,
        public ?string $counterpartyName = null,
        public ?string $counterpartyIban = null,
        public array $raw = [],
        public array $errors = [],
    ) {}

    public function isCredit(): bool
    {
        return bccomp($this->amount, '0', 4) >= 0;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'line_number' => $this->lineNumber,
            'booking_date' => $this->bookingDate,
            'value_date' => $this->valueDate,
            'amount' => $this->amount,
            'currency' => $this->currency,
            'original_amount' => $this->originalAmount,
            'original_currency' => $this->originalCurrency,
            'exchange_rate' => $this->exchangeRate,
            'fee_amount' => $this->feeAmount,
            'description' => $this->description,
            'structured_remittance' => $this->structuredRemittance,
            'external_tx_ref' => $this->externalTxRef,
            'counterparty_name' => $this->counterpartyName,
            'counterparty_iban' => $this->counterpartyIban,
            'errors' => $this->errors,
        ];
    }
}
