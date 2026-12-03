<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;

/**
 * The readers of the engine, one per family of formats.
 */
final class ParserRegistry
{
    /** @var list<BankStatementParserInterface> */
    private array $parsers;

    public function __construct(Mt940Parser $mt940, Bai2Parser $bai2, OfxQifParser $ofxQif, TabularStatementParser $tabular)
    {
        $this->parsers = [$mt940, $bai2, $ofxQif, $tabular];
    }

    /**
     * @throws StatementParseException when no reader handles the format
     */
    public function for(FileFormat $format): BankStatementParserInterface
    {
        foreach ($this->parsers as $parser) {
            if ($parser->supports($format)) {
                return $parser;
            }
        }

        throw new StatementParseException('format_unsupported', ['format' => $format->value]);
    }
}
