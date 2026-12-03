<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Strategies;

use Modules\CollectionRemittances\Domain\Data\GeneratedArtifact;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AssifactCessionXml;
use Modules\CollectionRemittances\Domain\Services\BankingIdentifiers;
use Modules\CollectionRemittances\Domain\Services\CbiRiBaFile;
use Modules\CollectionRemittances\Domain\Services\FatturaPaCessionNotice;
use Modules\CollectionRemittances\Domain\Services\Iso20022ReturnParser;
use Modules\CollectionRemittances\Domain\Services\Pain008File;

/**
 * Italy: CBI Ri.Ba. flat file with its unpaid flow, SEPA Direct Debit (pain.008, Core and B2B) with the camt.054 / pain.002 answers, and the
 * invoice advance and factoring (Law 52/1991) with the Assifact cession flow and the FatturaPA cession notice.
 */
final readonly class ItCbiRiBaSepaSddAssifactStrategy implements IBankingCollectionStrategy
{
    public function __construct(
        private CbiRiBaFile $riba = new CbiRiBaFile,
        private Pain008File $pain008 = new Pain008File,
        private AssifactCessionXml $assifact = new AssifactCessionXml,
        private FatturaPaCessionNotice $fatturaPa = new FatturaPaCessionNotice,
        private Iso20022ReturnParser $isoParser = new Iso20022ReturnParser,
    ) {}

    public function country(): string
    {
        return 'IT';
    }

    public function supports(BatchType $type): bool
    {
        return in_array($type, [BatchType::CBI_RIBA, BatchType::SEPA_SDD_PAIN_008, BatchType::INVOICE_ADVANCE_SBF, BatchType::FACTORING_PRO_SOLUTO, BatchType::FACTORING_PRO_SOLVENDO], true);
    }

    public function lineErrors(BatchType $type, RemittanceLine $line): array
    {
        $errors = [];

        if ($type === BatchType::CBI_RIBA) {
            if ($line->debtorAbi === null || $line->debtorCab === null || ! preg_match('/^\d{5}$/', $line->debtorAbi) || ! preg_match('/^\d{5}$/', $line->debtorCab)) {
                $errors[] = 'missing_debtor_bank_coordinates';
            }

            if ($line->debtorFiscalId === '') {
                $errors[] = 'missing_debtor_fiscal_id';
            }
        } elseif ($type === BatchType::SEPA_SDD_PAIN_008) {
            if ($line->scheme === null || ! $line->scheme->isSepa()) {
                $errors[] = 'scheme_not_sepa';
            }

            if ($line->mandateReference === null) {
                $errors[] = 'missing_active_mandate';
            }

            if (! BankingIdentifiers::isValidIban($line->debtorIban)) {
                $errors[] = 'invalid_debtor_iban';
            }
        } elseif ($line->debtorFiscalId === '') {
            $errors[] = 'missing_debtor_fiscal_id';
        }

        return $errors;
    }

    public function generate(RemittanceContext $context, array $lines): array
    {
        $stamp = str_pad((string) $context->batchNumber, 6, '0', STR_PAD_LEFT);

        return match ($context->batchType) {
            BatchType::CBI_RIBA => [new GeneratedArtifact('main', "RIBA_{$stamp}.txt", $this->riba->generate($context, $lines), 'text/plain')],
            BatchType::SEPA_SDD_PAIN_008 => [new GeneratedArtifact('main', "SDD_{$stamp}.xml", $this->pain008->generate($context, $lines), 'application/xml')],
            BatchType::INVOICE_ADVANCE_SBF => [new GeneratedArtifact('assifact', "ASSIFACT_{$stamp}.xml", $this->assifact->generate($context, $lines), 'application/xml')],
            BatchType::FACTORING_PRO_SOLUTO, BatchType::FACTORING_PRO_SOLVENDO => [
                new GeneratedArtifact('assifact', "ASSIFACT_{$stamp}.xml", $this->assifact->generate($context, $lines), 'application/xml'),
                new GeneratedArtifact('fatturapa_cession', "CESSIONE_FATTURAPA_{$stamp}.xml", $this->fatturaPa->generate($context, $lines), 'application/xml'),
            ],
            default => throw CollectionException::because('unsupported_batch_for_country', ['country' => 'IT', 'type' => $context->batchType->value]),
        };
    }

    public function returnFormats(): array
    {
        return ['cbi', 'camt054', 'pain002'];
    }

    public function parseReturns(string $format, string $content): array
    {
        return match ($format) {
            'cbi' => $this->riba->parseReturns($content),
            'camt054', 'pain002' => $this->isoParser->parse($content),
            default => throw CollectionException::because('unsupported_return_format', ['format' => $format]),
        };
    }
}
