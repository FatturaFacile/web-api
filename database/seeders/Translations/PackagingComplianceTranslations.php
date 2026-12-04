<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the packaging, returnable container and environmental contribution module (Mod 151, issue 397) that the backend owns, in it / en / de / fr:
 * API messages and errors (PKG.ERR, PKG.MSG), the legal notices printed on the documents (PKG.NOTICE), the lines of the generated documents (PKG.PRINT), the
 * headings of the declaration exports (PKG.EXPORT), the enumeration labels (PKG.V) and the labels of the tariff codes (PKG.TARIFF). The labels of the Angular
 * screens (NAV, PAGE_TITLE, PKG.UI) live in PackagingComplianceUiFrontendTranslations. Each entry is [it, en, de, fr]. The Italian text serves it-CH and it-IT,
 * the German text de-CH and the French text fr-CH. Legal and technical acronyms (CONAI, CAC, SWICO, SENS, INOBAT, VetroSwiss, PRS, vRG, TAR, EPAL, SDI, IVA,
 * LIVA, AFC, Mod.) stay untranslated. Placeholders are written {name}.
 */
final class PackagingComplianceTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::errors(),
            self::messages(),
            self::notices(),
            self::printing(),
            self::exports(),
            self::enumerations(),
            self::tariffs(),
        );
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'PKG.ERR.contact_not_found' => ['Cliente o partner non trovato.', 'Customer or partner not found.', 'Kunde oder Partner nicht gefunden.', 'Client ou partenaire introuvable.'],
            'PKG.ERR.product_not_found' => ['Prodotto non trovato.', 'Product not found.', 'Produkt nicht gefunden.', 'Produit introuvable.'],
            'PKG.ERR.container_not_found' => ['Tipo di contenitore non trovato.', 'Container type not found.', 'Behältertyp nicht gefunden.', 'Type de contenant introuvable.'],
            'PKG.ERR.container_inactive' => ['Il tipo di contenitore non è attivo.', 'The container type is not active.', 'Der Behältertyp ist nicht aktiv.', 'Le type de contenant n’est pas actif.'],
            'PKG.ERR.container_in_use' => ['Il tipo di contenitore è già usato in movimenti o in schede imballaggio e non può essere eliminato.', 'The container type is already used by movements or packaging specifications and cannot be deleted.', 'Der Behältertyp wird bereits in Bewegungen oder Verpackungsangaben verwendet und kann nicht gelöscht werden.', 'Le type de contenant est déjà utilisé dans des mouvements ou des fiches d’emballage et ne peut pas être supprimé.'],
            'PKG.ERR.quantity_required' => ['La quantità non può essere zero.', 'The quantity cannot be zero.', 'Die Menge darf nicht null sein.', 'La quantité ne peut pas être nulle.'],
            'PKG.ERR.quantity_positive' => ['La quantità deve essere maggiore di zero.', 'The quantity must be greater than zero.', 'Die Menge muss grösser als null sein.', 'La quantité doit être supérieure à zéro.'],
            'PKG.ERR.invoice_not_found' => ['Fattura non trovata.', 'Invoice not found.', 'Rechnung nicht gefunden.', 'Facture introuvable.'],
            'PKG.ERR.document_not_found' => ['Documento non trovato.', 'Document not found.', 'Dokument nicht gefunden.', 'Document introuvable.'],
            'PKG.ERR.invoice_not_editable' => ['Le righe ambientali si ricalcolano solo su una fattura di vendita in bozza.', 'The environmental lines can only be recalculated on a draft sales invoice.', 'Die Umweltzeilen können nur bei einer Verkaufsrechnung im Entwurf neu berechnet werden.', 'Les lignes environnementales ne se recalculent que sur une facture de vente en brouillon.'],
            'PKG.ERR.missing_tariff' => ['Nessuna tariffa {scheme} «{code}» è valida al {date}: aggiungila nelle tabelle tariffarie prima di fatturare.', 'No {scheme} tariff “{code}” is valid on {date}: add it to the tariff tables before invoicing.', 'Für den {date} gilt kein {scheme}-Tarif «{code}»: erfassen Sie ihn in den Tariftabellen, bevor Sie fakturieren.', 'Aucun tarif {scheme} « {code} » n’est valable au {date} : ajoutez-le aux tables tarifaires avant de facturer.'],
            'PKG.ERR.unsupported_country' => ['Il paese fiscale dell’azienda non ha regole di imballaggio (sono supportati IT e CH).', 'The fiscal country of the company has no packaging rules (IT and CH are supported).', 'Das Steuerland des Unternehmens hat keine Verpackungsregeln (unterstützt werden IT und CH).', 'Le pays fiscal de l’entreprise n’a pas de règles d’emballage (IT et CH sont pris en charge).'],
            'PKG.ERR.declaration_not_found' => ['Dichiarazione non trovata.', 'Declaration not found.', 'Deklaration nicht gefunden.', 'Déclaration introuvable.'],
            'PKG.ERR.declaration_not_draft' => ['Solo una dichiarazione in bozza può essere finalizzata.', 'Only a draft declaration can be finalized.', 'Nur eine Deklaration im Entwurf kann abgeschlossen werden.', 'Seule une déclaration en brouillon peut être finalisée.'],
            'PKG.ERR.export_format_unsupported' => ['Formato di esportazione non supportato.', 'Export format not supported.', 'Exportformat nicht unterstützt.', 'Format d’exportation non pris en charge.'],
            'PKG.ERR.form_country_mismatch' => ['Il modulo non appartiene al paese selezionato.', 'The form does not belong to the selected country.', 'Das Formular gehört nicht zum gewählten Land.', 'Le formulaire n’appartient pas au pays sélectionné.'],
            'PKG.ERR.tariff_rate_required' => ['Indica la tariffa richiesta dalla base di calcolo (peso: €/t o €/kg, unità: tariffa per unità).', 'State the rate the calculation basis needs (weight: per ton or per kg, unit: rate per unit).', 'Geben Sie den Tarif an, den die Berechnungsbasis verlangt (Gewicht: pro Tonne oder pro kg, Einheit: Tarif pro Stück).', 'Indiquez le tarif requis par la base de calcul (poids : par tonne ou par kg, unité : tarif par unité).'],
            'PKG.ERR.tariff_overlap' => ['Esiste già una versione di questa tariffa dell’azienda con un periodo di validità sovrapposto.', 'A version of this tariff of the company already has an overlapping validity period.', 'Eine Version dieses Tarifs des Unternehmens hat bereits einen überschneidenden Gültigkeitszeitraum.', 'Une version de ce tarif de l’entreprise a déjà une période de validité qui se chevauche.'],
            'PKG.ERR.tariff_not_found' => ['Tariffa non trovata.', 'Tariff not found.', 'Tarif nicht gefunden.', 'Tarif introuvable.'],
            'PKG.ERR.tariff_global_readonly' => ['Le tariffe di riferimento globali sono di sola lettura: aggiungi una versione propria dell’azienda.', 'The global reference tariffs are read-only: add a version of your own company.', 'Die globalen Referenztarife sind schreibgeschützt: erfassen Sie eine eigene Version Ihres Unternehmens.', 'Les tarifs de référence globaux sont en lecture seule : ajoutez une version propre à l’entreprise.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'PKG.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'PKG.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'PKG.MSG.spec_saved' => ['Scheda imballaggi e ambiente salvata.', 'Packaging and environmental profile saved.', 'Verpackungs- und Umweltprofil gespeichert.', 'Fiche emballages et environnement enregistrée.'],
            'PKG.MSG.estimated' => ['Stima calcolata.', 'Estimate calculated.', 'Schätzung berechnet.', 'Estimation calculée.'],
            'PKG.MSG.profile_saved' => ['Stato ambientale del cliente salvato.', 'Environmental status of the customer saved.', 'Umweltstatus des Kunden gespeichert.', 'Statut environnemental du client enregistré.'],
            'PKG.MSG.tariff_saved' => ['Tariffa salvata.', 'Tariff saved.', 'Tarif gespeichert.', 'Tarif enregistré.'],
            'PKG.MSG.tariff_deleted' => ['Tariffa eliminata.', 'Tariff deleted.', 'Tarif gelöscht.', 'Tarif supprimé.'],
            'PKG.MSG.container_saved' => ['Tipo di contenitore salvato.', 'Container type saved.', 'Behältertyp gespeichert.', 'Type de contenant enregistré.'],
            'PKG.MSG.container_deleted' => ['Tipo di contenitore eliminato.', 'Container type deleted.', 'Behältertyp gelöscht.', 'Type de contenant supprimé.'],
            'PKG.MSG.movement_recorded' => ['Movimento dei vuoti a rendere registrato.', 'Returnable container movement recorded.', 'Leergutbewegung erfasst.', 'Mouvement de consigne enregistré.'],
            'PKG.MSG.nothing_to_bill' => ['Nessun contenitore scaduto da fatturare.', 'No overdue container to bill.', 'Keine überfälligen Behälter zu fakturieren.', 'Aucun contenant échu à facturer.'],
            'PKG.MSG.containers_billed' => ['Contenitori non resi fatturati come cessione imponibile.', 'Unreturned containers billed as a taxable sale.', 'Nicht zurückgegebene Behälter als steuerbare Lieferung fakturiert.', 'Contenants non rendus facturés comme livraison imposable.'],
            'PKG.MSG.recalculated' => ['Righe ambientali e imballaggi ricalcolate.', 'Environmental and packaging lines recalculated.', 'Umwelt- und Verpackungszeilen neu berechnet.', 'Lignes environnementales et d’emballage recalculées.'],
            'PKG.MSG.declaration_previewed' => ['Anteprima della dichiarazione calcolata.', 'Declaration preview calculated.', 'Vorschau der Deklaration berechnet.', 'Aperçu de la déclaration calculé.'],
            'PKG.MSG.declaration_saved' => ['Dichiarazione salvata in bozza.', 'Declaration saved as a draft.', 'Deklaration als Entwurf gespeichert.', 'Déclaration enregistrée en brouillon.'],
            'PKG.MSG.declaration_finalized' => ['Dichiarazione finalizzata.', 'Declaration finalized.', 'Deklaration abgeschlossen.', 'Déclaration finalisée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function notices(): array
    {
        return [
            'PKG.NOTICE.CONAI_PAID' => ['Contributo Ambientale CONAI assolto', 'CONAI environmental contribution settled', 'CONAI-Umweltbeitrag entrichtet', 'Contribution environnementale CONAI acquittée'],
            'PKG.NOTICE.CONAI_EXEMPT' => ['Contributo Ambientale CONAI non dovuto: cliente esente.', 'CONAI environmental contribution not due: exempt customer.', 'CONAI-Umweltbeitrag nicht geschuldet: befreiter Kunde.', 'Contribution environnementale CONAI non due : client exonéré.'],
            'PKG.NOTICE.CONAI_EXPORT_EXEMPT' => ['Contributo Ambientale CONAI non dovuto: imballaggi di merci destinate all’esportazione.', 'CONAI environmental contribution not due: packaging of goods for export.', 'CONAI-Umweltbeitrag nicht geschuldet: Verpackungen von Waren für den Export.', 'Contribution environnementale CONAI non due : emballages de marchandises destinées à l’exportation.'],
            'PKG.NOTICE.CONAI_MOD_6_5_EXEMPTION' => ['Contributo Ambientale CONAI esente per il {percentage}% (esportatore abituale, Mod. 6.5, rif. {protocol}).', 'CONAI environmental contribution exempt for {percentage}% (habitual exporter, Mod. 6.5, ref. {protocol}).', 'CONAI-Umweltbeitrag zu {percentage}% befreit (ständiger Exporteur, Mod. 6.5, Ref. {protocol}).', 'Contribution environnementale CONAI exonérée à {percentage}% (exportateur habituel, Mod. 6.5, réf. {protocol}).'],
            'PKG.NOTICE.VRG_INCLUDED' => ['Tassa di riciclaggio anticipata (TAR/vRG) inclusa nel prezzo.', 'Advance recycling fee (TAR/vRG) included in the price.', 'Vorgezogene Recyclinggebühr (vRG) im Preis inbegriffen.', 'Taxe de recyclage anticipée (TAR/vRG) incluse dans le prix.'],
            'PKG.NOTICE.VRG_EXEMPT' => ['Tassa di riciclaggio anticipata (TAR/vRG) non addebitata: cliente esente.', 'Advance recycling fee (TAR/vRG) not charged: exempt customer.', 'Vorgezogene Recyclinggebühr (vRG) nicht verrechnet: befreiter Kunde.', 'Taxe de recyclage anticipée (TAR/vRG) non facturée : client exonéré.'],
            'PKG.NOTICE.VRG_EXPORT_EXEMPT' => ['Tassa di riciclaggio anticipata (TAR/vRG) non addebitata: merce destinata all’esportazione.', 'Advance recycling fee (TAR/vRG) not charged: goods for export.', 'Vorgezogene Recyclinggebühr (vRG) nicht verrechnet: Ware für den Export.', 'Taxe de recyclage anticipée (TAR/vRG) non facturée : marchandise destinée à l’exportation.'],
            'PKG.NOTICE.DEPOSIT_IT_ART15_N1' => ['Cauzioni per imballaggi a rendere escluse dalla base imponibile IVA ai sensi dell’art. 15, c. 1, n. 4) DPR 633/72 (natura N1). Se i contenitori non sono resi entro il termine, la cauzione è fatturata come cessione imponibile.', 'Deposits on returnable packaging excluded from the VAT base under art. 15 para. 1 no. 4) DPR 633/72 (nature N1). If the containers are not returned in time, the deposit is invoiced as a taxable sale.', 'Pfand für Mehrwegverpackungen von der Mehrwertsteuerbemessungsgrundlage ausgeschlossen gemäss Art. 15 Abs. 1 Nr. 4) DPR 633/72 (Natura N1). Werden die Behälter nicht fristgerecht zurückgegeben, wird das Pfand als steuerbare Lieferung fakturiert.', 'Consignes d’emballages réutilisables exclues de la base imposable TVA selon l’art. 15, al. 1, n° 4) DPR 633/72 (nature N1). Si les contenants ne sont pas rendus dans le délai, la consigne est facturée comme livraison imposable.'],
            'PKG.NOTICE.DEPOSIT_CH_ART18_LIVA' => ['Depositi per imballaggi a rendere fuori dal corrispettivo ai sensi dell’art. 18 LIVA e Info IVA 04 AFC. Se i contenitori non sono resi entro il termine, il deposito è fatturato come fornitura imponibile.', 'Deposits on returnable packaging outside the consideration under art. 18 VATA and VAT Info 04 FTA. If the containers are not returned in time, the deposit is invoiced as a taxable supply.', 'Depots auf Mehrwegverpackungen ausserhalb des Entgelts gemäss Art. 18 MWSTG und MWST-Info 04 ESTV. Werden die Behälter nicht fristgerecht zurückgegeben, wird das Depot als steuerbare Leistung fakturiert.', 'Consignes sur emballages réutilisables hors de la contre-prestation selon l’art. 18 LTVA et l’Info TVA 04 AFC. Si les contenants ne sont pas rendus dans le délai, la consigne est facturée comme prestation imposable.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function printing(): array
    {
        return [
            'PKG.PRINT.CONTRIBUTION_LINE' => ['Contributo ambientale {scheme} - {label}', 'Environmental contribution {scheme} - {label}', 'Umweltbeitrag {scheme} - {label}', 'Contribution environnementale {scheme} - {label}'],
            'PKG.PRINT.DEPOSIT_LINE' => ['Cauzione imballaggi a rendere - {container}', 'Returnable packaging deposit - {container}', 'Pfand Mehrwegverpackung - {container}', 'Consigne emballage réutilisable - {container}'],
            'PKG.PRINT.UNRETURNED_LINE' => ['Cessione contenitori non resi - {container}', 'Sale of unreturned containers - {container}', 'Verkauf nicht zurückgegebener Behälter - {container}', 'Vente de contenants non rendus - {container}'],
            'PKG.PRINT.UNRETURNED_NOTE' => ['Contenitori non resi entro il termine, fatturati alla data {date}. La cauzione già addebitata va compensata con la presente fattura.', 'Containers not returned in time, invoiced on {date}. The deposit already charged is to be offset against this invoice.', 'Behälter nicht fristgerecht zurückgegeben, fakturiert am {date}. Das bereits verrechnete Pfand ist mit dieser Rechnung zu verrechnen.', 'Contenants non rendus dans le délai, facturés le {date}. La consigne déjà facturée est à compenser avec la présente facture.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function exports(): array
    {
        return [
            'PKG.EXPORT.FORM' => ['Modulo', 'Form', 'Formular', 'Formulaire'],
            'PKG.EXPORT.PERIOD' => ['Periodo', 'Period', 'Periode', 'Période'],
            'PKG.EXPORT.TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'PKG.EXPORT.COL_CODE' => ['Codice', 'Code', 'Code', 'Code'],
            'PKG.EXPORT.COL_MATERIAL' => ['Materiale', 'Material', 'Material', 'Matériau'],
            'PKG.EXPORT.COL_WEIGHT_KG' => ['Peso (kg)', 'Weight (kg)', 'Gewicht (kg)', 'Poids (kg)'],
            'PKG.EXPORT.COL_WEIGHT_TONS' => ['Peso (t)', 'Weight (t)', 'Gewicht (t)', 'Poids (t)'],
            'PKG.EXPORT.COL_UNITS' => ['Unità', 'Units', 'Einheiten', 'Unités'],
            'PKG.EXPORT.COL_EXEMPT_WEIGHT_KG' => ['Peso esente (kg)', 'Exempt weight (kg)', 'Befreites Gewicht (kg)', 'Poids exonéré (kg)'],
            'PKG.EXPORT.COL_EXEMPT_AMOUNT' => ['Importo esente', 'Exempt amount', 'Befreiter Betrag', 'Montant exonéré'],
            'PKG.EXPORT.COL_NET_WEIGHT_KG' => ['Peso netto imponibile (kg)', 'Net taxable weight (kg)', 'Nettogewicht steuerbar (kg)', 'Poids net imposable (kg)'],
            'PKG.EXPORT.COL_NET_UNITS' => ['Unità nette', 'Net units', 'Netto-Einheiten', 'Unités nettes'],
            'PKG.EXPORT.COL_CONTRIBUTION' => ['Contributo', 'Contribution', 'Beitrag', 'Contribution'],
            'PKG.EXPORT.COL_CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'PKG.V.MATERIAL.STEEL' => ['Acciaio', 'Steel', 'Stahl', 'Acier'],
            'PKG.V.MATERIAL.ALUMINUM' => ['Alluminio', 'Aluminum', 'Aluminium', 'Aluminium'],
            'PKG.V.MATERIAL.PAPER' => ['Carta e cartone', 'Paper and cardboard', 'Papier und Karton', 'Papier et carton'],
            'PKG.V.MATERIAL.WOOD' => ['Legno', 'Wood', 'Holz', 'Bois'],
            'PKG.V.MATERIAL.PLASTIC_A1' => ['Plastica fascia A1', 'Plastic band A1', 'Kunststoff Stufe A1', 'Plastique bande A1'],
            'PKG.V.MATERIAL.PLASTIC_A2' => ['Plastica fascia A2', 'Plastic band A2', 'Kunststoff Stufe A2', 'Plastique bande A2'],
            'PKG.V.MATERIAL.PLASTIC_B1' => ['Plastica fascia B1', 'Plastic band B1', 'Kunststoff Stufe B1', 'Plastique bande B1'],
            'PKG.V.MATERIAL.PLASTIC_B2' => ['Plastica fascia B2', 'Plastic band B2', 'Kunststoff Stufe B2', 'Plastique bande B2'],
            'PKG.V.MATERIAL.PLASTIC_C' => ['Plastica fascia C', 'Plastic band C', 'Kunststoff Stufe C', 'Plastique bande C'],
            'PKG.V.MATERIAL.GLASS' => ['Vetro', 'Glass', 'Glas', 'Verre'],
            'PKG.V.MATERIAL.COMPOSITE' => ['Poliaccoppiati', 'Composites', 'Verbundstoffe', 'Composites'],
            'PKG.V.MATERIAL.BIOPLASTIC' => ['Bioplastiche', 'Bioplastics', 'Biokunststoffe', 'Bioplastiques'],
            'PKG.V.MATERIAL.NONE' => ['Nessuno', 'None', 'Keines', 'Aucun'],
            'PKG.V.LEVEL.PRIMARY' => ['Primario (imballo unitario)', 'Primary (unit pack)', 'Primär (Einzelverpackung)', 'Primaire (emballage unitaire)'],
            'PKG.V.LEVEL.SECONDARY' => ['Secondario (cartone / scatola)', 'Secondary (carton / box)', 'Sekundär (Karton / Schachtel)', 'Secondaire (carton / boîte)'],
            'PKG.V.LEVEL.TERTIARY' => ['Terziario (pallet / reggia / film)', 'Tertiary (pallet / shrink wrap)', 'Tertiär (Palette / Schrumpffolie)', 'Tertiaire (palette / film rétractable)'],
            'PKG.V.SCHEME.CONAI' => ['CONAI', 'CONAI', 'CONAI', 'CONAI'],
            'PKG.V.SCHEME.SWICO' => ['SWICO', 'SWICO', 'SWICO', 'SWICO'],
            'PKG.V.SCHEME.SENS' => ['SENS', 'SENS', 'SENS', 'SENS'],
            'PKG.V.SCHEME.INOBAT' => ['INOBAT', 'INOBAT', 'INOBAT', 'INOBAT'],
            'PKG.V.SCHEME.VETROSWISS' => ['VetroSwiss / PRS', 'VetroSwiss / PRS', 'VetroSwiss / PRS', 'VetroSwiss / PRS'],
            'PKG.V.BASIS.WEIGHT' => ['Peso', 'Weight', 'Gewicht', 'Poids'],
            'PKG.V.BASIS.UNIT' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'PKG.V.CONAI_STATUS.STANDARD_UTILIZZATORE' => ['Utilizzatore standard', 'Standard user', 'Standardanwender', 'Utilisateur standard'],
            'PKG.V.CONAI_STATUS.PRODUTTORE_PRIMO_CESSIONARIO' => ['Produttore / primo cessionario', 'Producer / first assignee', 'Hersteller / Erstabnehmer', 'Producteur / premier cessionnaire'],
            'PKG.V.CONAI_STATUS.ESPORTATORE_ABITUALE_MOD_6_5' => ['Esportatore abituale (Mod. 6.5)', 'Habitual exporter (Mod. 6.5)', 'Ständiger Exporteur (Mod. 6.5)', 'Exportateur habituel (Mod. 6.5)'],
            'PKG.V.CONAI_STATUS.PICCOLO_COMMERCIANTE' => ['Piccolo commerciante', 'Small trader', 'Kleinhändler', 'Petit commerçant'],
            'PKG.V.CONAI_STATUS.EXEMPT' => ['Esente', 'Exempt', 'Befreit', 'Exonéré'],
            'PKG.V.DISPLAY.ITEMIZED' => ['Riga dettagliata per materiale', 'Itemized line per material', 'Detaillierte Zeile pro Material', 'Ligne détaillée par matériau'],
            'PKG.V.DISPLAY.LEGEND' => ['Solo dicitura «assolto»', 'Legend only (“settled”)', 'Nur Vermerk «entrichtet»', 'Mention « acquittée » seulement'],
            'PKG.V.CONTAINER.EPAL_PALLET' => ['Pallet EPAL', 'EPAL pallet', 'EPAL-Palette', 'Palette EPAL'],
            'PKG.V.CONTAINER.KEG_FUSTO' => ['Fusto', 'Keg', 'Fass', 'Fût'],
            'PKG.V.CONTAINER.PLASTIC_CRATE' => ['Cassa in plastica', 'Plastic crate', 'Kunststoffkiste', 'Caisse en plastique'],
            'PKG.V.CONTAINER.CABLE_DRUM_BOBINA' => ['Bobina portacavi', 'Cable drum', 'Kabeltrommel', 'Touret de câble'],
            'PKG.V.CONTAINER.CUSTOM' => ['Altro contenitore', 'Other container', 'Anderer Behälter', 'Autre contenant'],
            'PKG.V.ROLE.CUSTOMER' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'PKG.V.ROLE.SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'PKG.V.ROLE.CARRIER' => ['Vettore', 'Carrier', 'Frachtführer', 'Transporteur'],
            'PKG.V.MOVEMENT.DELIVERY_OUT' => ['Consegna', 'Delivery', 'Auslieferung', 'Livraison'],
            'PKG.V.MOVEMENT.RETURN_IN' => ['Reso', 'Return', 'Rückgabe', 'Retour'],
            'PKG.V.MOVEMENT.ADJUSTMENT' => ['Rettifica', 'Adjustment', 'Korrektur', 'Ajustement'],
            'PKG.V.MOVEMENT.BILLED_UNRETURNED' => ['Fatturato non reso', 'Billed as unreturned', 'Als nicht zurückgegeben fakturiert', 'Facturé non rendu'],
            'PKG.V.BILLING.OPEN' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'PKG.V.BILLING.PARTIALLY_RETURNED' => ['Reso in parte', 'Partially returned', 'Teilweise zurückgegeben', 'Partiellement rendu'],
            'PKG.V.BILLING.FULLY_RETURNED' => ['Reso', 'Fully returned', 'Vollständig zurückgegeben', 'Entièrement rendu'],
            'PKG.V.BILLING.OVERDUE_BILLED' => ['Scaduto e fatturato', 'Overdue and billed', 'Überfällig und fakturiert', 'Échu et facturé'],
            'PKG.V.REGIME.IT_ART_15_N1' => ['Art. 15 c. 1 n. 4) DPR 633/72 (N1)', 'Art. 15 para. 1 no. 4) DPR 633/72 (N1)', 'Art. 15 Abs. 1 Nr. 4) DPR 633/72 (N1)', 'Art. 15, al. 1, n° 4) DPR 633/72 (N1)'],
            'PKG.V.REGIME.CH_ART_18_LIVA_INFO04' => ['Art. 18 LIVA / Info IVA 04 AFC', 'Art. 18 VATA / VAT Info 04 FTA', 'Art. 18 MWSTG / MWST-Info 04 ESTV', 'Art. 18 LTVA / Info TVA 04 AFC'],
            'PKG.V.PERIOD.MONTHLY' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
            'PKG.V.PERIOD.QUARTERLY' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
            'PKG.V.PERIOD.ANNUAL' => ['Annuale', 'Annual', 'Jährlich', 'Annuelle'],
            'PKG.V.FORM.CONAI_MOD_6_1' => ['CONAI Mod. 6.1 (dichiarazione periodica)', 'CONAI Mod. 6.1 (periodic declaration)', 'CONAI Mod. 6.1 (periodische Deklaration)', 'CONAI Mod. 6.1 (déclaration périodique)'],
            'PKG.V.FORM.CONAI_MOD_6_2' => ['CONAI Mod. 6.2 (imballaggi esportati)', 'CONAI Mod. 6.2 (exported packaging)', 'CONAI Mod. 6.2 (exportierte Verpackungen)', 'CONAI Mod. 6.2 (emballages exportés)'],
            'PKG.V.FORM.CONAI_MOD_6_5_SUMMARY' => ['CONAI Mod. 6.5 (riepilogo plafond esportatori)', 'CONAI Mod. 6.5 (exporter plafond summary)', 'CONAI Mod. 6.5 (Übersicht Plafond Exporteure)', 'CONAI Mod. 6.5 (récapitulatif plafond exportateurs)'],
            'PKG.V.FORM.CONAI_MOD_6_10' => ['CONAI Mod. 6.10 (riepilogo annuale)', 'CONAI Mod. 6.10 (annual recap)', 'CONAI Mod. 6.10 (Jahresübersicht)', 'CONAI Mod. 6.10 (récapitulatif annuel)'],
            'PKG.V.FORM.SWICO' => ['SWICO (vRG/TAR)', 'SWICO (vRG/TAR)', 'SWICO (vRG)', 'SWICO (vRG/TAR)'],
            'PKG.V.FORM.SENS' => ['SENS (vRG/TAR)', 'SENS (vRG/TAR)', 'SENS (vRG)', 'SENS (vRG/TAR)'],
            'PKG.V.FORM.INOBAT' => ['INOBAT (batterie)', 'INOBAT (batteries)', 'INOBAT (Batterien)', 'INOBAT (batteries)'],
            'PKG.V.FORM.VETROSWISS' => ['VetroSwiss / PRS (vetro e PET)', 'VetroSwiss / PRS (glass and PET)', 'VetroSwiss / PRS (Glas und PET)', 'VetroSwiss / PRS (verre et PET)'],
            'PKG.V.DECL_STATUS.DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'PKG.V.DECL_STATUS.FINALIZED' => ['Finalizzata', 'Finalized', 'Abgeschlossen', 'Finalisée'],
            'PKG.V.DECL_STATUS.EXPORTED' => ['Esportata', 'Exported', 'Exportiert', 'Exportée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tariffs(): array
    {
        return [
            'PKG.TARIFF.SWICO_W1' => ['SWICO fascia 1 (fino a 0,5 kg)', 'SWICO band 1 (up to 0.5 kg)', 'SWICO Stufe 1 (bis 0,5 kg)', 'SWICO tranche 1 (jusqu’à 0,5 kg)'],
            'PKG.TARIFF.SWICO_W2' => ['SWICO fascia 2 (0,5 - 2 kg)', 'SWICO band 2 (0.5 - 2 kg)', 'SWICO Stufe 2 (0,5 - 2 kg)', 'SWICO tranche 2 (0,5 - 2 kg)'],
            'PKG.TARIFF.SWICO_W3' => ['SWICO fascia 3 (2 - 10 kg)', 'SWICO band 3 (2 - 10 kg)', 'SWICO Stufe 3 (2 - 10 kg)', 'SWICO tranche 3 (2 - 10 kg)'],
            'PKG.TARIFF.SWICO_W4' => ['SWICO fascia 4 (10 - 25 kg)', 'SWICO band 4 (10 - 25 kg)', 'SWICO Stufe 4 (10 - 25 kg)', 'SWICO tranche 4 (10 - 25 kg)'],
            'PKG.TARIFF.SWICO_W5' => ['SWICO fascia 5 (oltre 25 kg)', 'SWICO band 5 (over 25 kg)', 'SWICO Stufe 5 (über 25 kg)', 'SWICO tranche 5 (plus de 25 kg)'],
            'PKG.TARIFF.SENS_SMALL' => ['SENS piccoli elettrodomestici', 'SENS small appliances', 'SENS Kleingeräte', 'SENS petits appareils'],
            'PKG.TARIFF.SENS_LIGHTING' => ['SENS illuminazione', 'SENS lighting', 'SENS Beleuchtung', 'SENS éclairage'],
            'PKG.TARIFF.SENS_LARGE' => ['SENS grandi elettrodomestici', 'SENS large household appliances', 'SENS Grossgeräte', 'SENS gros appareils ménagers'],
            'PKG.TARIFF.SENS_COOLING' => ['SENS refrigerazione e climatizzazione', 'SENS refrigeration and HVAC', 'SENS Kühlung und Klima', 'SENS réfrigération et climatisation'],
            'PKG.TARIFF.SENS_PV' => ['SENS pannelli fotovoltaici (per pannello)', 'SENS photovoltaic panels (per panel)', 'SENS Photovoltaikmodule (pro Modul)', 'SENS panneaux photovoltaïques (par panneau)'],
            'PKG.TARIFF.INOBAT_PORTABLE' => ['INOBAT batterie portatili', 'INOBAT portable batteries', 'INOBAT Gerätebatterien', 'INOBAT piles portables'],
            'PKG.TARIFF.INOBAT_AUTOMOTIVE' => ['INOBAT batterie per veicoli (avviamento)', 'INOBAT automotive batteries (starter)', 'INOBAT Fahrzeugbatterien (Starter)', 'INOBAT batteries de véhicules (démarrage)'],
            'PKG.TARIFF.INOBAT_INDUSTRIAL' => ['INOBAT batterie industriali', 'INOBAT industrial batteries', 'INOBAT Industriebatterien', 'INOBAT batteries industrielles'],
            'PKG.TARIFF.INOBAT_LITHIUM' => ['INOBAT accumulatori agli ioni di litio', 'INOBAT lithium-ion accumulators', 'INOBAT Lithium-Ionen-Akkus', 'INOBAT accumulateurs lithium-ion'],
            'PKG.TARIFF.VETROSWISS_BOTTLE' => ['VetroSwiss bottiglia di vetro (fino a 0,5 l)', 'VetroSwiss glass bottle (up to 0.5 l)', 'VetroSwiss Glasflasche (bis 0,5 l)', 'VetroSwiss bouteille en verre (jusqu’à 0,5 l)'],
            'PKG.TARIFF.VETROSWISS_LARGE' => ['VetroSwiss bottiglia di vetro (oltre 0,5 l)', 'VetroSwiss glass bottle (over 0.5 l)', 'VetroSwiss Glasflasche (über 0,5 l)', 'VetroSwiss bouteille en verre (plus de 0,5 l)'],
            'PKG.TARIFF.PRS_PET' => ['PRS bottiglia in PET', 'PRS PET bottle', 'PRS PET-Flasche', 'PRS bouteille en PET'],
        ];
    }
}
