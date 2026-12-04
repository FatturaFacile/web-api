<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Services;

use App\Contracts\PdfGenerator;
use App\Models\Tenant;
use DOMDocument;
use DOMElement;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\ItalianVat\Exceptions\ItalianVatException;
use Modules\ItalianVat\Models\AnnualVatReconciliation;
use Modules\ItalianVat\Models\VatRegisterEntry;

/**
 * Summary file of the annual VAT declaration of a year: the taxpayer, the totals of the sales, purchases and receipts
 * registers by rate and nature (the data of the VE and VF sections) and the periodic settlements, adjustments, payments and
 * annual result of the reconciliation (the data of the VH, VL and VX sections), as an XML file and as a PDF summary.
 *
 * It is the working summary the declaration is prepared from. It is not the fixed-length record file of the Agenzia delle
 * Entrate (IVA annuale telematic specifications): that file is produced by the filing software from these figures.
 */
final class AnnualVatDeclarationExportService
{
    public function __construct(
        private readonly AnnualVatReconciliationService $annual,
        private readonly PdfGenerator $pdfGenerator,
    ) {}

    /**
     * @return array<string, mixed>
     *
     * @throws ItalianVatException when the year was not calculated yet
     */
    public function summary(string $tenantId, int $year): array
    {
        $reconciliation = $this->annual->find($tenantId, $year);
        $tenant = Tenant::query()->findOrFail($tenantId);

        return [
            'year' => $year,
            'taxpayer' => [
                'name' => (string) ($tenant->legal_name ?: $tenant->name),
                'vat_number' => (string) $tenant->vat_number,
                'fiscal_code' => (string) $tenant->fiscal_code,
            ],
            'status' => $reconciliation->status,
            'is_reconciled' => $reconciliation->is_reconciled,
            'registers' => [
                'sales' => $this->register($tenantId, 'sales', $year),
                'purchases' => $this->register($tenantId, 'purchases', $year),
                'receipts' => $this->register($tenantId, 'receipts', $year),
            ],
            'settlements' => $reconciliation->periods,
            'result' => $this->result($reconciliation),
        ];
    }

    /**
     * @return array{file_name: string, content: string}
     */
    public function xml(string $tenantId, int $year): array
    {
        $summary = $this->summary($tenantId, $year);
        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;

        $root = $dom->createElement('RiepilogoDichiarazioneIvaAnnuale');
        $root->setAttribute('versione', '1');
        $root->setAttribute('anno', (string) $year);
        $dom->appendChild($root);

        $taxpayer = $this->child($dom, $root, 'Contribuente');
        $this->text($dom, $taxpayer, 'Denominazione', $summary['taxpayer']['name']);
        $this->text($dom, $taxpayer, 'PartitaIVA', $summary['taxpayer']['vat_number']);
        $this->text($dom, $taxpayer, 'CodiceFiscale', $summary['taxpayer']['fiscal_code']);
        $this->text($dom, $root, 'Stato', (string) $summary['status']);
        $this->text($dom, $root, 'Riconciliata', $summary['is_reconciled'] ? 'true' : 'false');

        $sections = ['sales' => 'RegistroVendite', 'purchases' => 'RegistroAcquisti', 'receipts' => 'RegistroCorrispettivi'];
        foreach ($sections as $key => $tag) {
            $register = $this->child($dom, $root, $tag);
            foreach ($summary['registers'][$key]['rows'] as $row) {
                $line = $this->child($dom, $register, 'Riepilogo');
                $this->text($dom, $line, 'AliquotaIVA', $row['rate']);
                if ($row['nature'] !== null) {
                    $this->text($dom, $line, 'Natura', $row['nature']);
                }
                $this->text($dom, $line, 'ImponibileImporto', $row['taxable']);
                $this->text($dom, $line, 'Imposta', $row['vat']);
                $this->text($dom, $line, 'ImpostaDetraibile', $row['deductible_vat']);
            }
            $totals = $this->child($dom, $register, 'Totali');
            $this->text($dom, $totals, 'Imponibile', $summary['registers'][$key]['totals']['taxable']);
            $this->text($dom, $totals, 'Imposta', $summary['registers'][$key]['totals']['vat']);
            $this->text($dom, $totals, 'ImpostaDetraibile', $summary['registers'][$key]['totals']['deductible_vat']);
        }

        $settlements = $this->child($dom, $root, 'LiquidazioniPeriodiche');
        foreach ((array) $summary['settlements'] as $period) {
            $line = $this->child($dom, $settlements, 'Periodo');
            foreach ((array) $period as $name => $value) {
                if (is_scalar($value) || $value === null) {
                    $this->text($dom, $line, ucfirst((string) preg_replace('/[^A-Za-z0-9]/', '', (string) $name)), (string) $value);
                }
            }
        }

        $result = $this->child($dom, $root, 'Risultato');
        $map = [
            'total_output_vat' => 'TotaleImpostaDovuta', 'total_input_vat' => 'TotaleImpostaDetratta', 'pro_rata_percentage' => 'PercentualeProRata',
            'pro_rata_adjustment' => 'RettificaProRata', 'prior_year_credit' => 'CreditoAnnoPrecedente', 'interest_total' => 'Interessi',
            'paid_total' => 'VersamentiEffettuati', 'annual_debit' => 'DebitoAnnuale', 'annual_credit' => 'CreditoAnnuale',
        ];
        foreach ($map as $key => $tag) {
            $this->text($dom, $result, $tag, (string) $summary['result'][$key]);
        }

        return [
            'file_name' => sprintf('riepilogo-iva-annuale-%d.xml', $year),
            'content' => (string) $dom->saveXML(),
        ];
    }

    /**
     * @return array{file_name: string, content: string}
     */
    public function pdf(string $tenantId, int $year): array
    {
        return [
            'file_name' => sprintf('riepilogo-iva-annuale-%d.pdf', $year),
            'content' => $this->pdfGenerator->render('italian-vat::annual-vat-summary', ['summary' => $this->summary($tenantId, $year)]),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function result(AnnualVatReconciliation $reconciliation): array
    {
        return [
            'total_output_vat' => (string) $reconciliation->total_output_vat,
            'total_input_vat' => (string) $reconciliation->total_input_vat,
            'pro_rata_percentage' => (string) $reconciliation->pro_rata_percentage,
            'pro_rata_adjustment' => (string) $reconciliation->pro_rata_adjustment,
            'prior_year_credit' => (string) $reconciliation->prior_year_credit,
            'interest_total' => (string) $reconciliation->interest_total,
            'paid_total' => (string) $reconciliation->paid_total,
            'annual_debit' => (string) $reconciliation->annual_debit,
            'annual_credit' => (string) $reconciliation->annual_credit,
            'ledger_balance' => (string) $reconciliation->ledger_balance,
            'difference' => (string) $reconciliation->difference,
        ];
    }

    /**
     * Totals of a register in the year by VAT rate and nature (credit notes are stored negative, so they subtract).
     *
     * @return array{rows: list<array{rate: string, nature: string|null, taxable: string, vat: string, deductible_vat: string}>, totals: array{taxable: string, vat: string, deductible_vat: string}}
     */
    private function register(string $tenantId, string $registerType, int $year): array
    {
        $groups = [];

        VatRegisterEntry::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->where('register_type', $registerType)
            ->where('year', $year)
            ->get(['id', 'vat_rate', 'vat_nature', 'taxable_amount', 'vat_amount', 'deductible_vat'])
            ->each(function (VatRegisterEntry $entry) use (&$groups): void {
                $key = $entry->vat_rate.'|'.($entry->vat_nature ?? '');
                $groups[$key] ??= ['rate' => (string) $entry->vat_rate, 'nature' => $entry->vat_nature, 'taxable' => '0', 'vat' => '0', 'deductible_vat' => '0'];
                $groups[$key]['taxable'] = Decimal::add($groups[$key]['taxable'], (string) $entry->taxable_amount);
                $groups[$key]['vat'] = Decimal::add($groups[$key]['vat'], (string) $entry->vat_amount);
                $groups[$key]['deductible_vat'] = Decimal::add($groups[$key]['deductible_vat'], (string) $entry->deductible_vat);
            });

        ksort($groups);
        $rows = [];
        $totals = ['taxable' => '0', 'vat' => '0', 'deductible_vat' => '0'];

        foreach ($groups as $group) {
            foreach (['taxable', 'vat', 'deductible_vat'] as $field) {
                $totals[$field] = Decimal::add($totals[$field], $group[$field]);
                $group[$field] = Decimal::round2($group[$field]);
            }
            $rows[] = $group;
        }

        return ['rows' => $rows, 'totals' => array_map(Decimal::round2(...), $totals)];
    }

    private function child(DOMDocument $dom, DOMElement $parent, string $name): DOMElement
    {
        $element = $dom->createElement($name);
        $parent->appendChild($element);

        return $element;
    }

    private function text(DOMDocument $dom, DOMElement $parent, string $name, string $value): void
    {
        $element = $dom->createElement($name);
        $element->appendChild($dom->createTextNode($value));
        $parent->appendChild($element);
    }
}
