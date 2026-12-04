<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Modules\Procurement\DTOs\DropshipVatResolution;
use Modules\Procurement\Enums\DropshipVatScheme;

/**
 * Pure domain service: the VAT treatment of a dropshipment from the country of the buyer (our company), of the
 * supplier and of the customer / delivery. It knows Italy, Switzerland and the other EU member states; any other
 * country is a third country. The goods move from the supplier straight to the delivery country.
 */
final class DropshipVatSchemeResolver
{
    private const string KEY = 'procurement.dropship.vat.annotation.';

    /** @var list<string> */
    private const array EU_MEMBER_STATES = [
        'AT', 'BE', 'BG', 'CY', 'CZ', 'DE', 'DK', 'EE', 'ES', 'FI', 'FR', 'GR', 'HR', 'HU', 'IE', 'IT', 'LT', 'LU', 'LV', 'MT', 'NL', 'PL', 'PT', 'RO', 'SE', 'SI', 'SK',
    ];

    public function isEuMemberState(string $country): bool
    {
        return in_array(strtoupper($country), self::EU_MEMBER_STATES, true);
    }

    /**
     * @param  string|null  $deliveryCountry  where the supplier delivers; defaults to the country of the customer
     */
    public function resolve(string $buyerCountry, string $supplierCountry, string $customerCountry, ?string $deliveryCountry = null): DropshipVatResolution
    {
        $buyer = strtoupper(trim($buyerCountry));
        $supplier = strtoupper(trim($supplierCountry));
        $customer = strtoupper(trim($customerCountry));
        $delivery = strtoupper(trim((string) $deliveryCountry));
        $delivery = $delivery !== '' ? $delivery : $customer;

        return $this->forScheme($this->scheme($buyer, $supplier, $delivery), $buyer, $supplier, $customer, $delivery);
    }

    /**
     * The flags, annotations and Intrastat obligation that go with a given scheme for the given countries (used both
     * by the resolution and by a manual override).
     */
    public function forScheme(DropshipVatScheme $scheme, string $buyerCountry, string $supplierCountry, string $customerCountry, string $deliveryCountry): DropshipVatResolution
    {
        $buyer = strtoupper(trim($buyerCountry));
        $supplier = strtoupper(trim($supplierCountry));
        $customer = strtoupper(trim($customerCountry));
        $delivery = strtoupper(trim($deliveryCountry));

        $intrastatFlow = $this->isEuMemberState($buyer) ? match ($scheme) {
            DropshipVatScheme::IntraEuAcquisition => 'arrivals',
            DropshipVatScheme::IntraEuSupply, DropshipVatScheme::NationalTriangulation, DropshipVatScheme::EuTriangulation => 'dispatches',
            default => null,
        } : null;

        return new DropshipVatResolution(
            scheme: $scheme,
            buyerCountry: $buyer,
            supplierCountry: $supplier,
            customerCountry: $customer,
            deliveryCountry: $delivery,
            reverseChargePurchase: $scheme === DropshipVatScheme::IntraEuAcquisition,
            reverseChargeSale: in_array($scheme, [DropshipVatScheme::IntraEuSupply, DropshipVatScheme::NationalTriangulation, DropshipVatScheme::EuTriangulation], true),
            importVat: $scheme === DropshipVatScheme::Import,
            zeroRatedSale: in_array($scheme, [DropshipVatScheme::Export, DropshipVatScheme::NationalTriangulation, DropshipVatScheme::IntraEuSupply, DropshipVatScheme::EuTriangulation], true),
            requiresForeignRegistration: $scheme === DropshipVatScheme::ForeignDomestic
                || ($scheme === DropshipVatScheme::Import && $delivery !== $buyer && $this->isEuMemberState($delivery) && $this->isEuMemberState($buyer)),
            intrastatRequired: $intrastatFlow !== null,
            intrastatFlow: $intrastatFlow,
            annotationKeys: $this->annotationKeys($scheme, $buyer),
            legalReference: $this->legalReference($scheme, $buyer),
            customerCountryMismatch: $customer !== $delivery,
        );
    }

    private function scheme(string $buyer, string $supplier, string $delivery): DropshipVatScheme
    {
        if (! $this->isEuMemberState($buyer)) {
            // Swiss (or other third-country) buyer: the territory is the buyer's own country.
            return match (true) {
                $supplier === $buyer && $delivery === $buyer => DropshipVatScheme::Domestic,
                $supplier !== $buyer && $delivery === $buyer => DropshipVatScheme::Import,
                $supplier === $buyer => DropshipVatScheme::Export,
                default => DropshipVatScheme::OutOfScope,
            };
        }

        $supplierInEu = $this->isEuMemberState($supplier);
        $deliveryInEu = $this->isEuMemberState($delivery);

        if ($supplier === $buyer) {
            return match (true) {
                $delivery === $buyer => DropshipVatScheme::Domestic,
                $deliveryInEu => $buyer === 'IT' ? DropshipVatScheme::NationalTriangulation : DropshipVatScheme::IntraEuSupply,
                default => DropshipVatScheme::Export,
            };
        }

        if ($supplierInEu) {
            return match (true) {
                $delivery === $buyer => DropshipVatScheme::IntraEuAcquisition,
                $delivery === $supplier => DropshipVatScheme::ForeignDomestic,
                $deliveryInEu => DropshipVatScheme::EuTriangulation,
                default => DropshipVatScheme::Export,
            };
        }

        return $deliveryInEu ? DropshipVatScheme::Import : DropshipVatScheme::OutOfScope;
    }

    /**
     * @return list<string>
     */
    private function annotationKeys(DropshipVatScheme $scheme, string $buyer): array
    {
        $italy = $buyer === 'IT';
        $swiss = $buyer === 'CH';

        return array_map(static fn (string $name): string => self::KEY.$name, match ($scheme) {
            DropshipVatScheme::Domestic, DropshipVatScheme::ForeignDomestic => [],
            DropshipVatScheme::NationalTriangulation => ['art_58_c1_dl_331_93', 'art_41_dl_331_93'],
            DropshipVatScheme::EuTriangulation => [$italy ? 'triangular_art_58_c2_dl_331_93' : 'triangular_art_141_dir', 'customer_liable_art_141_dir'],
            DropshipVatScheme::IntraEuAcquisition => [$italy ? 'reverse_charge_art_46_dl_331_93' : 'reverse_charge_art_196_dir'],
            DropshipVatScheme::IntraEuSupply => [$italy ? 'intra_eu_supply_art_41_dl_331_93' : 'intra_eu_supply_art_138_dir'],
            DropshipVatScheme::Import => [$italy ? 'import_art_67_dpr_633_72' : ($swiss ? 'import_art_52_mwstg' : 'import_art_201_dir')],
            DropshipVatScheme::Export => [$italy ? 'export_art_8_dpr_633_72' : ($swiss ? 'export_art_23_mwstg' : 'export_art_146_dir')],
            DropshipVatScheme::OutOfScope => [$italy ? 'out_of_scope_art_7_bis_dpr_633_72' : ($swiss ? 'out_of_scope_art_1_mwstg' : 'out_of_scope_territory')],
        });
    }

    private function legalReference(DropshipVatScheme $scheme, string $buyer): ?string
    {
        $italy = $buyer === 'IT';
        $swiss = $buyer === 'CH';

        return match ($scheme) {
            DropshipVatScheme::Domestic, DropshipVatScheme::ForeignDomestic => null,
            DropshipVatScheme::NationalTriangulation => 'art. 58 c.1 DL 331/93',
            DropshipVatScheme::EuTriangulation => $italy ? 'art. 58 c.2 DL 331/93' : 'art. 141 Dir. 2006/112/EC',
            DropshipVatScheme::IntraEuAcquisition => $italy ? 'art. 46 DL 331/93' : 'art. 20 Dir. 2006/112/EC',
            DropshipVatScheme::IntraEuSupply => $italy ? 'art. 41 DL 331/93' : 'art. 138 Dir. 2006/112/EC',
            DropshipVatScheme::Import => $italy ? 'art. 67 DPR 633/72' : ($swiss ? 'art. 52 MWSTG' : 'art. 201 Dir. 2006/112/EC'),
            DropshipVatScheme::Export => $italy ? 'art. 8 DPR 633/72' : ($swiss ? 'art. 23 MWSTG' : 'art. 146 Dir. 2006/112/EC'),
            DropshipVatScheme::OutOfScope => $italy ? 'art. 7-bis DPR 633/72' : ($swiss ? 'art. 1 MWSTG' : null),
        };
    }
}
