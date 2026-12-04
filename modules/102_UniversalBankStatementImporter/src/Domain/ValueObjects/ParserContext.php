<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\ValueObjects;

/**
 * What a reader knows besides the file: the reader settings of the profile and the bank account the file is imported into (default currency, IBAN).
 */
final readonly class ParserContext
{
    public function __construct(
        public ParserConfig $config,
        public string $defaultCurrency,
        public ?string $accountIban = null,
    ) {}
}
