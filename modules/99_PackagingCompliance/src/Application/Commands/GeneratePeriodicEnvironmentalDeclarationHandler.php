<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Commands;

use App\Enums\InvoiceStatus;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\PackagingCompliance\Domain\Enums\DeclarationStatus;
use Modules\PackagingCompliance\Domain\Enums\PeriodType;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\Services\DeclarationAggregator;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionFact;
use Modules\PackagingCompliance\Domain\ValueObjects\DeclarationDraft;
use Modules\PackagingCompliance\Domain\ValueObjects\DeclarationLineData;
use Modules\PackagingCompliance\Models\EnvironmentalContributionEntry;
use Modules\PackagingCompliance\Models\EnvironmentalDeclaration;
use Modules\PackagingCompliance\Models\EnvironmentalDeclarationLine;

/**
 * Builds the periodic declaration (CONAI Mod. 6.1 / 6.2 / 6.5 summary / 6.10, SWICO, SENS, INOBAT, VetroSwiss) of a period from the contribution entries booked
 * on the issued invoices, as a stored draft or as an unsaved preview.
 */
final class GeneratePeriodicEnvironmentalDeclarationHandler
{
    public function __construct(private readonly DeclarationAggregator $aggregator) {}

    public function handle(GeneratePeriodicEnvironmentalDeclarationCommand $command): EnvironmentalDeclaration
    {
        $start = CarbonImmutable::parse($command->periodStart)->startOfDay();
        $end = $command->periodEnd !== null ? CarbonImmutable::parse($command->periodEnd) : $this->endOf($command->periodType, $start);

        $entries = EnvironmentalContributionEntry::query()
            ->where('scheme', $command->form->scheme()->value)
            ->whereDate('document_date', '>=', $start->toDateString())
            ->whereDate('document_date', '<=', $end->toDateString())
            // Only the documents that were issued count: a draft or a proforma is not a fiscal document yet.
            ->whereIn('document_id', SalesInvoice::query()->where('status', InvoiceStatus::Posted->value)->where('invoice_type', '!=', 'proforma')->select('id'))
            ->get();

        $facts = $entries->map(static fn (EnvironmentalContributionEntry $entry): ContributionFact => new ContributionFact(
            TariffScheme::from($entry->scheme),
            $entry->tariff_code,
            $entry->material,
            (string) $entry->weight_kg,
            (string) $entry->units,
            (string) $entry->gross_amount,
            (string) $entry->exempt_amount,
            (string) $entry->net_amount,
            (string) $entry->exempt_weight_kg,
            $entry->contact_country,
            $entry->conai_status,
            $entry->currency,
        ))->all();

        $currency = (string) ($entries->first()->currency ?? ($command->form->country() === 'CH' ? 'CHF' : 'EUR'));
        $draft = $this->aggregator->aggregate($command->form, $facts, $currency);

        return $command->persist
            ? DB::transaction(fn (): EnvironmentalDeclaration => $this->store($command, $draft, $start, $end))
            : $this->preview($command, $draft, $start, $end);
    }

    private function endOf(PeriodType $type, CarbonImmutable $start): CarbonImmutable
    {
        return match ($type) {
            PeriodType::Monthly => $start->endOfMonth()->startOfDay(),
            PeriodType::Quarterly => $start->addMonths(2)->endOfMonth()->startOfDay(),
            PeriodType::Annual => $start->addMonths(11)->endOfMonth()->startOfDay(),
        };
    }

    private function store(GeneratePeriodicEnvironmentalDeclarationCommand $command, DeclarationDraft $draft, CarbonImmutable $start, CarbonImmutable $end): EnvironmentalDeclaration
    {
        $declaration = $this->declaration($command, $draft, $start, $end);
        $declaration->created_by = $command->userId;
        $declaration->save();

        foreach ($draft->lines as $line) {
            $declaration->lines()->save($this->lineModel($line));
        }

        return $declaration->load('lines');
    }

    private function preview(GeneratePeriodicEnvironmentalDeclarationCommand $command, DeclarationDraft $draft, CarbonImmutable $start, CarbonImmutable $end): EnvironmentalDeclaration
    {
        $declaration = $this->declaration($command, $draft, $start, $end);
        $declaration->setAttribute('id', null);
        $declaration->setRelation('lines', collect(array_map(fn ($line): EnvironmentalDeclarationLine => $this->lineModel($line), $draft->lines)));

        return $declaration;
    }

    private function declaration(GeneratePeriodicEnvironmentalDeclarationCommand $command, DeclarationDraft $draft, CarbonImmutable $start, CarbonImmutable $end): EnvironmentalDeclaration
    {
        return new EnvironmentalDeclaration([
            'country_iso' => $command->form->country(),
            'period_type' => $command->periodType->value,
            'period_start' => $start->toDateString(),
            'period_end' => $end->toDateString(),
            'consortium_or_form_code' => $command->form->value,
            'total_weight_kg' => $draft->totalWeightKg,
            'total_units' => $draft->totalUnits,
            'exempt_amount' => $draft->exemptAmount,
            'total_amount' => $draft->totalAmount,
            'currency' => $draft->currency,
            'status' => DeclarationStatus::Draft->value,
        ]);
    }

    private function lineModel(DeclarationLineData $line): EnvironmentalDeclarationLine
    {
        return new EnvironmentalDeclarationLine([
            'tariff_code' => $line->tariffCode,
            'material' => $line->material,
            'total_weight_kg' => $line->totalWeightKg,
            'total_weight_tons' => $line->totalWeightTons,
            'total_units' => $line->totalUnits,
            'exempt_weight_kg' => $line->exemptWeightKg,
            'exempt_amount' => $line->exemptAmount,
            'net_weight_kg' => $line->netWeightKg,
            'net_units' => $line->netUnits,
            'contribution_amount' => $line->contributionAmount,
        ]);
    }
}
