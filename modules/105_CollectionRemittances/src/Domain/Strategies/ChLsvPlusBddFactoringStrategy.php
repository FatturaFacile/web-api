<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Strategies;

use Modules\CollectionRemittances\Domain\Data\GeneratedArtifact;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\BankingIdentifiers;
use Modules\CollectionRemittances\Domain\Services\Iso20022ReturnParser;
use Modules\CollectionRemittances\Domain\Services\LsvBddFile;
use Modules\CollectionRemittances\Domain\Services\QrrReference;
use Modules\CollectionRemittances\Domain\Services\SwissCessionBordereau;

/**
 * Switzerland: SIX LSV+ and PostFinance BDD collection files (QR / ESR references with the modulo 10 recursive check digit, CHF and EUR) with
 * their rejection files, camt.054 / pain.002 answers, and the assignment of claims under Art. 164 ff. CO for the invoice advance and the factoring.
 */
final readonly class ChLsvPlusBddFactoringStrategy implements IBankingCollectionStrategy
{
    public function __construct(
        private LsvBddFile $lsv = new LsvBddFile,
        private SwissCessionBordereau $bordereau = new SwissCessionBordereau,
        private Iso20022ReturnParser $isoParser = new Iso20022ReturnParser,
    ) {}

    public function country(): string
    {
        return 'CH';
    }

    public function supports(BatchType $type): bool
    {
        return in_array($type, [BatchType::CH_LSV_PLUS, BatchType::CH_POSTFINANCE_BDD, BatchType::INVOICE_ADVANCE_SBF, BatchType::FACTORING_PRO_SOLUTO, BatchType::FACTORING_PRO_SOLVENDO], true);
    }

    public function lineErrors(BatchType $type, RemittanceLine $line): array
    {
        $errors = [];

        if ($type === BatchType::CH_LSV_PLUS || $type === BatchType::CH_POSTFINANCE_BDD) {
            if ($line->mandateReference === null) {
                $errors[] = 'missing_active_mandate';
            }

            if (! BankingIdentifiers::isValidIban($line->debtorIban) || BankingIdentifiers::swissClearingFromIban($line->debtorIban) === null) {
                $errors[] = 'invalid_debtor_iban';
            }

            if ($line->qrrReference === null || ! QrrReference::isValid($line->qrrReference)) {
                $errors[] = 'invalid_qrr_reference';
            }
        }

        return $errors;
    }

    public function generate(RemittanceContext $context, array $lines): array
    {
        $stamp = str_pad((string) $context->batchNumber, 6, '0', STR_PAD_LEFT);

        return match ($context->batchType) {
            BatchType::CH_LSV_PLUS => [new GeneratedArtifact('main', "LSV_{$stamp}.txt", $this->lsv->generate($context, $lines), 'text/plain')],
            BatchType::CH_POSTFINANCE_BDD => [new GeneratedArtifact('main', "BDD_{$stamp}.txt", $this->lsv->generate($context, $lines), 'text/plain')],
            BatchType::INVOICE_ADVANCE_SBF, BatchType::FACTORING_PRO_SOLUTO, BatchType::FACTORING_PRO_SOLVENDO => [
                new GeneratedArtifact('cession_bordereau', "CESSION_{$stamp}.txt", $this->bordereau->generate($context, $lines), 'text/plain'),
            ],
            default => throw CollectionException::because('unsupported_batch_for_country', ['country' => 'CH', 'type' => $context->batchType->value]),
        };
    }

    public function returnFormats(): array
    {
        return ['lsv', 'camt054', 'pain002'];
    }

    public function parseReturns(string $format, string $content): array
    {
        return match ($format) {
            'lsv' => $this->lsv->parseReturns($content),
            'camt054', 'pain002' => $this->isoParser->parse($content),
            default => throw CollectionException::because('unsupported_return_format', ['format' => $format]),
        };
    }
}
