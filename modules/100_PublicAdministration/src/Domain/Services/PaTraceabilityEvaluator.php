<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Services;

use Modules\PublicAdministration\Domain\Enums\CigExemptionReason;
use Modules\PublicAdministration\Domain\ValueObjects\PaIssue;

/**
 * The financial traceability rule of L. 136/2010 for an invoice to a public administration: every line carries a valid CIG and a valid CUP, its own or
 * the one of the document header, unless a statutory exemption reason is recorded. A code that is stated must always be formally valid.
 */
final class PaTraceabilityEvaluator
{
    /**
     * @param  list<array{cig: ?string, cup: ?string}>  $lines  the lines of the document in order
     * @return list<PaIssue>
     */
    public function evaluate(?string $headerCig, ?string $headerCup, ?string $exemptionReason, array $lines, bool $requireCup = true): array
    {
        $issues = [];
        $exempt = false;

        if (! PaCodeValidator::isBlank($exemptionReason)) {
            if (CigExemptionReason::tryFrom((string) $exemptionReason) === null) {
                $issues[] = new PaIssue('cig_exemption_invalid', 'pa_cig_exemption_reason');
            } else {
                $exempt = true;
            }
        }

        foreach ([['pa_cig', $headerCig, 'cig'], ['pa_cup', $headerCup, 'cup']] as [$field, $value, $kind]) {
            if (! PaCodeValidator::isBlank($value) && ! $this->valid($kind, (string) $value)) {
                $issues[] = new PaIssue($kind.'_invalid', $field, null, ['code' => PaCodeValidator::normalize($value)]);
            }
        }

        foreach ($lines as $index => $line) {
            foreach ([['cig', $line['cig'] ?? null], ['cup', $line['cup'] ?? null]] as [$kind, $value]) {
                if (! PaCodeValidator::isBlank($value) && ! $this->valid($kind, (string) $value)) {
                    $issues[] = new PaIssue($kind.'_invalid', 'items.'.$index.'.pa_'.$kind, $index + 1, ['code' => PaCodeValidator::normalize($value)]);
                }
            }
        }

        if ($exempt) {
            return $issues;
        }

        $headerHasCig = ! PaCodeValidator::isBlank($headerCig);
        $headerHasCup = ! PaCodeValidator::isBlank($headerCup);

        if (! $headerHasCig && ! $this->everyLineHas($lines, 'cig')) {
            $issues[] = new PaIssue('cig_missing', 'pa_cig', $this->firstLineWithout($lines, 'cig'));
        }

        if ($requireCup && ! $headerHasCup && ! $this->everyLineHas($lines, 'cup')) {
            $issues[] = new PaIssue('cup_missing', 'pa_cup', $this->firstLineWithout($lines, 'cup'));
        }

        return $issues;
    }

    private function valid(string $kind, string $value): bool
    {
        return $kind === 'cig' ? PaCodeValidator::isValidCig($value) : PaCodeValidator::isValidCup($value);
    }

    /**
     * @param  list<array{cig: ?string, cup: ?string}>  $lines
     */
    private function everyLineHas(array $lines, string $kind): bool
    {
        if ($lines === []) {
            return false;
        }

        return $this->firstLineWithout($lines, $kind) === null;
    }

    /**
     * @param  list<array{cig: ?string, cup: ?string}>  $lines
     */
    private function firstLineWithout(array $lines, string $kind): ?int
    {
        foreach ($lines as $index => $line) {
            if (PaCodeValidator::isBlank($line[$kind] ?? null)) {
                return $index + 1;
            }
        }

        return null;
    }
}
