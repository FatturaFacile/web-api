<?php

declare(strict_types=1);

namespace Database\Seeders\Data;

/**
 * Starter dataset of the ADR UN catalogue (common industrial UN numbers) and of the mixed loading rules. REFERENCE values, taken as a starting point: the
 * dangerous goods safety adviser (DGSA / consulente ADR) must check classification, packing group, transport category, tunnel code and limited quantities
 * against the ADR edition in force (table A of chapter 3.2) before relying on them. A company can add its own entries and rule overrides.
 */
final class AdrUnCatalogData
{
    /**
     * @return list<array<string, mixed>>
     */
    public static function entries(): array
    {
        $rows = [
            // [un, pg, [it, de, fr, en], class, code, labels, tunnel, category, basis, lq max, lq unit, eq, environmental, n.o.s.]
            ['1263', 'II', ['VERNICI', 'FARBE', 'PEINTURE', 'PAINT'], '3', 'F1', ['3'], '(D/E)', 2, 'l', 5, 'L', 'E2', false, false],
            ['1263', 'III', ['VERNICI', 'FARBE', 'PEINTURE', 'PAINT'], '3', 'F1', ['3'], '(D/E)', 3, 'l', 5, 'L', 'E1', false, false],
            ['1170', 'II', ['ETANOLO (ALCOOL ETILICO) IN SOLUZIONE', 'ETHANOL (ETHYLALKOHOL), LÖSUNG', 'ÉTHANOL (ALCOOL ÉTHYLIQUE) EN SOLUTION', 'ETHANOL (ETHYL ALCOHOL) SOLUTION'], '3', 'F1', ['3'], '(D/E)', 2, 'l', 1, 'L', 'E2', false, false],
            ['1170', 'III', ['ETANOLO (ALCOOL ETILICO) IN SOLUZIONE', 'ETHANOL (ETHYLALKOHOL), LÖSUNG', 'ÉTHANOL (ALCOOL ÉTHYLIQUE) EN SOLUTION', 'ETHANOL (ETHYL ALCOHOL) SOLUTION'], '3', 'F1', ['3'], '(D/E)', 3, 'l', 5, 'L', 'E1', false, false],
            ['1090', 'II', ['ACETONE', 'ACETON', 'ACÉTONE', 'ACETONE'], '3', 'F1', ['3'], '(D/E)', 2, 'l', 1, 'L', 'E2', false, false],
            ['1219', 'II', ['ISOPROPANOLO (ALCOOL ISOPROPILICO)', 'ISOPROPANOL (ISOPROPYLALKOHOL)', 'ISOPROPANOL (ALCOOL ISOPROPYLIQUE)', 'ISOPROPANOL (ISOPROPYL ALCOHOL)'], '3', 'F1', ['3'], '(D/E)', 2, 'l', 1, 'L', 'E2', false, false],
            ['1202', 'III', ['GASOLIO', 'DIESELKRAFTSTOFF', 'GAZOLE', 'DIESEL FUEL'], '3', 'F1', ['3'], '(D/E)', 3, 'l', 5, 'L', 'E1', true, false],
            ['1203', 'II', ['BENZINA', 'BENZIN', 'ESSENCE', 'PETROL'], '3', 'F1', ['3'], '(D/E)', 2, 'l', 1, 'L', 'E2', true, false],
            ['1307', 'III', ['XILENI', 'XYLOLE', 'XYLÈNES', 'XYLENES'], '3', 'F1', ['3'], '(D/E)', 3, 'l', 5, 'L', 'E1', false, false],
            ['1993', 'II', ['LIQUIDO INFIAMMABILE, N.A.S.', 'ENTZÜNDBARER FLÜSSIGER STOFF, N.A.G.', 'LIQUIDE INFLAMMABLE, N.S.A.', 'FLAMMABLE LIQUID, N.O.S.'], '3', 'F1', ['3'], '(D/E)', 2, 'l', 1, 'L', 'E2', false, true],
            ['1993', 'III', ['LIQUIDO INFIAMMABILE, N.A.S.', 'ENTZÜNDBARER FLÜSSIGER STOFF, N.A.G.', 'LIQUIDE INFLAMMABLE, N.S.A.', 'FLAMMABLE LIQUID, N.O.S.'], '3', 'F1', ['3'], '(D/E)', 3, 'l', 5, 'L', 'E1', false, true],
            ['3480', null, ['BATTERIE AL LITIO IONICO', 'LITHIUM-IONEN-BATTERIEN', 'BATTERIES AU LITHIUM IONIQUE', 'LITHIUM ION BATTERIES'], '9', 'M4', ['9A'], '(E)', 2, 'kg', null, null, 'E0', false, false],
            ['3481', null, ['BATTERIE AL LITIO IONICO CONTENUTE IN APPARECCHIATURE', 'LITHIUM-IONEN-BATTERIEN IN AUSRÜSTUNGEN', 'BATTERIES AU LITHIUM IONIQUE CONTENUES DANS UN ÉQUIPEMENT', 'LITHIUM ION BATTERIES CONTAINED IN EQUIPMENT'], '9', 'M4', ['9A'], '(E)', 2, 'kg', null, null, 'E0', false, false],
            ['1830', 'II', ['ACIDO SOLFORICO', 'SCHWEFELSÄURE', 'ACIDE SULFURIQUE', 'SULPHURIC ACID'], '8', 'C1', ['8'], '(E)', 2, 'l', 1, 'L', 'E2', false, false],
            ['1789', 'II', ['ACIDO CLORIDRICO', 'SALZSÄURE', 'ACIDE CHLORHYDRIQUE', 'HYDROCHLORIC ACID'], '8', 'C1', ['8'], '(E)', 2, 'l', 1, 'L', 'E2', false, false],
            ['1789', 'III', ['ACIDO CLORIDRICO', 'SALZSÄURE', 'ACIDE CHLORHYDRIQUE', 'HYDROCHLORIC ACID'], '8', 'C1', ['8'], '(E)', 3, 'l', 5, 'L', 'E1', false, false],
            ['1805', 'III', ['ACIDO FOSFORICO IN SOLUZIONE', 'PHOSPHORSÄURE, LÖSUNG', 'ACIDE PHOSPHORIQUE EN SOLUTION', 'PHOSPHORIC ACID SOLUTION'], '8', 'C1', ['8'], '(E)', 3, 'l', 5, 'L', 'E1', false, false],
            ['1824', 'II', ['IDROSSIDO DI SODIO IN SOLUZIONE', 'NATRIUMHYDROXIDLÖSUNG', 'SOLUTION D’HYDROXYDE DE SODIUM', 'SODIUM HYDROXIDE SOLUTION'], '8', 'C5', ['8'], '(E)', 2, 'l', 1, 'L', 'E2', false, false],
            ['1824', 'III', ['IDROSSIDO DI SODIO IN SOLUZIONE', 'NATRIUMHYDROXIDLÖSUNG', 'SOLUTION D’HYDROXYDE DE SODIUM', 'SODIUM HYDROXIDE SOLUTION'], '8', 'C5', ['8'], '(E)', 3, 'l', 5, 'L', 'E1', false, false],
            ['1791', 'II', ['IPOCLORITO IN SOLUZIONE', 'HYPOCHLORITLÖSUNG', 'HYPOCHLORITE EN SOLUTION', 'HYPOCHLORITE SOLUTION'], '8', 'C9', ['8'], '(E)', 2, 'l', 1, 'L', 'E2', true, false],
            ['1760', 'II', ['LIQUIDO CORROSIVO, N.A.S.', 'ÄTZENDER FLÜSSIGER STOFF, N.A.G.', 'LIQUIDE CORROSIF, N.S.A.', 'CORROSIVE LIQUID, N.O.S.'], '8', 'C9', ['8'], '(E)', 2, 'l', 1, 'L', 'E2', false, true],
            ['1066', null, ['AZOTO COMPRESSO', 'STICKSTOFF, VERDICHTET', 'AZOTE COMPRIMÉ', 'NITROGEN, COMPRESSED'], '2.2', '1A', ['2.2'], '(E)', 3, 'l', 0.12, 'L', 'E1', false, false],
            ['1965', null, ['IDROCARBURI GASSOSI IN MISCELA LIQUEFATTA, N.A.S.', 'KOHLENWASSERSTOFFGAS, GEMISCH, VERFLÜSSIGT, N.A.G.', 'HYDROCARBURES GAZEUX EN MÉLANGE LIQUÉFIÉ, N.S.A.', 'HYDROCARBON GAS MIXTURE, LIQUEFIED, N.O.S.'], '2.1', '2F', ['2.1'], '(B/D)', 2, 'kg', null, null, 'E0', false, true],
            ['1978', null, ['PROPANO', 'PROPAN', 'PROPANE', 'PROPANE'], '2.1', '2F', ['2.1'], '(B/D)', 2, 'kg', null, null, 'E0', false, false],
            ['1011', null, ['BUTANO', 'BUTAN', 'BUTANE', 'BUTANE'], '2.1', '2F', ['2.1'], '(B/D)', 2, 'kg', null, null, 'E0', false, false],
            ['1950', null, ['AEROSOL', 'DRUCKGASPACKUNGEN', 'AÉROSOLS', 'AEROSOLS'], '2.1', '5F', ['2.1'], '(D)', 2, 'l', 1, 'L', 'E0', false, false],
            ['1005', null, ['AMMONIACA ANIDRA', 'AMMONIAK, WASSERFREI', 'AMMONIAC ANHYDRE', 'AMMONIA, ANHYDROUS'], '2.3', '2TC', ['2.3', '8'], '(C/D)', 1, 'kg', null, null, 'E0', true, false],
            ['1017', null, ['CLORO', 'CHLOR', 'CHLORE', 'CHLORINE'], '2.3', '2TOC', ['2.3', '5.1', '8'], '(C/D)', 1, 'kg', null, null, 'E0', true, false],
            ['1428', 'I', ['SODIO', 'NATRIUM', 'SODIUM', 'SODIUM'], '4.3', 'W2', ['4.3'], '(E)', 1, 'kg', null, null, 'E0', false, false],
            ['1942', 'III', ['NITRATO DI AMMONIO', 'AMMONIUMNITRAT', 'NITRATE D’AMMONIUM', 'AMMONIUM NITRATE'], '5.1', 'O2', ['5.1'], '(E)', 3, 'kg', 5, 'KG', 'E1', false, false],
            ['3105', null, ['PEROSSIDO ORGANICO DEL TIPO D, LIQUIDO', 'ORGANISCHES PEROXID TYP D, FLÜSSIG', 'PEROXYDE ORGANIQUE DU TYPE D, LIQUIDE', 'ORGANIC PEROXIDE TYPE D, LIQUID'], '5.2', 'P1', ['5.2'], '(D)', 2, 'l', 0.125, 'L', 'E0', false, false],
            ['2814', null, ['MATERIA INFETTIVA PER L’UOMO', 'ANSTECKUNGSGEFÄHRLICHER STOFF, GEFÄHRLICH FÜR MENSCHEN', 'MATIÈRE INFECTIEUSE POUR L’HOMME', 'INFECTIOUS SUBSTANCE, AFFECTING HUMANS'], '6.2', 'I1', ['6.2'], '(C/E)', 0, 'kg', null, null, 'E0', false, false],
            ['3082', 'III', ['MATERIA PERICOLOSA PER L’AMBIENTE, LIQUIDA, N.A.S.', 'UMWELTGEFÄHRDENDER STOFF, FLÜSSIG, N.A.G.', 'MATIÈRE DANGEREUSE POUR L’ENVIRONNEMENT, LIQUIDE, N.S.A.', 'ENVIRONMENTALLY HAZARDOUS SUBSTANCE, LIQUID, N.O.S.'], '9', 'M6', ['9'], '(-)', 3, 'l', 5, 'L', 'E1', true, true],
            ['3077', 'III', ['MATERIA PERICOLOSA PER L’AMBIENTE, SOLIDA, N.A.S.', 'UMWELTGEFÄHRDENDER STOFF, FEST, N.A.G.', 'MATIÈRE DANGEREUSE POUR L’ENVIRONNEMENT, SOLIDE, N.S.A.', 'ENVIRONMENTALLY HAZARDOUS SUBSTANCE, SOLID, N.O.S.'], '9', 'M7', ['9'], '(-)', 3, 'kg', 5, 'KG', 'E1', true, true],
            ['0012', null, ['CARTUCCE PER ARMI PORTATILI', 'PATRONEN FÜR KLEINWAFFEN', 'CARTOUCHES POUR ARMES PORTATIVES', 'CARTRIDGES, SMALL ARMS'], '1', '1.4S', ['1.4S'], '(E)', 4, 'kg', null, null, 'E0', false, false],
        ];

        return array_map(static fn (array $row): array => [
            'catalog_key' => $row[0].'-'.($row[1] ?? 'X'),
            'un_number' => $row[0],
            'packing_group' => $row[1],
            'proper_shipping_name_it' => $row[2][0],
            'proper_shipping_name_de' => $row[2][1],
            'proper_shipping_name_fr' => $row[2][2],
            'proper_shipping_name_en' => $row[2][3],
            'hazard_class' => $row[3],
            'classification_code' => $row[4],
            'labels' => $row[5],
            'tunnel_restriction_code' => $row[6],
            'transport_category' => $row[7],
            'quantity_basis' => $row[8],
            'lq_max_quantity' => $row[9],
            'lq_unit' => $row[10],
            'eq_code' => $row[11],
            'environmental_hazard' => $row[12],
            'requires_technical_name' => $row[13],
            'special_provisions' => [],
        ], $rows);
    }

    /**
     * Compatibility of the hazard classes (ADR 7.5.2 and the storage rules of SUVA / VKF and D.Lgs. 81/08).
     *
     * @return list<array{class_a: string, class_b: string, rule: string, reason_code: string, source: string}>
     */
    public static function mixedLoadingRules(): array
    {
        $rules = [];

        // Class 1 (explosives other than 1.4S) is never loaded with another class: the validator exempts 1.4S.
        foreach (['2.1', '2.2', '2.3', '3', '4.1', '4.2', '4.3', '5.1', '5.2', '6.1', '6.2', '7', '8', '9'] as $other) {
            $rules[] = ['class_a' => '1', 'class_b' => $other, 'rule' => 'prohibited', 'reason_code' => 'EXPLOSIVES_ISOLATED', 'source' => 'adr_7_5_2'];
        }

        foreach ([
            ['3', '5.1', 'OXIDISER_FLAMMABLE_LIQUID'],
            ['4.1', '5.1', 'OXIDISER_FLAMMABLE_SOLID'],
            ['4.2', '5.1', 'OXIDISER_SELF_HEATING'],
            ['5.1', '5.2', 'OXIDISER_ORGANIC_PEROXIDE'],
            ['6.2', '7', 'INFECTIOUS_RADIOACTIVE'],
        ] as [$a, $b, $reason]) {
            $rules[] = ['class_a' => $a, 'class_b' => $b, 'rule' => 'prohibited', 'reason_code' => $reason, 'source' => 'adr_7_5_2'];
        }

        foreach ([
            ['6.1', '8', 'ACIDS_CYANIDES', 'adr_7_5_2'],
            ['3', '8', 'FLAMMABLE_CORROSIVE_STORAGE', 'suva_vkf'],
            ['2.1', '5.1', 'FLAMMABLE_GAS_OXIDISER', 'dlgs_81_08'],
            ['5.2', '3', 'PEROXIDE_FLAMMABLE', 'adr_7_5_2'],
            ['4.3', '8', 'WATER_REACTIVE_CORROSIVE', 'suva_vkf'],
        ] as [$a, $b, $reason, $source]) {
            $rules[] = ['class_a' => $a, 'class_b' => $b, 'rule' => 'conditional_segregation', 'reason_code' => $reason, 'source' => $source];
        }

        return $rules;
    }
}
