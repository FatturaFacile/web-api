<?php

declare(strict_types=1);

namespace Modules\Associations\Services;

use App\Services\Tenancy\TenantContext;
use DOMDocument;
use Modules\Associations\Enums\NonProfitJurisdiction;
use Modules\Associations\Exceptions\AssociationException;
use Modules\Associations\Models\AssociationSetting;
use Modules\Associations\Models\Donation;
use Modules\Associations\Support\JurisdictionResolver;
use Modules\Associations\Support\Money;

/**
 * The annual communication of the liberal donations received by an Italian third sector body to the Agenzia delle Entrate (D.M. 3 febbraio 2021): the body,
 * the year, and for every donor with a tax code the traceable donations that can be deducted, with the total. Cash and donations of donors without a tax code
 * are left out and counted in the header so that the file can be checked against the register. The element names follow the layout of the communication as
 * a reference: they are to be checked against the technical specifications in force before the file is uploaded to the portal of the Agenzia.
 */
final class AdeDonationsXmlService
{
    public function __construct(
        private readonly JurisdictionResolver $jurisdiction,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{xml: string, donors: int, donations: int, total: string, excluded: int}
     */
    public function build(int $year): array
    {
        if ($this->jurisdiction->current() !== NonProfitJurisdiction::Italy) {
            throw new AssociationException(__('association_nonprofit.ade_only_it'));
        }

        $tenant = $this->tenantContext->getTenant();
        $fiscalCode = (string) ($tenant?->fiscal_code ?: $tenant?->vat_number);

        if ($fiscalCode === '') {
            throw new AssociationException(__('association_nonprofit.ade_fiscal_code_missing'));
        }

        $all = Donation::query()->with('donor')->where('status', 'recorded')->whereNotNull('donor_id')->whereYear('received_on', $year)->orderBy('received_on')->get();
        $included = $all->filter(static fn (Donation $donation): bool => $donation->is_tax_deductible && $donation->donor?->tax_code !== null && $donation->donor->tax_code !== '');
        $byDonor = $included->groupBy(static fn (Donation $donation): string => strtoupper((string) $donation->donor->tax_code));
        $total = '0.00';

        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;
        $root = $dom->appendChild($dom->createElement('ComunicazioneErogazioniLiberali'));
        $header = $root->appendChild($dom->createElement('Intestazione'));
        $header->appendChild($dom->createElement('CodiceFiscaleEnte', $fiscalCode));
        $header->appendChild($dom->createElement('DenominazioneEnte', htmlspecialchars((string) ($tenant?->legal_name ?: $tenant?->name), ENT_XML1)));
        $header->appendChild($dom->createElement('QualificaEnte', strtoupper((string) (AssociationSetting::current()->ets_status ?? 'ETS'))));
        $header->appendChild($dom->createElement('AnnoImposta', (string) $year));
        $header->appendChild($dom->createElement('DataGenerazione', now()->toDateString()));
        $list = $root->appendChild($dom->createElement('Erogazioni'));

        foreach ($byDonor as $taxCode => $donations) {
            $donor = $list->appendChild($dom->createElement('Erogante'));
            $donor->appendChild($dom->createElement('CodiceFiscale', (string) $taxCode));
            $sum = '0.00';

            foreach ($donations as $donation) {
                $line = $donor->appendChild($dom->createElement('Erogazione'));
                $line->appendChild($dom->createElement('DataErogazione', $donation->received_on->toDateString()));
                $line->appendChild($dom->createElement('TipoErogazione', $donation->kind === Donation::InKind ? 'NATURA' : 'DENARO'));
                $line->appendChild($dom->createElement('ModalitaPagamento', strtoupper((string) ($donation->payment_channel ?? 'bank_transfer'))));
                $line->appendChild($dom->createElement('Importo', Money::normalize((string) $donation->amount)));
                $sum = Money::add($sum, Money::normalize((string) $donation->amount));
            }

            $donor->appendChild($dom->createElement('TotaleErogazioni', $sum));
            $total = Money::add($total, $sum);
        }

        $header->appendChild($dom->createElement('NumeroEroganti', (string) $byDonor->count()));
        $header->appendChild($dom->createElement('NumeroErogazioni', (string) $included->count()));
        $header->appendChild($dom->createElement('ImportoTotale', $total));
        $header->appendChild($dom->createElement('ErogazioniEscluse', (string) ($all->count() - $included->count())));

        return ['xml' => (string) $dom->saveXML(), 'donors' => $byDonor->count(), 'donations' => $included->count(), 'total' => $total, 'excluded' => $all->count() - $included->count()];
    }
}
