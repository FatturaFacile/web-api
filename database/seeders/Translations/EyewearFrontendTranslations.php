<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the eyewear manufacturing, subcontracting, sample bag and UDI module (Mod 378, Issue #624): menus, page titles, the
 * collection and variant matrix configurator, the parametric bill of materials, the production lots with the subcontracting stage gates, the
 * agent sample bags, the B2B trade fair order grid, the compliance centre, enumerations (classifications, materials, lenses, stages,
 * statuses, POP displays, origins) and the codes the API reports (eyewear.error.<code>, built from lang/*\/eyewear.php). Each entry is
 * [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Placeholders are {name}.
 * Regulatory acronyms and standards (MDR, PPE, UDI, EUDAMED, GS1, EAN, DDT, FatturaPA, QR-Bill, ISO) stay untranslated.
 */
final class EyewearFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::enumerations(),
            self::errors(),
            self::fields(),
            self::columns(),
            self::actions(),
            self::sections(),
            self::messages(),
            self::labels(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.EYEWEAR' => ['Occhialeria (Mod 378)', 'Eyewear (Mod 378)', 'Brillen (Mod 378)', 'Lunetterie (Mod 378)'],
            'NAV.EYEWEAR_DASHBOARD' => ['Panoramica', 'Overview', 'Übersicht', 'Vue d\'ensemble'],
            'NAV.EYEWEAR_COLLECTION' => ['Collezione e matrice varianti', 'Collection and variant matrix', 'Kollektion und Variantenmatrix', 'Collection et matrice de variantes'],
            'NAV.EYEWEAR_BOM' => ['Distinta parametrica', 'Parametric BOM', 'Parametrische Stückliste', 'Nomenclature paramétrique'],
            'NAV.EYEWEAR_LOTS' => ['Lotti e conto lavoro', 'Lots and subcontracting', 'Lose und Lohnfertigung', 'Lots et sous-traitance'],
            'NAV.EYEWEAR_BAGS' => ['Valigie campionario', 'Sample bags', 'Musterkoffer', 'Mallettes d\'échantillons'],
            'NAV.EYEWEAR_TRADE_FAIR' => ['Ordini showroom e fiere', 'Showroom and trade fair orders', 'Showroom- und Messebestellungen', 'Commandes showroom et salons'],
            'NAV.EYEWEAR_COMPLIANCE' => ['Conformità e UDI', 'Compliance and UDI', 'Konformität und UDI', 'Conformité et UDI'],
            'PAGE_TITLE.EYEWEAR_DASHBOARD' => ['Occhialeria: panoramica', 'Eyewear: overview', 'Brillen: Übersicht', 'Lunetterie : vue d\'ensemble'],
            'PAGE_TITLE.EYEWEAR_COLLECTION' => ['Collezione e configuratore matrice 4D', 'Collection and 4D matrix configurator', 'Kollektion und 4D-Matrix-Konfigurator', 'Collection et configurateur de matrice 4D'],
            'PAGE_TITLE.EYEWEAR_BOM' => ['Distinta base parametrica e matrice colori', 'Parametric bill of materials and colour matrix', 'Parametrische Stückliste und Farbmatrix', 'Nomenclature paramétrique et matrice des coloris'],
            'PAGE_TITLE.EYEWEAR_LOTS' => ['Lotti di produzione e laboratori esterni', 'Production lots and external workshops', 'Produktionslose und externe Werkstätten', 'Lots de production et ateliers externes'],
            'PAGE_TITLE.EYEWEAR_BAGS' => ['Valigie campionario e riconciliazione di fine stagione', 'Sample bags and end of season reconciliation', 'Musterkoffer und Saisonabgleich', 'Mallettes d\'échantillons et rapprochement de fin de saison'],
            'PAGE_TITLE.EYEWEAR_TRADE_FAIR' => ['Ordini B2B showroom e fiere (MIDO, SILMO)', 'B2B showroom and trade fair orders (MIDO, SILMO)', 'B2B-Showroom- und Messebestellungen (MIDO, SILMO)', 'Commandes B2B showroom et salons (MIDO, SILMO)'],
            'PAGE_TITLE.EYEWEAR_COMPLIANCE' => ['Centro conformità normativa e UDI', 'Regulatory compliance and UDI centre', 'Zentrum für Konformität und UDI', 'Centre de conformité réglementaire et UDI'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'eyewear.regulatoryClass.MEDICAL_DEVICE_CLASS_I_MDR' => ['Dispositivo medico classe I (MDR, ISO 12870)', 'Class I medical device (MDR, ISO 12870)', 'Medizinprodukt Klasse I (MDR, ISO 12870)', 'Dispositif médical de classe I (MDR, ISO 12870)'],
            'eyewear.regulatoryClass.PPE_SUNGLASSES_ISO12312' => ['Occhiali da sole DPI (ISO 12312-1)', 'Sunglasses PPE (ISO 12312-1)', 'Sonnenbrille PSA (ISO 12312-1)', 'Lunettes de soleil EPI (ISO 12312-1)'],
            'eyewear.material.CELLULOSE_ACETATE' => ['Acetato di cellulosa', 'Cellulose acetate', 'Celluloseacetat', 'Acétate de cellulose'],
            'eyewear.material.METAL' => ['Metallo', 'Metal', 'Metall', 'Métal'],
            'eyewear.material.TITANIUM' => ['Titanio', 'Titanium', 'Titan', 'Titane'],
            'eyewear.material.INJECTION' => ['Iniezione', 'Injection', 'Spritzguss', 'Injection'],
            'eyewear.lens.DEMO_LENS' => ['Lente demo', 'Demo lens', 'Demoglas', 'Verre démo'],
            'eyewear.lens.SUN_CAT_0' => ['Solare categoria 0', 'Sun lens category 0', 'Sonnenglas Kategorie 0', 'Verre solaire catégorie 0'],
            'eyewear.lens.SUN_CAT_1' => ['Solare categoria 1', 'Sun lens category 1', 'Sonnenglas Kategorie 1', 'Verre solaire catégorie 1'],
            'eyewear.lens.SUN_CAT_2' => ['Solare categoria 2', 'Sun lens category 2', 'Sonnenglas Kategorie 2', 'Verre solaire catégorie 2'],
            'eyewear.lens.SUN_CAT_3' => ['Solare categoria 3', 'Sun lens category 3', 'Sonnenglas Kategorie 3', 'Verre solaire catégorie 3'],
            'eyewear.lens.SUN_CAT_4' => ['Solare categoria 4', 'Sun lens category 4', 'Sonnenglas Kategorie 4', 'Verre solaire catégorie 4'],
            'eyewear.lens.POLARIZED' => ['Polarizzata', 'Polarized', 'Polarisiert', 'Polarisé'],
            'eyewear.lens.CR39' => ['CR-39', 'CR-39', 'CR-39', 'CR-39'],
            'eyewear.lens.POLYCARBONATE' => ['Policarbonato', 'Polycarbonate', 'Polycarbonat', 'Polycarbonate'],
            'eyewear.lens.NYLON' => ['Nylon', 'Nylon', 'Nylon', 'Nylon'],
            'eyewear.bomType.ACETATE_SHEET' => ['Lastra di acetato', 'Acetate sheet', 'Acetatplatte', 'Plaque d\'acétate'],
            'eyewear.bomType.METAL_PART' => ['Parte in metallo', 'Metal part', 'Metallteil', 'Pièce métallique'],
            'eyewear.bomType.HINGE' => ['Cerniera', 'Hinge', 'Scharnier', 'Charnière'],
            'eyewear.bomType.CORE_WIRE' => ['Anima metallica', 'Core wire', 'Kerndraht', 'Âme métallique'],
            'eyewear.bomType.NOSE_PAD' => ['Placchetta nasale', 'Nose pad', 'Nasenpad', 'Plaquette nasale'],
            'eyewear.bomType.GALVANIC_FINISH' => ['Finitura galvanica', 'Galvanic finish', 'Galvanische Veredelung', 'Finition galvanique'],
            'eyewear.bomType.LENS' => ['Lente', 'Lens', 'Glas', 'Verre'],
            'eyewear.bomType.CASE' => ['Astuccio', 'Case', 'Etui', 'Étui'],
            'eyewear.bomType.CLOTH' => ['Panno in microfibra', 'Microfiber cloth', 'Mikrofasertuch', 'Chiffon microfibre'],
            'eyewear.bomType.PACKAGING' => ['Confezione', 'Packaging', 'Verpackung', 'Emballage'],
            'eyewear.finish.GOLD_24K' => ['Oro 24 carati', 'Gold 24k', 'Gold 24 Karat', 'Or 24 carats'],
            'eyewear.finish.RUTHENIUM' => ['Rutenio', 'Ruthenium', 'Ruthenium', 'Ruthénium'],
            'eyewear.finish.PALLADIUM' => ['Palladio', 'Palladium', 'Palladium', 'Palladium'],
            'eyewear.finish.ROSE_GOLD' => ['Oro rosa', 'Rose gold', 'Roségold', 'Or rose'],
            'eyewear.finish.BLACK_PVD' => ['PVD nero', 'Black PVD', 'Schwarz PVD', 'PVD noir'],
            'eyewear.finish.NONE' => ['Nessuna', 'None', 'Keine', 'Aucune'],
            'eyewear.stage.CNC_MILLING' => ['Pantografatura CNC', 'CNC milling', 'CNC-Fräsen', 'Fraisage CNC'],
            'eyewear.stage.TUMBLING' => ['Burattatura 72 ore', 'Tumbling 72 hours', 'Trommeln 72 Stunden', 'Polissage en tonneau 72 heures'],
            'eyewear.stage.CORE_WIRE_INSERTION' => ['Infilaggio anima', 'Core wire insertion', 'Einsetzen des Kerndrahts', 'Insertion de l\'âme métallique'],
            'eyewear.stage.SOLDERING' => ['Saldatura', 'Soldering', 'Löten', 'Soudure'],
            'eyewear.stage.PLATING_COLORING' => ['Galvanica e verniciatura', 'Plating and coloring', 'Galvanik und Lackierung', 'Galvanoplastie et laquage'],
            'eyewear.stage.LENS_EDGING_ASSEMBLY' => ['Montaggio e meniscatura', 'Lens edging and assembly', 'Glasrandschliff und Montage', 'Montage et biseautage'],
            'eyewear.stage.LASER_MARKING_QC' => ['Marcatura laser e controllo qualità', 'Laser marking and quality control', 'Lasermarkierung und Qualitätskontrolle', 'Marquage laser et contrôle qualité'],
            'eyewear.stageStatus.PENDING' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'eyewear.stageStatus.IN_PROGRESS' => ['In lavorazione', 'In progress', 'In Bearbeitung', 'En cours'],
            'eyewear.stageStatus.DONE' => ['Completata', 'Done', 'Abgeschlossen', 'Terminée'],
            'eyewear.lotStatus.PLANNED' => ['Pianificato', 'Planned', 'Geplant', 'Planifié'],
            'eyewear.lotStatus.IN_PRODUCTION' => ['In produzione', 'In production', 'In Produktion', 'En production'],
            'eyewear.lotStatus.COMPLETED' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'eyewear.lotStatus.CANCELLED' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'eyewear.ddtType.NONE' => ['Nessun documento', 'No document', 'Kein Dokument', 'Aucun document'],
            'eyewear.ddtType.TRIANGULATION' => ['DDT di triangolazione', 'Triangulation DDT', 'DDT Streckengeschäft', 'DDT de triangulation'],
            'eyewear.ddtType.RETURN_TO_HOUSE' => ['DDT di rientro', 'Return DDT', 'DDT Rücklieferung', 'DDT de retour'],
            'eyewear.laserFormat.CSV' => ['CSV', 'CSV', 'CSV', 'CSV'],
            'eyewear.laserFormat.JSON' => ['JSON', 'JSON', 'JSON', 'JSON'],
            'eyewear.laserFormat.XML' => ['XML', 'XML', 'XML', 'XML'],
            'eyewear.bagStatus.OPEN' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
            'eyewear.bagStatus.RECONCILED' => ['Riconciliata', 'Reconciled', 'Abgeglichen', 'Rapprochée'],
            'eyewear.itemStatus.IN_CONSIGNMENT' => ['In conto visione', 'In consignment', 'In Kommission', 'En dépôt'],
            'eyewear.itemStatus.RETURNED_GOOD' => ['Reso buono', 'Returned good', 'Gut zurückgegeben', 'Rendu en bon état'],
            'eyewear.itemStatus.RETURNED_OUTLET_SECOND_CHOICE' => ['Reso, outlet / seconda scelta', 'Returned, outlet / second choice', 'Zurück, Outlet / zweite Wahl', 'Rendu, outlet / second choix'],
            'eyewear.itemStatus.SOLD_TO_OPTICIAN' => ['Venduto all\'ottico', 'Sold to optician', 'An Optiker verkauft', 'Vendu à l\'opticien'],
            'eyewear.itemStatus.GIFTED' => ['Omaggiato', 'Gifted', 'Verschenkt', 'Offert'],
            'eyewear.itemStatus.MISSING_UNACCOUNTED' => ['Mancante non giustificato', 'Missing, unaccounted', 'Fehlend, ungeklärt', 'Manquant non justifié'],
            'eyewear.missingResolution.INVOICE' => ['Fattura all\'agente (FatturaPA / QR-Bill)', 'Invoice the agent (FatturaPA / QR-Bill)', 'Rechnung an den Agenten (FatturaPA / QR-Bill)', 'Facture à l\'agent (FatturaPA / QR-Bill)'],
            'eyewear.missingResolution.COMMISSION_DEDUCTION' => ['Trattenuta sulle provvigioni', 'Commission deduction', 'Provisionsabzug', 'Retenue sur commissions'],
            'eyewear.popType.COUVETTE' => ['Couvette da banco', 'Counter couvette', 'Thekendisplay (Couvette)', 'Couvette de comptoir'],
            'eyewear.popType.WINDOW_DISPLAY' => ['Allestimento vetrina', 'Window display', 'Schaufensterdisplay', 'Présentoir de vitrine'],
            'eyewear.popType.BRANDED_CASE' => ['Astucci con marchio', 'Branded cases', 'Etuis mit Marke', 'Étuis de marque'],
            'eyewear.framework.MDR_2017_745' => ['MDR Reg. (UE) 2017/745', 'MDR Reg. (EU) 2017/745', 'MDR VO (EU) 2017/745', 'MDR Règl. (UE) 2017/745'],
            'eyewear.framework.PPE_2016_425' => ['DPI Reg. (UE) 2016/425', 'PPE Reg. (EU) 2016/425', 'PSA VO (EU) 2016/425', 'EPI Règl. (UE) 2016/425'],
            'eyewear.origin.MADE_IN_ITALY' => ['Made in Italy', 'Made in Italy', 'Made in Italy', 'Made in Italy'],
            'eyewear.origin.SWISS_MADE' => ['Swiss Made', 'Swiss Made', 'Swiss Made', 'Swiss Made'],
            'eyewear.origin.MADE_IN_EU' => ['Prodotto nell\'UE', 'Made in the EU', 'In der EU hergestellt', 'Fabriqué dans l\'UE'],
            'eyewear.origin.OTHER' => ['Altra origine', 'Other origin', 'Anderer Ursprung', 'Autre origine'],
            'eyewear.campaign.MIDO' => ['MIDO Milano', 'MIDO Milan', 'MIDO Mailand', 'MIDO Milan'],
            'eyewear.campaign.SILMO' => ['SILMO Parigi', 'SILMO Paris', 'SILMO Paris', 'SILMO Paris'],
            'eyewear.campaign.OPTI' => ['OPTI Monaco', 'OPTI Munich', 'OPTI München', 'OPTI Munich'],
            'eyewear.campaign.DATE' => ['DaTE Vicenza', 'DaTE Vicenza', 'DaTE Vicenza', 'DaTE Vicence'],
            'eyewear.campaign.SEASON' => ['Campagna stagionale', 'Seasonal campaign', 'Saisonkampagne', 'Campagne saisonnière'],
            'eyewear.availability.READY_TO_SHIP' => ['Pronta consegna', 'Ready to ship', 'Sofort lieferbar', 'Prêt à expédier'],
            'eyewear.availability.IN_PRODUCTION' => ['In produzione', 'In production', 'In Produktion', 'En production'],
            'eyewear.availability.OUT_OF_STOCK' => ['Non disponibile', 'Out of stock', 'Nicht verfügbar', 'Indisponible'],
            'eyewear.locale.it' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'eyewear.locale.en' => ['Inglese', 'English', 'Englisch', 'Anglais'],
            'eyewear.locale.de' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'eyewear.locale.fr' => ['Francese', 'French', 'Französisch', 'Français'],
        ];
    }

    /**
     * The API error texts are the ones of lang/*\/eyewear.php (errors), with {name} placeholders instead of :name.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        $texts = [];

        foreach (['it', 'en', 'de', 'fr'] as $index => $locale) {
            $file = dirname(__DIR__, 3).'/lang/'.$locale.'/eyewear.php';
            $errors = is_file($file) ? (array) (require $file)['errors'] : [];

            foreach ($errors as $code => $text) {
                $texts[(string) $code][$index] = (string) preg_replace('/:(\w+)/', '{$1}', (string) $text);
            }
        }

        $result = [];

        foreach ($texts as $code => $tuple) {
            ksort($tuple);
            $result['eyewear.error.'.$code] = array_values($tuple) + [0 => '', 1 => '', 2 => '', 3 => ''];
        }

        $result['eyewear.error.unknown'] = ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L\'opération a échoué.'];

        return $result;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'eyewear.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'eyewear.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'eyewear.field.brand' => ['Marchio', 'Brand', 'Marke', 'Marque'],
            'eyewear.field.collection' => ['Collezione', 'Collection', 'Kollektion', 'Collection'],
            'eyewear.field.regulatoryClass' => ['Classificazione normativa', 'Regulatory classification', 'Regulatorische Klassifizierung', 'Classification réglementaire'],
            'eyewear.field.material' => ['Materiale', 'Material', 'Material', 'Matière'],
            'eyewear.field.basicUdiDi' => ['Basic UDI-DI', 'Basic UDI-DI', 'Basic UDI-DI', 'Basic UDI-DI'],
            'eyewear.field.eudamedReference' => ['Riferimento EUDAMED', 'EUDAMED reference', 'EUDAMED-Referenz', 'Référence EUDAMED'],
            'eyewear.field.isoStandard' => ['Norma ISO', 'ISO standard', 'ISO-Norm', 'Norme ISO'],
            'eyewear.field.origin' => ['Paese di origine', 'Country of origin', 'Ursprungsland', 'Pays d\'origine'],
            'eyewear.field.laserTemplateLeft' => ['Modello marcatura asta sinistra', 'Left temple marking template', 'Markierungsvorlage linker Bügel', 'Modèle de marquage branche gauche'],
            'eyewear.field.laserTemplateRight' => ['Modello marcatura asta destra', 'Right temple marking template', 'Markierungsvorlage rechter Bügel', 'Modèle de marquage branche droite'],
            'eyewear.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'eyewear.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'eyewear.field.caliberLabel' => ['Calibro (52□18-145)', 'Caliber (52□18-145)', 'Größe (52□18-145)', 'Calibre (52□18-145)'],
            'eyewear.field.frontColor' => ['Colore frontale', 'Front color', 'Frontfarbe', 'Couleur de la face'],
            'eyewear.field.templeColor' => ['Colore aste', 'Temple color', 'Bügelfarbe', 'Couleur des branches'],
            'eyewear.field.frontImage' => ['URL immagine frontale', 'Front image URL', 'URL Frontbild', 'URL image de face'],
            'eyewear.field.threeQuarterImage' => ['URL immagine a tre quarti', 'Three-quarter image URL', 'URL Dreiviertelbild', 'URL image de trois quarts'],
            'eyewear.field.lensTypes' => ['Tipi di lente', 'Lens types', 'Glastypen', 'Types de verre'],
            'eyewear.field.unitPrice' => ['Prezzo unitario', 'Unit price', 'Stückpreis', 'Prix unitaire'],
            'eyewear.field.componentType' => ['Tipo di componente', 'Component type', 'Komponententyp', 'Type de composant'],
            'eyewear.field.componentCode' => ['Codice componente (es. codice lastra)', 'Component code (e.g. sheet code)', 'Komponentencode (z. B. Plattencode)', 'Code composant (p. ex. code plaque)'],
            'eyewear.field.thickness' => ['Spessore (mm)', 'Thickness (mm)', 'Dicke (mm)', 'Épaisseur (mm)'],
            'eyewear.field.quantityPerUnit' => ['Quantità per montatura', 'Quantity per frame', 'Menge pro Fassung', 'Quantité par monture'],
            'eyewear.field.yieldFactor' => ['Resa di nesting (0-1)', 'Nesting yield (0-1)', 'Nesting-Ausbeute (0-1)', 'Rendement d\'imbrication (0-1)'],
            'eyewear.field.unit' => ['Unità di misura', 'Unit of measure', 'Maßeinheit', 'Unité de mesure'],
            'eyewear.field.galvanicFinish' => ['Finitura galvanica', 'Galvanic finish', 'Galvanische Veredelung', 'Finition galvanique'],
            'eyewear.field.stockOnHand' => ['Giacenza materiale', 'Material stock', 'Materialbestand', 'Stock matière'],
            'eyewear.field.quantity' => ['Quantità di montature', 'Quantity of frames', 'Anzahl Fassungen', 'Quantité de montures'],
            'eyewear.field.plannedStart' => ['Inizio previsto', 'Planned start', 'Geplanter Start', 'Début prévu'],
            'eyewear.field.allowShortfall' => ['Lancia anche con scorte insufficienti', 'Launch even with insufficient stock', 'Auch bei Fehlbestand starten', 'Lancer même avec un stock insuffisant'],
            'eyewear.field.quantityOut' => ['Pezzi buoni in uscita', 'Good pieces out', 'Gute Stücke Ausgang', 'Pièces bonnes en sortie'],
            'eyewear.field.scrapQuantity' => ['Scarto (calcolato)', 'Scrap (computed)', 'Ausschuss (berechnet)', 'Rebut (calculé)'],
            'eyewear.field.nextWorkshop' => ['Laboratorio successivo', 'Next workshop', 'Nächste Werkstatt', 'Atelier suivant'],
            'eyewear.field.directDelivery' => ['Consegna diretta al laboratorio successivo (triangolazione)', 'Direct delivery to the next workshop (triangulation)', 'Direktlieferung an die nächste Werkstatt (Streckengeschäft)', 'Livraison directe à l\'atelier suivant (triangulation)'],
            'eyewear.field.agentName' => ['Nome agente', 'Agent name', 'Name des Agenten', 'Nom de l\'agent'],
            'eyewear.field.agentContact' => ['Anagrafica agente', 'Agent contact', 'Agentenkontakt', 'Contact de l\'agent'],
            'eyewear.field.campaign' => ['Campagna / fiera', 'Campaign / trade fair', 'Kampagne / Messe', 'Campagne / salon'],
            'eyewear.field.campaignYear' => ['Anno', 'Year', 'Jahr', 'Année'],
            'eyewear.field.scanBarcode' => ['Scansiona il codice del pezzo', 'Scan the piece barcode', 'Stückcode scannen', 'Scanner le code de la pièce'],
            'eyewear.field.resolution' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'eyewear.field.outletWarehouse' => ['Magazzino outlet / seconda scelta', 'Outlet / second choice warehouse', 'Outlet- / Zweite-Wahl-Lager', 'Entrepôt outlet / second choix'],
            'eyewear.field.missingResolution' => ['Addebito dei mancanti', 'Charge of the missing frames', 'Belastung der fehlenden Fassungen', 'Facturation des manquants'],
            'eyewear.field.invoiceContact' => ['Cliente da fatturare', 'Customer to invoice', 'Rechnungsempfänger', 'Client à facturer'],
            'eyewear.field.jurisdiction' => ['Giurisdizione fiscale', 'Tax jurisdiction', 'Steuerliche Zuständigkeit', 'Juridiction fiscale'],
            'eyewear.field.scanHangTag' => ['Codice coda di topo', 'Hang tag barcode', 'Hangtag-Barcode', 'Code de l\'étiquette pendante'],
            'eyewear.field.customer' => ['Cliente ottico', 'Optician customer', 'Optikerkunde', 'Client opticien'],
            'eyewear.field.popType' => ['Tipo di espositore', 'Display type', 'Displaytyp', 'Type de présentoir'],
            'eyewear.field.minQuantity' => ['Pezzi minimi', 'Minimum units', 'Mindestmenge', 'Quantité minimale'],
            'eyewear.field.minAmount' => ['Importo minimo', 'Minimum amount', 'Mindestbetrag', 'Montant minimal'],
            'eyewear.field.minModels' => ['Modelli diversi minimi', 'Minimum distinct models', 'Mindestanzahl Modelle', 'Nombre minimal de modèles'],
            'eyewear.field.freeUnits' => ['Pezzi gratuiti', 'Free units', 'Gratisstücke', 'Pièces gratuites'],
            'eyewear.field.issuedOn' => ['Data di emissione', 'Issue date', 'Ausstellungsdatum', 'Date d\'émission'],
            'eyewear.field.locale' => ['Lingua del documento', 'Document language', 'Dokumentsprache', 'Langue du document'],
            'eyewear.filter.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'eyewear.filter.regulatoryClass' => ['Classificazione', 'Classification', 'Klassifizierung', 'Classification'],
            'eyewear.filter.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'eyewear.filter.onlyAvailable' => ['Solo disponibili o in produzione', 'Only available or in production', 'Nur verfügbar oder in Produktion', 'Seulement disponibles ou en production'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'eyewear.column.code' => ['Codice', 'Code', 'Code', 'Code'],
            'eyewear.column.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'eyewear.column.regulatoryClass' => ['Classificazione', 'Classification', 'Klassifizierung', 'Classification'],
            'eyewear.column.material' => ['Materiale', 'Material', 'Material', 'Matière'],
            'eyewear.column.variants' => ['Varianti', 'Variants', 'Varianten', 'Variantes'],
            'eyewear.column.colorway' => ['Colorazione', 'Colorway', 'Farbvariante', 'Coloris'],
            'eyewear.column.caliber' => ['Calibro', 'Caliber', 'Größe', 'Calibre'],
            'eyewear.column.lens' => ['Lente', 'Lens', 'Glas', 'Verre'],
            'eyewear.column.sku' => ['SKU', 'SKU', 'SKU', 'SKU'],
            'eyewear.column.ean13' => ['EAN-13', 'EAN-13', 'EAN-13', 'EAN-13'],
            'eyewear.column.udi' => ['UDI GS1-128', 'UDI GS1-128', 'UDI GS1-128', 'UDI GS1-128'],
            'eyewear.column.hangtag' => ['Coda di topo', 'Hang tag', 'Hangtag', 'Étiquette pendante'],
            'eyewear.column.stock' => ['Giacenza', 'Stock', 'Bestand', 'Stock'],
            'eyewear.column.price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'eyewear.column.availability' => ['Disponibilità', 'Availability', 'Verfügbarkeit', 'Disponibilité'],
            'eyewear.column.componentType' => ['Componente', 'Component', 'Komponente', 'Composant'],
            'eyewear.column.componentCode' => ['Codice', 'Code', 'Code', 'Code'],
            'eyewear.column.mapping' => ['Colore · calibro', 'Colorway · caliber', 'Farbe · Größe', 'Coloris · calibre'],
            'eyewear.column.thickness' => ['Spessore', 'Thickness', 'Dicke', 'Épaisseur'],
            'eyewear.column.quantityPerUnit' => ['Qtà per pezzo', 'Qty per piece', 'Menge pro Stück', 'Qté par pièce'],
            'eyewear.column.yield' => ['Resa', 'Yield', 'Ausbeute', 'Rendement'],
            'eyewear.column.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'eyewear.column.article' => ['Articolo', 'Article', 'Artikel', 'Article'],
            'eyewear.column.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'eyewear.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'eyewear.column.progress' => ['Avanzamento', 'Progress', 'Fortschritt', 'Avancement'],
            'eyewear.column.eta' => ['Consegna prevista', 'ETA', 'Voraussichtliche Lieferung', 'Livraison prévue'],
            'eyewear.column.from' => ['Da', 'From', 'Von', 'De'],
            'eyewear.column.to' => ['A', 'To', 'An', 'À'],
            'eyewear.column.scrap' => ['Scarto', 'Scrap', 'Ausschuss', 'Rebut'],
            'eyewear.column.ddt' => ['Documento di trasporto', 'Transport document', 'Transportdokument', 'Document de transport'],
            'eyewear.column.required' => ['Richiesto', 'Required', 'Benötigt', 'Requis'],
            'eyewear.column.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'eyewear.column.shortfall' => ['Mancante', 'Shortfall', 'Fehlmenge', 'Manque'],
            'eyewear.column.workshop' => ['Laboratorio', 'Workshop', 'Werkstatt', 'Atelier'],
            'eyewear.column.pieces' => ['Pezzi', 'Pieces', 'Stück', 'Pièces'],
            'eyewear.column.stages' => ['Fasi in corso', 'Open stages', 'Offene Stufen', 'Étapes ouvertes'],
            'eyewear.column.agent' => ['Agente', 'Agent', 'Agent', 'Agent'],
            'eyewear.column.campaign' => ['Campagna', 'Campaign', 'Kampagne', 'Campagne'],
            'eyewear.column.popType' => ['Espositore', 'Display', 'Display', 'Présentoir'],
            'eyewear.column.minQuantity' => ['Pezzi minimi', 'Min units', 'Mindestmenge', 'Qté min'],
            'eyewear.column.minAmount' => ['Importo minimo', 'Min amount', 'Mindestbetrag', 'Montant min'],
            'eyewear.column.minModels' => ['Modelli minimi', 'Min models', 'Mindestmodelle', 'Modèles min'],
            'eyewear.column.freeUnits' => ['Gratuiti', 'Free', 'Gratis', 'Gratuits'],
            'eyewear.column.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'eyewear.column.framework' => ['Regolamento', 'Regulation', 'Verordnung', 'Règlement'],
            'eyewear.column.standard' => ['Norma', 'Standard', 'Norm', 'Norme'],
            'eyewear.column.issuedOn' => ['Emesso il', 'Issued on', 'Ausgestellt am', 'Émis le'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'eyewear.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'eyewear.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'eyewear.action.close' => ['Chiudi', 'Close', 'Schließen', 'Fermer'],
            'eyewear.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'eyewear.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'eyewear.action.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'eyewear.action.newModel' => ['Nuovo modello', 'New model', 'Neues Modell', 'Nouveau modèle'],
            'eyewear.action.addCaliber' => ['Aggiungi calibro', 'Add caliber', 'Größe hinzufügen', 'Ajouter un calibre'],
            'eyewear.action.newColorway' => ['Nuova colorazione', 'New colorway', 'Neue Farbvariante', 'Nouveau coloris'],
            'eyewear.action.generateMatrix' => ['Genera matrice varianti', 'Generate variant matrix', 'Variantenmatrix erzeugen', 'Générer la matrice de variantes'],
            'eyewear.action.previewLaser' => ['Anteprima marcatura laser', 'Preview laser marking', 'Lasermarkierung anzeigen', 'Aperçu du marquage laser'],
            'eyewear.action.newRule' => ['Nuova regola di distinta', 'New BOM rule', 'Neue Stücklistenregel', 'Nouvelle règle de nomenclature'],
            'eyewear.action.newLot' => ['Nuovo lotto', 'New lot', 'Neues Los', 'Nouveau lot'],
            'eyewear.action.explodeBom' => ['Esplodi distinta e verifica scorte', 'Explode BOM and check stock', 'Stückliste auflösen und Bestand prüfen', 'Éclater la nomenclature et vérifier le stock'],
            'eyewear.action.launchLot' => ['Lancia il lotto', 'Launch the lot', 'Los starten', 'Lancer le lot'],
            'eyewear.action.completeStage' => ['Chiudi la fase e passa al successivo', 'Complete stage and hand over', 'Stufe abschließen und weitergeben', 'Clôturer l\'étape et transmettre'],
            'eyewear.action.downloadDdt' => ['Scarica DDT', 'Download DDT', 'DDT herunterladen', 'Télécharger le DDT'],
            'eyewear.action.newBag' => ['Nuova valigia campionario', 'New sample bag', 'Neuer Musterkoffer', 'Nouvelle mallette'],
            'eyewear.action.assignBag' => ['Affida in conto visione', 'Assign in consignment', 'In Kommission übergeben', 'Confier en dépôt'],
            'eyewear.action.addRow' => ['Aggiungi riga', 'Add row', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'eyewear.action.scan' => ['Scansiona', 'Scan', 'Scannen', 'Scanner'],
            'eyewear.action.applyScans' => ['Applica le scansioni', 'Apply the scans', 'Scans anwenden', 'Appliquer les scans'],
            'eyewear.action.closeBag' => ['Chiudi e riconcilia la valigia', 'Close and reconcile the bag', 'Koffer abschließen und abgleichen', 'Clôturer et rapprocher la mallette'],
            'eyewear.action.submitOrder' => ['Invia l\'ordine', 'Submit the order', 'Bestellung senden', 'Envoyer la commande'],
            'eyewear.action.newPopRule' => ['Nuova regola espositori', 'New display rule', 'Neue Displayregel', 'Nouvelle règle de présentoirs'],
            'eyewear.action.generateDocuments' => ['Genera documenti di conformità', 'Generate compliance documents', 'Konformitätsdokumente erzeugen', 'Générer les documents de conformité'],
            'eyewear.action.downloadDeclaration' => ['Scarica dichiarazione di conformità', 'Download declaration of conformity', 'Konformitätserklärung herunterladen', 'Télécharger la déclaration de conformité'],
            'eyewear.action.downloadLabels' => ['Scarica etichette UDI', 'Download UDI labels', 'UDI-Etiketten herunterladen', 'Télécharger les étiquettes UDI'],
            'eyewear.action.downloadLeaflet' => ['Scarica foglio filtri solari', 'Download solar filter leaflet', 'Sonnenfilter-Merkblatt herunterladen', 'Télécharger la notice des filtres solaires'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sections(): array
    {
        return [
            'eyewear.section.dashboardSubtitle' => ['Catalogo, lotti e lavorazioni presso i laboratori esterni.', 'Catalogue, lots and the work at the external workshops.', 'Katalog, Lose und Arbeiten bei den externen Werkstätten.', 'Catalogue, lots et travaux chez les ateliers externes.'],
            'eyewear.section.workInProgress' => ['Lavorazioni in corso per laboratorio', 'Work in progress per workshop', 'Laufende Arbeiten je Werkstatt', 'Travaux en cours par atelier'],
            'eyewear.section.collectionSubtitle' => ['Modelli con dati normativi, griglia calibri, colorazioni e matrice modello × colore × calibro × lente.', 'Models with regulatory data, caliber grid, colorways and the model × colour × caliber × lens matrix.', 'Modelle mit regulatorischen Daten, Größenraster, Farbvarianten und der Matrix Modell × Farbe × Größe × Glas.', 'Modèles avec données réglementaires, grille de calibres, coloris et matrice modèle × coloris × calibre × verre.'],
            'eyewear.section.modelForm' => ['Modello di collezione', 'Collection model', 'Kollektionsmodell', 'Modèle de collection'],
            'eyewear.section.colorwayForm' => ['Colorazione', 'Colorway', 'Farbvariante', 'Coloris'],
            'eyewear.section.calibers' => ['Griglia calibri (occhio □ ponte - asta)', 'Caliber grid (eye □ bridge - temple)', 'Größenraster (Glas □ Steg - Bügel)', 'Grille de calibres (œil □ pont - branche)'],
            'eyewear.section.colorways' => ['Colorazioni', 'Colorways', 'Farbvarianten', 'Coloris'],
            'eyewear.section.generateMatrix' => ['Matrice varianti 4D', '4D variant matrix', '4D-Variantenmatrix', 'Matrice de variantes 4D'],
            'eyewear.section.laserPreview' => ['Marcatura laser delle aste interne', 'Laser marking of the inner temples', 'Lasermarkierung der Bügelinnenseiten', 'Marquage laser de l\'intérieur des branches'],
            'eyewear.section.variants' => ['Varianti, codici e giacenze', 'Variants, codes and stock', 'Varianten, Codes und Bestände', 'Variantes, codes et stocks'],
            'eyewear.section.bomSubtitle' => ['Struttura neutra del modello e mappatura colore / calibro su lastre, finiture, lenti e confezioni.', 'Neutral structure of the model and the colour / caliber mapping to sheets, finishes, lenses and packaging.', 'Neutrale Modellstruktur und Zuordnung Farbe / Größe zu Platten, Veredelungen, Gläsern und Verpackung.', 'Structure neutre du modèle et association coloris / calibre aux plaques, finitions, verres et emballages.'],
            'eyewear.section.bomMatrix' => ['Matrice colore × calibro', 'Colour × caliber matrix', 'Matrix Farbe × Größe', 'Matrice coloris × calibre'],
            'eyewear.section.bomRules' => ['Regole di distinta', 'BOM rules', 'Stücklistenregeln', 'Règles de nomenclature'],
            'eyewear.section.ruleForm' => ['Regola di distinta base', 'Bill of materials rule', 'Stücklistenregel', 'Règle de nomenclature'],
            'eyewear.section.lotsSubtitle' => ['Esplosione della distinta, lancio e fasi di conto lavoro concatenate con triangolazione tra laboratori.', 'BOM explosion, launch and chained subcontracting stages with triangulation between workshops.', 'Stücklistenauflösung, Start und verkettete Lohnfertigungsstufen mit Streckengeschäft zwischen Werkstätten.', 'Éclatement de la nomenclature, lancement et étapes de sous-traitance enchaînées avec triangulation entre ateliers.'],
            'eyewear.section.lotForm' => ['Nuovo lotto di produzione', 'New production lot', 'Neues Produktionslos', 'Nouveau lot de production'],
            'eyewear.section.stageWorkshops' => ['Laboratorio di ogni fase', 'Workshop of every stage', 'Werkstatt jeder Stufe', 'Atelier de chaque étape'],
            'eyewear.section.pipeline' => ['Fasi del lotto', 'Lot stages', 'Stufen des Loses', 'Étapes du lot'],
            'eyewear.section.transfers' => ['Passaggi tra laboratori', 'Hand overs between workshops', 'Übergaben zwischen Werkstätten', 'Transferts entre ateliers'],
            'eyewear.section.transferForm' => ['Chiusura fase e passaggio', 'Stage completion and hand over', 'Stufenabschluss und Übergabe', 'Clôture d\'étape et transfert'],
            'eyewear.section.bagsSubtitle' => ['Valigie e trolley in conto visione agli agenti, vassoio per vassoio, e riconciliazione di fine stagione.', 'Bags and trolleys in consignment to the agents, tray by tray, and end of season reconciliation.', 'Koffer und Trolleys in Kommission bei den Agenten, Tablett für Tablett, und Saisonabgleich.', 'Mallettes et trolleys en dépôt chez les agents, plateau par plateau, et rapprochement de fin de saison.'],
            'eyewear.section.bagForm' => ['Valigia campionario', 'Sample bag', 'Musterkoffer', 'Mallette d\'échantillons'],
            'eyewear.section.trays' => ['Vassoi', 'Trays', 'Tabletts', 'Plateaux'],
            'eyewear.section.closeBag' => ['Chiusura di fine stagione', 'End of season closing', 'Saisonabschluss', 'Clôture de fin de saison'],
            'eyewear.section.tradeFairSubtitle' => ['Inserimento rapido ordini con codice coda di topo, pronta consegna contro prossimo lotto e espositori omaggio.', 'Rapid order entry with hang tag barcode, ready stock against the next lot and free displays.', 'Schnelle Bestellerfassung mit Hangtag-Barcode, Lagerware gegen nächstes Los und kostenlose Displays.', 'Saisie rapide des commandes avec code étiquette, stock prêt contre prochain lot et présentoirs offerts.'],
            'eyewear.section.order' => ['Ordine', 'Order', 'Bestellung', 'Commande'],
            'eyewear.section.popEligibility' => ['Espositori e couvette omaggio', 'Free displays and couvettes', 'Gratis-Displays und Couvetten', 'Présentoirs et couvettes offerts'],
            'eyewear.section.popRules' => ['Regole espositori', 'Display rules', 'Displayregeln', 'Règles de présentoirs'],
            'eyewear.section.popForm' => ['Regola espositori', 'Display rule', 'Displayregel', 'Règle de présentoirs'],
            'eyewear.section.complianceSubtitle' => ['Dichiarazioni di conformità MDR / DPI, etichette UDI GS1-128 e fogli filtri solari multilingue.', 'MDR / PPE declarations of conformity, GS1-128 UDI labels and multilingual solar filter leaflets.', 'MDR- / PSA-Konformitätserklärungen, GS1-128-UDI-Etiketten und mehrsprachige Sonnenfilter-Merkblätter.', 'Déclarations de conformité MDR / EPI, étiquettes UDI GS1-128 et notices multilingues des filtres solaires.'],
            'eyewear.section.udiLabels' => ['Etichette UDI', 'UDI labels', 'UDI-Etiketten', 'Étiquettes UDI'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'eyewear.message.modelSaved' => ['Il modello è stato salvato.', 'The model was saved.', 'Das Modell wurde gespeichert.', 'Le modèle a été enregistré.'],
            'eyewear.message.modelDeleted' => ['Il modello è stato eliminato.', 'The model was deleted.', 'Das Modell wurde gelöscht.', 'Le modèle a été supprimé.'],
            'eyewear.message.caliberAdded' => ['Il calibro è stato aggiunto.', 'The caliber was added.', 'Die Größe wurde hinzugefügt.', 'Le calibre a été ajouté.'],
            'eyewear.message.caliberRemoved' => ['Il calibro è stato rimosso.', 'The caliber was removed.', 'Die Größe wurde entfernt.', 'Le calibre a été retiré.'],
            'eyewear.message.colorwaySaved' => ['La colorazione è stata salvata.', 'The colorway was saved.', 'Die Farbvariante wurde gespeichert.', 'Le coloris a été enregistré.'],
            'eyewear.message.colorwayRemoved' => ['La colorazione è stata rimossa.', 'The colorway was removed.', 'Die Farbvariante wurde entfernt.', 'Le coloris a été retiré.'],
            'eyewear.message.matrixGenerated' => ['La matrice delle varianti è stata generata.', 'The variant matrix was generated.', 'Die Variantenmatrix wurde erzeugt.', 'La matrice des variantes a été générée.'],
            'eyewear.message.matrixResult' => ['{created} varianti create, {existing} già presenti.', '{created} variants created, {existing} already existed.', '{created} Varianten erstellt, {existing} bereits vorhanden.', '{created} variantes créées, {existing} déjà présentes.'],
            'eyewear.message.ruleSaved' => ['La regola di distinta è stata salvata.', 'The BOM rule was saved.', 'Die Stücklistenregel wurde gespeichert.', 'La règle de nomenclature a été enregistrée.'],
            'eyewear.message.ruleDeleted' => ['La regola di distinta è stata rimossa.', 'The BOM rule was removed.', 'Die Stücklistenregel wurde entfernt.', 'La règle de nomenclature a été retirée.'],
            'eyewear.message.explosion' => ['Da avviare {start} pezzi (scarti fisiologici inclusi), consegna prevista {eta}.', 'Start {start} pieces (physiological scrap included), expected delivery {eta}.', '{start} Stück starten (inkl. physiologischem Ausschuss), voraussichtliche Lieferung {eta}.', 'Lancer {start} pièces (rebuts physiologiques inclus), livraison prévue {eta}.'],
            'eyewear.message.lotLaunched' => ['Il lotto è stato lanciato in produzione.', 'The lot was launched into production.', 'Das Los wurde in die Produktion gegeben.', 'Le lot a été lancé en production.'],
            'eyewear.message.stageTransferred' => ['La fase è stata chiusa e i semilavorati sono passati alla successiva.', 'The stage was completed and the semi-finished frames moved on.', 'Die Stufe wurde abgeschlossen und die Halbfabrikate weitergegeben.', 'L\'étape a été clôturée et les montures semi-finies sont passées à la suivante.'],
            'eyewear.message.stageTransferredOverScrap' => ['Fase chiusa: lo scarto supera la soglia di tolleranza, verifica il laboratorio.', 'Stage completed: the scrap is above the tolerance, check the workshop.', 'Stufe abgeschlossen: Der Ausschuss liegt über der Toleranz, prüfen Sie die Werkstatt.', 'Étape clôturée : le rebut dépasse la tolérance, vérifiez l\'atelier.'],
            'eyewear.message.bagAssigned' => ['La valigia è stata affidata in conto visione.', 'The bag was assigned in consignment.', 'Der Koffer wurde in Kommission übergeben.', 'La mallette a été confiée en dépôt.'],
            'eyewear.message.pendingScans' => ['{count} pezzi scansionati in attesa di essere applicati.', '{count} scanned pieces waiting to be applied.', '{count} gescannte Stücke warten auf die Anwendung.', '{count} pièces scannées en attente d\'application.'],
            'eyewear.message.bagReconciled' => ['La valigia è stata riconciliata.', 'The bag was reconciled.', 'Der Koffer wurde abgeglichen.', 'La mallette a été rapprochée.'],
            'eyewear.message.reconcileSummary' => ['Resi {returned} (di cui outlet {outlet}), mancanti {missing} per {amount}.', 'Returned {returned} (outlet {outlet}), missing {missing} worth {amount}.', 'Zurück {returned} (davon Outlet {outlet}), fehlend {missing} im Wert von {amount}.', 'Rendus {returned} (dont outlet {outlet}), manquants {missing} pour {amount}.'],
            'eyewear.message.invoiced' => ['Fattura emessa', 'Invoice issued', 'Rechnung ausgestellt', 'Facture émise'],
            'eyewear.message.orderSubmitted' => ['L\'ordine è stato registrato.', 'The order was recorded.', 'Die Bestellung wurde erfasst.', 'La commande a été enregistrée.'],
            'eyewear.message.popRuleSaved' => ['La regola espositori è stata salvata.', 'The display rule was saved.', 'Die Displayregel wurde gespeichert.', 'La règle de présentoirs a été enregistrée.'],
            'eyewear.message.popRuleDeleted' => ['La regola espositori è stata rimossa.', 'The display rule was removed.', 'Die Displayregel wurde entfernt.', 'La règle de présentoirs a été retirée.'],
            'eyewear.message.complianceGenerated' => ['I documenti di conformità sono stati generati.', 'The compliance documents were generated.', 'Die Konformitätsdokumente wurden erzeugt.', 'Les documents de conformité ont été générés.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'eyewear.kpi.models' => ['Modelli attivi', 'Active models', 'Aktive Modelle', 'Modèles actifs'],
            'eyewear.kpi.variants' => ['Varianti', 'Variants', 'Varianten', 'Variantes'],
            'eyewear.kpi.readyVariants' => ['Varianti in pronta consegna', 'Variants ready to ship', 'Sofort lieferbare Varianten', 'Variantes prêtes à expédier'],
            'eyewear.kpi.inProductionVariants' => ['Varianti in produzione', 'Variants in production', 'Varianten in Produktion', 'Variantes en production'],
            'eyewear.kpi.openLots' => ['Lotti aperti', 'Open lots', 'Offene Lose', 'Lots ouverts'],
            'eyewear.kpi.piecesInProgress' => ['Pezzi in lavorazione', 'Pieces in progress', 'Stücke in Bearbeitung', 'Pièces en cours'],
            'eyewear.kpi.openBags' => ['Valigie aperte', 'Open bags', 'Offene Koffer', 'Mallettes ouvertes'],
            'eyewear.kpi.framesInConsignment' => ['Montature in conto visione', 'Frames in consignment', 'Fassungen in Kommission', 'Montures en dépôt'],
            'eyewear.kpi.orders' => ['Ordini B2B', 'B2B orders', 'B2B-Bestellungen', 'Commandes B2B'],
            'eyewear.kpi.complianceRecords' => ['Dichiarazioni di conformità', 'Declarations of conformity', 'Konformitätserklärungen', 'Déclarations de conformité'],
            'eyewear.alert.overScrap' => ['{count} fasi chiuse con scarto oltre la soglia di tolleranza.', '{count} stages closed with scrap above the tolerance.', '{count} Stufen mit Ausschuss über der Toleranz abgeschlossen.', '{count} étapes clôturées avec un rebut supérieur à la tolérance.'],
            'eyewear.alert.shortfall' => ['Mancano {count} materiali a magazzino: abilita il lancio con scorte insufficienti per procedere.', '{count} materials are short in stock: enable the launch with insufficient stock to proceed.', '{count} Materialien fehlen im Lager: Aktivieren Sie den Start mit Fehlbestand, um fortzufahren.', '{count} matières manquent en stock : activez le lancement avec stock insuffisant pour continuer.'],
            'eyewear.hint.closeBag' => ['I pezzi non scansionati diventano mancanti: scegli come addebitarli e dove caricare i resi outlet.', 'Pieces not scanned become missing: choose how to charge them and where to load the outlet returns.', 'Nicht gescannte Stücke gelten als fehlend: Wählen Sie die Belastung und das Lager für Outlet-Rückgaben.', 'Les pièces non scannées deviennent manquantes : choisissez la facturation et l\'entrepôt des retours outlet.'],
            'eyewear.hint.emptyOrder' => ['Scansiona una coda di topo o aggiungi una variante dal catalogo.', 'Scan a hang tag or add a variant from the catalogue.', 'Scannen Sie einen Hangtag oder fügen Sie eine Variante aus dem Katalog hinzu.', 'Scannez une étiquette ou ajoutez une variante du catalogue.'],
            'eyewear.hint.popMissing' => ['Mancano {quantity} pezzi, {amount} di importo e {models} modelli.', 'Missing {quantity} units, {amount} in value and {models} models.', 'Es fehlen {quantity} Stück, {amount} Betrag und {models} Modelle.', 'Il manque {quantity} pièces, {amount} de montant et {models} modèles.'],
            'eyewear.label.inHouse' => ['Interno', 'In house', 'Intern', 'En interne'],
            'eyewear.label.leftTemple' => ['Asta sinistra', 'Left temple', 'Linker Bügel', 'Branche gauche'],
            'eyewear.label.rightTemple' => ['Asta destra', 'Right temple', 'Rechter Bügel', 'Branche droite'],
            'eyewear.label.start' => ['Avviati', 'Started', 'Gestartet', 'Lancées'],
            'eyewear.label.good' => ['buoni', 'good', 'gut', 'bonnes'],
            'eyewear.label.scrap' => ['scarto', 'scrap', 'Ausschuss', 'rebut'],
            'eyewear.label.piecesIn' => ['pezzi in ingresso', 'pieces in', 'Stück Eingang', 'pièces en entrée'],
            'eyewear.label.tray' => ['Vassoio', 'Tray', 'Tablett', 'Plateau'],
            'eyewear.label.nextLot' => ['prossimo lotto', 'next lot', 'nächstes Los', 'prochain lot'],
            'eyewear.label.ready' => ['pronti', 'ready', 'bereit', 'prêts'],
            'eyewear.label.production' => ['in produzione', 'in production', 'in Produktion', 'en production'],
            'eyewear.label.pieces' => ['pezzi', 'pieces', 'Stück', 'pièces'],
            'eyewear.label.earned' => ['Ottenuto', 'Earned', 'Erreicht', 'Obtenu'],
            'eyewear.label.standard' => ['Standard', 'Standard', 'Standard', 'Standard'],
            'eyewear.label.labelsCount' => ['{count} etichette UDI', '{count} UDI labels', '{count} UDI-Etiketten', '{count} étiquettes UDI'],
        ];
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
}
