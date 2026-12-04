<?php

declare(strict_types=1);

namespace Modules\Procurement\Enums;

/**
 * VAT treatment of a dropshipment (supplier ships straight to the customer), for a buyer in Italy, Switzerland or
 * another EU member state.
 */
enum DropshipVatScheme: string
{
    /** Supplier, buyer and delivery are in the same country: ordinary domestic VAT on both legs. */
    case Domestic = 'domestic';

    /** Italian buyer, Italian supplier, delivery to another EU state: art. 58 c.1 DL 331/93 (supplier invoices without VAT). */
    case NationalTriangulation = 'national_triangulation';

    /** Buyer, supplier and delivery in three different EU states: simplified triangular operation (art. 58 c.2 DL 331/93 / art. 141 Dir. 2006/112/EC). */
    case EuTriangulation = 'eu_triangulation';

    /** EU supplier ships to the buyer's own country: intra-EU acquisition with reverse charge. */
    case IntraEuAcquisition = 'intra_eu_acquisition';

    /** Buyer in the EU supplies a customer in another EU state from its own country: intra-EU supply. */
    case IntraEuSupply = 'intra_eu_supply';

    /** Supplier ships inside its own (other) country: the supply is domestic there, a foreign VAT registration is needed. */
    case ForeignDomestic = 'foreign_domestic';

    /** Third-country (CH) supplier ships into the territory of the buyer: import VAT is due at customs. */
    case Import = 'import';

    /** Goods leave the customs territory of the buyer: export, zero-rated on the sale. */
    case Export = 'export';

    /** The goods never touch the buyer's territory: outside the scope of the buyer's VAT. */
    case OutOfScope = 'out_of_scope';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $scheme): string => $scheme->value, self::cases());
    }
}
