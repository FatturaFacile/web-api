<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Services;

use Modules\PublicAdministration\Domain\Enums\PaReferenceBlock;
use Modules\PublicAdministration\Domain\ValueObjects\NsoTriplet;

/**
 * Plans the reference blocks of the FatturaPA tree (2.1.2 DatiOrdineAcquisto, 2.1.3 DatiContratto, 2.1.4 DatiConvenzione, 2.1.6 DatiRicezione, all of the type
 * DatiDocumentiCorrelatiType) of a public administration invoice. A block names the lines it applies to (RiferimentoNumeroLinea) only when the CIG / CUP differ
 * between lines; an invoice linked to an NSO order gets one block per order line, with the triplet of the order and the line identifier (NumItem).
 */
final class PaReferenceBlockPlanner
{
    private const array ELEMENTS = [
        'order' => 'DatiOrdineAcquisto',
        'contract' => 'DatiContratto',
        'convention' => 'DatiConvenzione',
        'receipt' => 'DatiRicezione',
    ];

    /**
     * @param  list<array{cig: ?string, cup: ?string, nso_line_id: ?string}>  $lines  the lines of the invoice in order (number 1 is the first)
     * @return list<array{element: string, fields: list<array{0: string, 1: string}>}> the blocks in the order of the schema; the fields in the order of the
     *                                                                                 type: RiferimentoNumeroLinea (repeated), IdDocumento, Data, NumItem, CodiceCommessaConvenzione, CodiceCUP, CodiceCIG
     */
    public function plan(?PaReferenceBlock $block, ?string $referenceId, ?string $referenceDate, ?string $headerCig, ?string $headerCup, array $lines, ?NsoTriplet $nso = null): array
    {
        $groups = [];

        foreach ($lines as $index => $line) {
            $cig = $this->code($line['cig'] ?? null) ?? $this->code($headerCig);
            $cup = $this->code($line['cup'] ?? null) ?? $this->code($headerCup);
            $item = $nso !== null ? $this->trim($line['nso_line_id'] ?? null, 20) : null;
            $key = ($item ?? '').'|'.($cig ?? '').'|'.($cup ?? '');
            $groups[$key] ??= ['cig' => $cig, 'cup' => $cup, 'item' => $item, 'lines' => []];
            $groups[$key]['lines'][] = $index + 1;
        }

        if ($groups === []) {
            $groups['||'] = ['cig' => $this->code($headerCig), 'cup' => $this->code($headerCup), 'item' => null, 'lines' => []];
        }

        $element = self::ELEMENTS[($nso !== null ? PaReferenceBlock::Order : ($block ?? PaReferenceBlock::Contract))->value];
        $id = $nso !== null ? $nso->orderId : $this->trim($referenceId, 20);
        $date = $nso !== null ? $nso->issueDate : $this->trim($referenceDate, 10);
        $allLines = count($lines);
        $blocks = [];

        foreach ($groups as $group) {
            $identifier = $this->trim($id ?? $group['cig'] ?? $group['cup'], 20);

            if ($identifier === null || ($group['cig'] === null && $group['cup'] === null && $id === null)) {
                continue;
            }

            $fields = [];

            if ($nso !== null || count($groups) > 1 || count($group['lines']) < $allLines) {
                foreach ($group['lines'] as $number) {
                    $fields[] = ['RiferimentoNumeroLinea', (string) $number];
                }
            }

            $fields[] = ['IdDocumento', $identifier];

            if ($date !== null) {
                $fields[] = ['Data', $date];
            }

            if ($group['item'] !== null) {
                $fields[] = ['NumItem', $group['item']];
            }

            $agreement = $nso?->agreementCode();

            if ($agreement !== null) {
                $fields[] = ['CodiceCommessaConvenzione', $agreement];
            }

            if ($group['cup'] !== null) {
                $fields[] = ['CodiceCUP', $group['cup']];
            }

            if ($group['cig'] !== null) {
                $fields[] = ['CodiceCIG', $group['cig']];
            }

            $blocks[] = ['element' => $element, 'fields' => $fields];
        }

        return $blocks;
    }

    private function code(?string $value): ?string
    {
        $code = PaCodeValidator::normalize($value);

        return $code === '' ? null : $code;
    }

    private function trim(?string $value, int $length): ?string
    {
        $value = trim((string) $value);

        return $value === '' ? null : mb_substr($value, 0, $length);
    }
}
