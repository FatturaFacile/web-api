<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Strategies;

/**
 * Jurisdiction specific rules for paying taxes: Italy (F24, offsets, ravvedimento operoso) and Switzerland (IFD, cantonal, ESTV and Verrechnungssteuer
 * installments). One strategy per country keeps the application services free of `if country` branches.
 */
interface ITaxPaymentComplianceStrategy
{
    /** ISO 3166 alpha-2 code of the jurisdiction. */
    public function country(): string;

    /**
     * Export formats the strategy can produce.
     *
     * @return list<string>
     */
    public function exportFormats(): array;

    /**
     * Compliance checks of a payable (the F24 delegation or the installment schedule); an empty list means compliant.
     *
     * @param  array<string, mixed>  $subject
     * @return list<array{path: string, code: string, params: array<string, string|int>}>
     */
    public function checkCompliance(array $subject): array;

    /**
     * Cost of paying late: reduced penalty and interest in Italy, default interest in Switzerland. Amounts are decimal strings.
     *
     * @param  array<string, mixed>  $input
     * @return array<string, mixed>
     */
    public function latePaymentCost(array $input): array;

    /**
     * Produces a payment file of a stored payable.
     *
     * @param  array<string, mixed>  $options
     * @return array{content: string, file_name: string, mime: string}
     */
    public function export(string $subjectId, string $format, array $options = []): array;
}
