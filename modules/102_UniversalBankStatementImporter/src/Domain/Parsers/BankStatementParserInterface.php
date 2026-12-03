<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

/**
 * A reader of one statement file format. A file may hold several statements (MT940 messages, BAI2 accounts, OFX statement responses).
 */
interface BankStatementParserInterface
{
    public function supports(FileFormat $format): bool;

    /**
     * @return list<ParsedStatement>
     *
     * @throws StatementParseException when the file is not readable in this format
     */
    public function parse(string $content, ParserContext $context): array;
}
