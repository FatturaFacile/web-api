<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the dangerous goods module (Mod 236, issue 482) in it / en / de / fr: API messages and errors (ADR.ERR, ADR.MSG), the warnings and the
 * requirements of the ADR checks (ADR.WARN, ADR.REQ), the reasons of the mixed loading rules (ADR.REASON), the printed documents (ADR.PRINT, ADR.INSTR,
 * ADR.LEDGER), the e-mail of the safety data sheets (ADR.MAIL), the enumeration labels (ADR.V), the GHS pictograms and the H / P statements (ADR.GHS, ADR.H,
 * ADR.P) and the labels of the Angular screens (NAV, PAGE_TITLE, ADR.UI). Each entry is [it, en, de, fr]. The Italian text serves it-CH and it-IT, the German
 * text de-CH and the French text fr-CH. Legal and technical acronyms (ADR, SDR, RID, UN, SDS, REACH, OPChim, UFI, CFP, GHS, CLP, LQ, EQ, CAS, SZID) stay
 * untranslated. Placeholders are written {name}. The frontend keys NAV.* and PAGE_TITLE.* are served by the frontend dictionary only.
 */
final class AdrReachSdsTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::errors(),
            self::messages(),
            self::warnings(),
            self::reasons(),
            self::printing(),
            self::instructions(),
            self::mailAndLedger(),
            self::values(),
            self::screens(),
            self::profileInterface(),
            self::panelInterface(),
            AdrHazardPhraseData::definitions(),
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
    private static function navigation(): array
    {
        return [
            'NAV.ADR' => ['Merci pericolose (ADR)', 'Dangerous goods (ADR)', 'Gefahrgut (ADR)', 'Matières dangereuses (ADR)'],
            'NAV.ADR_CATALOG' => ['Catalogo UN', 'UN catalogue', 'UN-Katalog', 'Catalogue ONU'],
            'NAV.ADR_SIMULATOR' => ['Simulatore regola dei 1.000 punti', '1,000 point rule simulator', 'Simulator 1000-Punkte-Regel', 'Simulateur de la règle des 1 000 points'],
            'NAV.ADR_LEDGER' => ['Registro invio SDS', 'SDS dispatch ledger', 'SDS-Versandregister', 'Registre d’envoi des FDS'],
            'NAV.ADR_EQUIPMENT' => ['Conducenti e veicoli ADR', 'ADR drivers and vehicles', 'ADR-Fahrer und Fahrzeuge', 'Conducteurs et véhicules ADR'],
            'PAGE_TITLE.ADR_CATALOG' => ['Catalogo UN ADR', 'ADR UN catalogue', 'ADR-UN-Katalog', 'Catalogue ONU ADR'],
            'PAGE_TITLE.ADR_SIMULATOR' => ['Simulatore ADR 1.1.3.6 (regola dei 1.000 punti)', 'ADR 1.1.3.6 simulator (1,000 point rule)', 'ADR-1.1.3.6-Simulator (1000-Punkte-Regel)', 'Simulateur ADR 1.1.3.6 (règle des 1 000 points)'],
            'PAGE_TITLE.ADR_LEDGER' => ['Registro probatorio invio schede di sicurezza (REACH / OPChim)', 'Evidentiary ledger of the safety data sheets (REACH / OPChim)', 'Nachweisregister der Sicherheitsdatenblätter (REACH / OPChim)', 'Registre probatoire des fiches de données de sécurité (REACH / OPChim)'],
            'PAGE_TITLE.ADR_EQUIPMENT' => ['Patentini ADR dei conducenti e dotazioni dei veicoli', 'ADR driver certificates and vehicle equipment', 'ADR-Bescheinigungen der Fahrer und Fahrzeugausrüstung', 'Certificats ADR des conducteurs et équipement des véhicules'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'ADR.ERR.MIXED_LOADING_PROHIBITED' => ['Carico misto vietato (ADR 7.5.2): nel documento sono presenti merci che non possono essere caricate insieme.', 'Mixed loading is prohibited (ADR 7.5.2): the document loads goods together that must not be loaded together.', 'Zusammenladeverbot (ADR 7.5.2): Das Dokument enthält Güter, die nicht zusammen verladen werden dürfen.', 'Chargement en commun interdit (ADR 7.5.2): le document charge ensemble des marchandises qui ne peuvent pas l’être.'],
            'ADR.ERR.UN_ENTRY_REQUIRED' => ['Una merce pericolosa richiede una voce del catalogo UN.', 'A dangerous good needs a UN catalogue entry.', 'Ein Gefahrgut benötigt einen UN-Katalogeintrag.', 'Une marchandise dangereuse exige une entrée du catalogue ONU.'],
            'ADR.ERR.CATALOG_ENTRY_NOT_FOUND' => ['Voce del catalogo UN non trovata.', 'UN catalogue entry not found.', 'UN-Katalogeintrag nicht gefunden.', 'Entrée du catalogue ONU introuvable.'],
            'ADR.ERR.LIMITED_QUANTITY_NOT_ALLOWED' => ['La voce UN {un_number} non ammette le quantità limitate (LQ).', 'UN entry {un_number} does not allow limited quantities (LQ).', 'Der UN-Eintrag {un_number} lässt keine begrenzten Mengen (LQ) zu.', 'L’entrée ONU {un_number} n’admet pas les quantités limitées (LQ).'],
            'ADR.ERR.PRODUCT_NOT_FOUND' => ['Prodotto non trovato.', 'Product not found.', 'Produkt nicht gefunden.', 'Produit introuvable.'],
            'ADR.ERR.CATALOG_DUPLICATE' => ['Esiste già una voce {key} nel catalogo dell’azienda.', 'An entry {key} already exists in the company catalogue.', 'Im Katalog des Unternehmens existiert bereits ein Eintrag {key}.', 'Une entrée {key} existe déjà dans le catalogue de l’entreprise.'],
            'ADR.ERR.CATALOG_ENTRY_IN_USE' => ['La voce UN {un_number} è usata da almeno un prodotto e non può essere eliminata.', 'UN entry {un_number} is used by a product and cannot be deleted.', 'Der UN-Eintrag {un_number} wird von einem Produkt verwendet und kann nicht gelöscht werden.', 'L’entrée ONU {un_number} est utilisée par un produit et ne peut pas être supprimée.'],
            'ADR.ERR.CATALOG_ENTRY_READ_ONLY' => ['La voce UN {un_number} fa parte del catalogo di riferimento e non è modificabile.', 'UN entry {un_number} belongs to the reference catalogue and cannot be changed.', 'Der UN-Eintrag {un_number} gehört zum Referenzkatalog und kann nicht geändert werden.', 'L’entrée ONU {un_number} appartient au catalogue de référence et ne peut pas être modifiée.'],
            'ADR.ERR.SDS_NO_ACTIVE_REVISION' => ['Il prodotto non ha una scheda di sicurezza attiva.', 'The product has no active safety data sheet.', 'Das Produkt hat kein aktives Sicherheitsdatenblatt.', 'Le produit n’a pas de fiche de données de sécurité active.'],
            'ADR.ERR.CUSTOMER_NOT_FOUND' => ['Cliente non trovato.', 'Customer not found.', 'Kunde nicht gefunden.', 'Client introuvable.'],
            'ADR.ERR.SDS_REVISION_NOT_FOUND' => ['Revisione della scheda di sicurezza non trovata.', 'Safety data sheet revision not found.', 'Revision des Sicherheitsdatenblatts nicht gefunden.', 'Révision de la fiche de données de sécurité introuvable.'],
            'ADR.ERR.SDS_VERSION_EXISTS' => ['La versione {version} della scheda in lingua {language} esiste già.', 'Version {version} of the {language} sheet already exists.', 'Die Version {version} des Datenblatts in der Sprache {language} existiert bereits.', 'La version {version} de la fiche en langue {language} existe déjà.'],
            'ADR.ERR.SDS_REVISION_NOT_DRAFT' => ['La revisione {version} non è una bozza e non può essere pubblicata.', 'Revision {version} is not a draft and cannot be published.', 'Die Revision {version} ist kein Entwurf und kann nicht veröffentlicht werden.', 'La révision {version} n’est pas un brouillon et ne peut pas être publiée.'],
            'ADR.ERR.SDS_FILE_MISSING' => ['Il file PDF della scheda di sicurezza non è disponibile.', 'The PDF file of the safety data sheet is not available.', 'Die PDF-Datei des Sicherheitsdatenblatts ist nicht verfügbar.', 'Le fichier PDF de la fiche de données de sécurité n’est pas disponible.'],
            'ADR.ERR.DRIVER_NOT_FOUND' => ['Patentino del conducente non trovato.', 'Driver certificate not found.', 'Fahrerbescheinigung nicht gefunden.', 'Certificat du conducteur introuvable.'],
            'ADR.ERR.VEHICLE_NOT_FOUND' => ['Veicolo non trovato.', 'Vehicle not found.', 'Fahrzeug nicht gefunden.', 'Véhicule introuvable.'],
            'ADR.ERR.NO_DANGEROUS_GOODS' => ['Il documento non contiene merci pericolose.', 'The document contains no dangerous goods.', 'Das Dokument enthält kein Gefahrgut.', 'Le document ne contient pas de marchandises dangereuses.'],
            'ADR.ERR.DELIVERY_NOTE_NOT_FOUND' => ['Documento di trasporto non trovato.', 'Delivery note not found.', 'Lieferschein nicht gefunden.', 'Bon de livraison introuvable.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'ADR.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'ADR.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'ADR.MSG.catalog_saved' => ['Voce del catalogo UN salvata.', 'UN catalogue entry saved.', 'UN-Katalogeintrag gespeichert.', 'Entrée du catalogue ONU enregistrée.'],
            'ADR.MSG.catalog_deleted' => ['Voce del catalogo UN eliminata.', 'UN catalogue entry deleted.', 'UN-Katalogeintrag gelöscht.', 'Entrée du catalogue ONU supprimée.'],
            'ADR.MSG.profile_saved' => ['Profilo merci pericolose salvato.', 'Dangerous goods profile saved.', 'Gefahrgutprofil gespeichert.', 'Profil de marchandises dangereuses enregistré.'],
            'ADR.MSG.simulated' => ['Simulazione ADR calcolata.', 'ADR simulation calculated.', 'ADR-Simulation berechnet.', 'Simulation ADR calculée.'],
            'ADR.MSG.assigned' => ['Conducente e veicolo assegnati.', 'Driver and vehicle assigned.', 'Fahrer und Fahrzeug zugewiesen.', 'Conducteur et véhicule affectés.'],
            'ADR.MSG.revision_saved' => ['Revisione della scheda di sicurezza caricata come bozza.', 'Safety data sheet revision uploaded as a draft.', 'Revision des Sicherheitsdatenblatts als Entwurf hochgeladen.', 'Révision de la fiche de données de sécurité téléversée en brouillon.'],
            'ADR.MSG.revision_published' => ['Revisione pubblicata: l’invio ai clienti è in corso.', 'Revision published: the dispatch to the customers is under way.', 'Revision veröffentlicht: Der Versand an die Kunden läuft.', 'Révision publiée: l’envoi aux clients est en cours.'],
            'ADR.MSG.sds_sent' => ['Scheda di sicurezza accodata per l’invio.', 'Safety data sheet queued for dispatch.', 'Sicherheitsdatenblatt zum Versand eingereiht.', 'Fiche de données de sécurité mise en file d’envoi.'],
            'ADR.MSG.driver_saved' => ['Patentino ADR salvato.', 'ADR certificate saved.', 'ADR-Bescheinigung gespeichert.', 'Certificat ADR enregistré.'],
            'ADR.MSG.driver_deleted' => ['Patentino ADR eliminato.', 'ADR certificate deleted.', 'ADR-Bescheinigung gelöscht.', 'Certificat ADR supprimé.'],
            'ADR.MSG.vehicle_saved' => ['Dotazione ADR del veicolo salvata.', 'Vehicle ADR equipment saved.', 'ADR-Ausrüstung des Fahrzeugs gespeichert.', 'Équipement ADR du véhicule enregistré.'],
            'ADR.MSG.vehicle_deleted' => ['Dotazione ADR del veicolo eliminata.', 'Vehicle ADR equipment deleted.', 'ADR-Ausrüstung des Fahrzeugs gelöscht.', 'Équipement ADR du véhicule supprimé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function warnings(): array
    {
        return [
            'ADR.WARN.INVALID_TRANSPORT_CATEGORY' => ['Categoria di trasporto non valida per UN {un_number}: trattata come categoria 0.', 'Invalid transport category for UN {un_number}: treated as category 0.', 'Ungültige Beförderungskategorie für UN {un_number}: wie Kategorie 0 behandelt.', 'Catégorie de transport non valide pour ONU {un_number}: traitée comme catégorie 0.'],
            'ADR.WARN.DENSITY_MISSING' => ['Densità mancante per UN {un_number}: 1 L è contato come 1 kg.', 'Density missing for UN {un_number}: 1 L is counted as 1 kg.', 'Dichte fehlt für UN {un_number}: 1 L wird als 1 kg gezählt.', 'Densité manquante pour ONU {un_number}: 1 L est compté comme 1 kg.'],
            'ADR.WARN.CATEGORY_ZERO_PRESENT' => ['Presenti merci di categoria 0: ADR completo con qualsiasi quantità.', 'Category 0 goods present: the full ADR applies for any quantity.', 'Güter der Kategorie 0 vorhanden: Das volle ADR gilt bei jeder Menge.', 'Marchandises de catégorie 0 présentes: l’ADR complet s’applique quelle que soit la quantité.'],
            'ADR.WARN.FULL_ADR_REQUIRED' => ['Totale {total_points} punti (soglia {threshold}): si applica l’ADR completo.', 'Total {total_points} points (threshold {threshold}): the full ADR applies.', 'Summe {total_points} Punkte (Grenzwert {threshold}): Das volle ADR gilt.', 'Total {total_points} points (seuil {threshold}): l’ADR complet s’applique.'],
            'ADR.WARN.LQ_GROSS_MASS_EXCEEDED' => ['Quantità limitate: massa lorda {gross_kg} kg oltre il limite di {limit_kg} kg (ADR 3.4.13).', 'Limited quantities: gross mass {gross_kg} kg above the {limit_kg} kg limit (ADR 3.4.13).', 'Begrenzte Mengen: Bruttomasse {gross_kg} kg über der Grenze von {limit_kg} kg (ADR 3.4.13).', 'Quantités limitées: masse brute {gross_kg} kg au-delà de la limite de {limit_kg} kg (ADR 3.4.13).'],
            'ADR.WARN.UN_ENTRY_MISSING' => ['Un prodotto pericoloso non ha una voce UN assegnata e non entra nel calcolo.', 'A dangerous product has no UN entry assigned and is left out of the calculation.', 'Einem Gefahrgutprodukt ist kein UN-Eintrag zugeordnet, es fließt nicht in die Berechnung ein.', 'Un produit dangereux n’a pas d’entrée ONU et n’entre pas dans le calcul.'],
            'ADR.WARN.MIXED_LOADING_SEGREGATION' => ['Carico misto condizionato: serve una segregazione tra le classi {class_a} e {class_b}.', 'Conditional mixed loading: the classes {class_a} and {class_b} need a segregation.', 'Bedingtes Zusammenladen: Zwischen den Klassen {class_a} und {class_b} ist eine Trennung nötig.', 'Chargement en commun conditionnel: une ségrégation est requise entre les classes {class_a} et {class_b}.'],
            'ADR.WARN.DRIVER_CERTIFICATE_MISSING' => ['Nessun patentino ADR assegnato al conducente.', 'No ADR certificate is assigned to the driver.', 'Dem Fahrer ist keine ADR-Bescheinigung zugewiesen.', 'Aucun certificat ADR n’est affecté au conducteur.'],
            'ADR.WARN.DRIVER_CFP_EXPIRED' => ['Il patentino ADR di {driver} è scaduto il {expiry}.', 'The ADR certificate of {driver} expired on {expiry}.', 'Die ADR-Bescheinigung von {driver} ist am {expiry} abgelaufen.', 'Le certificat ADR de {driver} a expiré le {expiry}.'],
            'ADR.WARN.DRIVER_CFP_CLASS_NOT_COVERED' => ['Il patentino ADR di {driver} non copre le classi {classes}.', 'The ADR certificate of {driver} does not cover the classes {classes}.', 'Die ADR-Bescheinigung von {driver} deckt die Klassen {classes} nicht ab.', 'Le certificat ADR de {driver} ne couvre pas les classes {classes}.'],
            'ADR.WARN.VEHICLE_PROFILE_MISSING' => ['Nessun veicolo ADR assegnato al trasporto.', 'No ADR vehicle is assigned to the transport.', 'Dem Transport ist kein ADR-Fahrzeug zugewiesen.', 'Aucun véhicule ADR n’est affecté au transport.'],
            'ADR.WARN.ORANGE_PLATES_MISSING' => ['Il veicolo {plate} non ha i pannelli arancioni.', 'Vehicle {plate} has no orange plates.', 'Das Fahrzeug {plate} hat keine orangefarbenen Tafeln.', 'Le véhicule {plate} n’a pas de panneaux orange.'],
            'ADR.WARN.ADR_KIT_MISSING' => ['Il veicolo {plate} non ha la dotazione di sicurezza ADR.', 'Vehicle {plate} has no ADR safety equipment kit.', 'Das Fahrzeug {plate} hat keine ADR-Sicherheitsausrüstung.', 'Le véhicule {plate} n’a pas l’équipement de sécurité ADR.'],
            'ADR.WARN.VEHICLE_CERTIFICATE_EXPIRED' => ['Il certificato ADR del veicolo {plate} è scaduto il {expiry}.', 'The ADR certificate of vehicle {plate} expired on {expiry}.', 'Das ADR-Zulassungszeugnis des Fahrzeugs {plate} ist am {expiry} abgelaufen.', 'Le certificat ADR du véhicule {plate} a expiré le {expiry}.'],
            'ADR.WARN.TUNNEL_CATEGORY_FORBIDDEN' => ['Il codice di restrizione ({code}) vieta il passaggio nelle gallerie di categoria {category}.', 'The restriction code ({code}) forbids passage through category {category} tunnels.', 'Der Beschränkungscode ({code}) verbietet die Durchfahrt durch Tunnel der Kategorie {category}.', 'Le code de restriction ({code}) interdit le passage dans les tunnels de catégorie {category}.'],
            'ADR.REQ.ORANGE_PLATES' => ['Pannelli arancioni sul veicolo', 'Orange-coloured plates on the vehicle', 'Orangefarbene Tafeln am Fahrzeug', 'Panneaux de couleur orange sur le véhicule'],
            'ADR.REQ.ADR_EQUIPMENT_KIT' => ['Dotazione di sicurezza ADR (borsa ADR)', 'ADR safety equipment kit', 'ADR-Sicherheitsausrüstung', 'Équipement de sécurité ADR'],
            'ADR.REQ.WRITTEN_INSTRUCTIONS' => ['Istruzioni scritte ADR 5.4.3 in cabina', 'ADR 5.4.3 instructions in writing in the cab', 'Schriftliche Weisungen nach ADR 5.4.3 im Fahrerhaus', 'Consignes écrites ADR 5.4.3 dans la cabine'],
            'ADR.REQ.DRIVER_CFP_ADR' => ['Patentino ADR (CFP) valido per le classi trasportate', 'Valid ADR driver certificate (CFP) for the loaded classes', 'Gültige ADR-Bescheinigung (CFP) für die geladenen Klassen', 'Certificat ADR (CFP) valide pour les classes chargées'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reasons(): array
    {
        return [
            'ADR.REASON.EXPLOSIVES_ISOLATED' => ['Gli esplosivi della classe 1 non si caricano con altre classi (ADR 7.5.2.1).', 'Class 1 explosives are not loaded with other classes (ADR 7.5.2.1).', 'Explosivstoffe der Klasse 1 werden nicht mit anderen Klassen zusammengeladen (ADR 7.5.2.1).', 'Les explosifs de la classe 1 ne se chargent pas avec d’autres classes (ADR 7.5.2.1).'],
            'ADR.REASON.OXIDISER_FLAMMABLE_LIQUID' => ['Comburenti (5.1) e liquidi infiammabili (3): carico in comune vietato.', 'Oxidisers (5.1) and flammable liquids (3): loading together is prohibited.', 'Oxidierende Stoffe (5.1) und entzündbare Flüssigkeiten (3): Zusammenladen verboten.', 'Comburants (5.1) et liquides inflammables (3): chargement en commun interdit.'],
            'ADR.REASON.OXIDISER_FLAMMABLE_SOLID' => ['Comburenti (5.1) e solidi infiammabili (4.1): carico in comune vietato.', 'Oxidisers (5.1) and flammable solids (4.1): loading together is prohibited.', 'Oxidierende Stoffe (5.1) und entzündbare feste Stoffe (4.1): Zusammenladen verboten.', 'Comburants (5.1) et matières solides inflammables (4.1): chargement en commun interdit.'],
            'ADR.REASON.OXIDISER_SELF_HEATING' => ['Comburenti (5.1) e materie soggette ad autoriscaldamento (4.2): carico in comune vietato.', 'Oxidisers (5.1) and self-heating substances (4.2): loading together is prohibited.', 'Oxidierende Stoffe (5.1) und selbsterhitzungsfähige Stoffe (4.2): Zusammenladen verboten.', 'Comburants (5.1) et matières sujettes à l’auto-échauffement (4.2): chargement en commun interdit.'],
            'ADR.REASON.OXIDISER_ORGANIC_PEROXIDE' => ['Comburenti (5.1) e perossidi organici (5.2): carico in comune vietato.', 'Oxidisers (5.1) and organic peroxides (5.2): loading together is prohibited.', 'Oxidierende Stoffe (5.1) und organische Peroxide (5.2): Zusammenladen verboten.', 'Comburants (5.1) et peroxydes organiques (5.2): chargement en commun interdit.'],
            'ADR.REASON.INFECTIOUS_RADIOACTIVE' => ['Materie infettive (6.2) e radioattive (7): carico in comune vietato.', 'Infectious substances (6.2) and radioactive material (7): loading together is prohibited.', 'Ansteckungsgefährliche Stoffe (6.2) und radioaktive Stoffe (7): Zusammenladen verboten.', 'Matières infectieuses (6.2) et radioactives (7): chargement en commun interdit.'],
            'ADR.REASON.ACIDS_CYANIDES' => ['Acidi (8) e sostanze tossiche (6.1), in particolare cianuri: richiesta segregazione (ADR 7.5.4).', 'Acids (8) and toxic substances (6.1), in particular cyanides: a segregation is required (ADR 7.5.4).', 'Säuren (8) und giftige Stoffe (6.1), insbesondere Cyanide: Trennung erforderlich (ADR 7.5.4).', 'Acides (8) et matières toxiques (6.1), notamment cyanures: une ségrégation est requise (ADR 7.5.4).'],
            'ADR.REASON.FLAMMABLE_CORROSIVE_STORAGE' => ['Liquidi infiammabili (3) e corrosivi (8): stoccaggio con segregazione (SUVA / VKF, D.Lgs. 81/08).', 'Flammable liquids (3) and corrosives (8): storage with a segregation (SUVA / VKF, D.Lgs. 81/08).', 'Entzündbare Flüssigkeiten (3) und ätzende Stoffe (8): Lagerung mit Trennung (SUVA / VKF, D.Lgs. 81/08).', 'Liquides inflammables (3) et corrosifs (8): stockage avec ségrégation (SUVA / VKF, D.Lgs. 81/08).'],
            'ADR.REASON.FLAMMABLE_GAS_OXIDISER' => ['Gas infiammabili (2.1) e comburenti (5.1): richiesta segregazione.', 'Flammable gases (2.1) and oxidisers (5.1): a segregation is required.', 'Entzündbare Gase (2.1) und oxidierende Stoffe (5.1): Trennung erforderlich.', 'Gaz inflammables (2.1) et comburants (5.1): une ségrégation est requise.'],
            'ADR.REASON.PEROXIDE_FLAMMABLE' => ['Perossidi organici (5.2) e liquidi infiammabili (3): richiesta segregazione.', 'Organic peroxides (5.2) and flammable liquids (3): a segregation is required.', 'Organische Peroxide (5.2) und entzündbare Flüssigkeiten (3): Trennung erforderlich.', 'Peroxydes organiques (5.2) et liquides inflammables (3): une ségrégation est requise.'],
            'ADR.REASON.WATER_REACTIVE_CORROSIVE' => ['Materie che a contatto con l’acqua sviluppano gas infiammabili (4.3) e liquidi corrosivi acquosi (8): richiesta segregazione.', 'Substances that release flammable gas with water (4.3) and aqueous corrosives (8): a segregation is required.', 'Stoffe, die mit Wasser entzündbare Gase entwickeln (4.3), und wässrige ätzende Stoffe (8): Trennung erforderlich.', 'Matières dégageant des gaz inflammables au contact de l’eau (4.3) et corrosifs aqueux (8): une ségrégation est requise.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function printing(): array
    {
        return [
            'ADR.PRINT.ENVIRONMENTALLY_HAZARDOUS' => ['PERICOLOSO PER L’AMBIENTE', 'ENVIRONMENTALLY HAZARDOUS', 'UMWELTGEFÄHRDEND', 'DANGEREUX POUR L’ENVIRONNEMENT'],
            'ADR.PRINT.EXEMPTION_1136' => ['Trasporto secondo 1.1.3.6 ADR — Totale punti: {points}/{threshold}', 'Transport according to 1.1.3.6 ADR — Total points: {points}/{threshold}', 'Beförderung gemäß 1.1.3.6 ADR — Gesamtpunkte: {points}/{threshold}', 'Transport selon 1.1.3.6 ADR — Total des points: {points}/{threshold}'],
            'ADR.PRINT.LIMITED_QUANTITIES' => ['Quantità limitate (LQ): {kg} kg lordi', 'Limited quantities (LQ): {kg} kg gross', 'Begrenzte Mengen (LQ): {kg} kg brutto', 'Quantités limitées (LQ): {kg} kg brut'],
            'ADR.PRINT.SECTION_TITLE' => ['Merci pericolose (ADR 5.4.1.1.1)', 'Dangerous goods (ADR 5.4.1.1.1)', 'Gefahrgut (ADR 5.4.1.1.1)', 'Marchandises dangereuses (ADR 5.4.1.1.1)'],
            'ADR.PRINT.SUMMARY_TITLE' => ['Riepilogo ADR per categoria di trasporto', 'ADR summary by transport category', 'ADR-Zusammenfassung nach Beförderungskategorie', 'Récapitulatif ADR par catégorie de transport'],
            'ADR.PRINT.COL_LINE' => ['Pos.', 'Line', 'Pos.', 'Pos.'],
            'ADR.PRINT.COL_DESCRIPTION' => ['Descrizione ufficiale', 'Official description', 'Offizielle Beschreibung', 'Description officielle'],
            'ADR.PRINT.COL_QUANTITY' => ['Quantità netta', 'Net quantity', 'Nettomenge', 'Quantité nette'],
            'ADR.PRINT.COL_CATEGORY' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'ADR.PRINT.COL_NET_QUANTITY' => ['Quantità netta (kg / L)', 'Net quantity (kg / L)', 'Nettomenge (kg / L)', 'Quantité nette (kg / L)'],
            'ADR.PRINT.COL_MULTIPLIER' => ['Moltiplicatore', 'Multiplier', 'Multiplikator', 'Multiplicateur'],
            'ADR.PRINT.COL_POINTS' => ['Punti', 'Points', 'Punkte', 'Points'],
            'ADR.PRINT.TOTAL_POINTS' => ['Totale punti', 'Total points', 'Gesamtpunkte', 'Total des points'],
            'ADR.PRINT.TUNNEL_CODE' => ['Codice di restrizione in galleria più restrittivo', 'Most restrictive tunnel restriction code', 'Restriktivster Tunnelbeschränkungscode', 'Code de restriction en tunnel le plus restrictif'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function instructions(): array
    {
        return [
            'ADR.INSTR.TITLE' => ['Istruzioni scritte in caso di incidente o emergenza (ADR 5.4.3)', 'Instructions in writing in the event of an accident or emergency (ADR 5.4.3)', 'Schriftliche Weisungen für den Fall eines Unfalls oder Notfalls (ADR 5.4.3)', 'Consignes écrites en cas d’accident ou d’incident (ADR 5.4.3)'],
            'ADR.INSTR.LOAD' => ['Merci trasportate', 'Goods carried', 'Beförderte Güter', 'Marchandises transportées'],
            'ADR.INSTR.CREW' => ['Equipaggio e veicolo', 'Crew and vehicle', 'Besatzung und Fahrzeug', 'Équipage et véhicule'],
            'ADR.INSTR.DRIVER' => ['Conducente (patentino ADR)', 'Driver (ADR certificate)', 'Fahrer (ADR-Bescheinigung)', 'Conducteur (certificat ADR)'],
            'ADR.INSTR.VEHICLE' => ['Targa', 'Licence plate', 'Kennzeichen', 'Plaque d’immatriculation'],
            'ADR.INSTR.ACTIONS_TITLE' => ['Azioni in caso di incidente o emergenza', 'Actions in the event of an accident or emergency', 'Maßnahmen bei einem Unfall oder Notfall', 'Mesures en cas d’accident ou d’incident'],
            'ADR.INSTR.ACTIONS_INTRO' => ['Il personale di guida deve intraprendere le seguenti azioni, se è sicuro e possibile farlo:', 'The vehicle crew shall take the following actions where safe and practicable to do so:', 'Die Fahrzeugbesatzung muss die folgenden Maßnahmen ergreifen, soweit dies sicher und durchführbar ist:', 'L’équipage du véhicule doit prendre les mesures suivantes lorsque cela peut se faire en toute sécurité:'],
            'ADR.INSTR.ACTION_1' => ['Azionare il freno, spegnere il motore e isolare la batteria con l’interruttore generale, se presente.', 'Apply the braking system, stop the engine and isolate the battery by activating the master switch where available.', 'Das Bremssystem betätigen, den Motor abstellen und die Batterie mit dem Hauptschalter trennen, sofern vorhanden.', 'Serrer le frein, arrêter le moteur et isoler la batterie en actionnant le coupe-circuit, s’il existe.'],
            'ADR.INSTR.ACTION_2' => ['Evitare fonti di accensione; in particolare non fumare e non accendere sigarette elettroniche o dispositivi simili.', 'Avoid sources of ignition; in particular, do not smoke or switch on any electronic cigarette or similar device.', 'Zündquellen vermeiden; insbesondere nicht rauchen und keine elektronischen Zigaretten oder ähnliche Geräte einschalten.', 'Éviter les sources d’inflammation; en particulier ne pas fumer ni allumer de cigarette électronique ou dispositif analogue.'],
            'ADR.INSTR.ACTION_3' => ['Informare i servizi di emergenza competenti fornendo il maggior numero possibile di informazioni sull’incidente e sulle materie coinvolte.', 'Inform the appropriate emergency services, giving as much information about the incident and the substances involved as possible.', 'Die zuständigen Notdienste verständigen und möglichst viele Angaben zum Vorfall und zu den beteiligten Stoffen machen.', 'Informer les services d’urgence compétents en leur donnant le plus d’informations possible sur l’accident et les matières concernées.'],
            'ADR.INSTR.ACTION_4' => ['Indossare il giubbotto di segnalazione e collocare, se del caso, i segnali di avvertimento autoportanti.', 'Put on the warning vest and place the self-standing warning signs as appropriate.', 'Die Warnweste anlegen und gegebenenfalls die selbststehenden Warnzeichen aufstellen.', 'Revêtir le gilet de signalisation et placer, s’il y a lieu, les signaux d’avertissement autoportants.'],
            'ADR.INSTR.ACTION_5' => ['Tenere a portata di mano i documenti di trasporto per i soccorritori al loro arrivo.', 'Keep the transport documents readily available for responders on arrival.', 'Die Beförderungspapiere für die Einsatzkräfte bei deren Eintreffen bereithalten.', 'Garder les documents de transport à portée de main pour les intervenants à leur arrivée.'],
            'ADR.INSTR.ACTION_6' => ['Non avvicinarsi né toccare le materie fuoriuscite ed evitare di inalare fumi, polveri e vapori, mettendosi sopravvento.', 'Do not walk into or touch spilled substances and avoid inhalation of fumes, smoke, dusts and vapours by positioning yourself upwind.', 'Ausgetretene Stoffe nicht betreten oder berühren und das Einatmen von Dämpfen, Rauch, Stäuben und Gasen durch Aufenthalt in Windrichtung vermeiden.', 'Ne pas marcher dans les matières répandues ni les toucher et éviter d’inhaler fumées, poussières et vapeurs en se plaçant dans le sens du vent.'],
            'ADR.INSTR.ACTION_7' => ['Se opportuno e sicuro, usare gli estintori per spegnere piccoli incendi iniziali di pneumatici, freni e vano motore.', 'Where appropriate and safe to do so, use the fire extinguishers to put out small or initial fires in tyres, brakes and engine compartments.', 'Wenn angebracht und sicher, mit den Feuerlöschern kleine Entstehungsbrände an Reifen, Bremsen und im Motorraum löschen.', 'Si cela est approprié et sans danger, utiliser les extincteurs pour éteindre les petits incendies naissants des pneus, freins et compartiment moteur.'],
            'ADR.INSTR.ACTION_8' => ['Gli incendi nel vano di carico non devono essere combattuti dai membri dell’equipaggio.', 'Fires in load compartments shall not be fought by members of the vehicle crew.', 'Brände im Ladebereich dürfen nicht von Mitgliedern der Fahrzeugbesatzung bekämpft werden.', 'Les incendies dans les compartiments de chargement ne doivent pas être combattus par les membres de l’équipage.'],
            'ADR.INSTR.ACTION_9' => ['Se opportuno e sicuro, usare le attrezzature di bordo per evitare perdite nell’ambiente acquatico e nella rete fognaria e per contenere le fuoriuscite.', 'Where appropriate and safe to do so, use equipment carried on board to prevent leakage into the aquatic environment or the sewage system and to contain spillages.', 'Wenn angebracht und sicher, die mitgeführte Ausrüstung verwenden, um ein Auslaufen in Gewässer oder die Kanalisation zu verhindern und ausgetretene Stoffe einzudämmen.', 'Si cela est approprié et sans danger, utiliser l’équipement de bord pour empêcher les fuites dans le milieu aquatique ou les égouts et pour contenir les épandages.'],
            'ADR.INSTR.ACTION_10' => ['Allontanarsi dal luogo dell’incidente, invitare le altre persone a fare lo stesso e seguire le indicazioni dei servizi di emergenza.', 'Move away from the vicinity of the accident or emergency, advise other persons to move away and follow the advice of the emergency services.', 'Sich von der Unfall- oder Notfallstelle entfernen, andere Personen dazu auffordern und den Anweisungen der Notdienste folgen.', 'S’éloigner du lieu de l’accident, inviter les autres personnes à s’éloigner et suivre les conseils des services d’urgence.'],
            'ADR.INSTR.ACTION_11' => ['Togliere gli indumenti contaminati e i dispositivi di protezione contaminati e smaltirli in sicurezza.', 'Remove any contaminated clothing and used contaminated protective equipment and dispose of it safely.', 'Kontaminierte Kleidung und gebrauchte kontaminierte Schutzausrüstung ausziehen und sicher entsorgen.', 'Retirer les vêtements contaminés et les équipements de protection contaminés utilisés et les éliminer en toute sécurité.'],
            'ADR.INSTR.CLASSES_TITLE' => ['Caratteristiche di pericolo e azioni per classe', 'Hazard characteristics and actions by class', 'Gefahreneigenschaften und Maßnahmen nach Klasse', 'Caractéristiques de danger et mesures par classe'],
            'ADR.INSTR.CLASS_1' => ['Esplosivi: pericolo di esplosione, di proiezione e di incendio. Mettersi al riparo, tenersi lontani da finestre e vetri.', 'Explosives: danger of explosion, projection and fire. Take cover and keep away from windows.', 'Explosive Stoffe: Gefahr von Explosion, Splitterwirkung und Brand. Deckung suchen, von Fenstern fernbleiben.', 'Explosifs: danger d’explosion, de projection et d’incendie. Se mettre à l’abri, rester éloigné des fenêtres.'],
            'ADR.INSTR.CLASS_2' => ['Gas: pericolo di incendio, esplosione, asfissia, tossicità o ustioni da freddo. Tenersi lontani da fonti di accensione e stare sopravvento.', 'Gases: danger of fire, explosion, asphyxiation, toxicity or cold burns. Keep clear of ignition sources and stay upwind.', 'Gase: Gefahr von Brand, Explosion, Erstickung, Vergiftung oder Kälteverbrennung. Zündquellen meiden und in Windrichtung bleiben.', 'Gaz: danger d’incendie, d’explosion, d’asphyxie, de toxicité ou de brûlures par le froid. Éviter les sources d’inflammation et rester dans le sens du vent.'],
            'ADR.INSTR.CLASS_3' => ['Liquidi infiammabili: pericolo di incendio ed esplosione, vapori più pesanti dell’aria. Evitare fonti di accensione, contenere la fuoriuscita.', 'Flammable liquids: danger of fire and explosion, vapours heavier than air. Avoid ignition sources and contain the spillage.', 'Entzündbare flüssige Stoffe: Gefahr von Brand und Explosion, Dämpfe schwerer als Luft. Zündquellen meiden und Auslaufendes eindämmen.', 'Liquides inflammables: danger d’incendie et d’explosion, vapeurs plus lourdes que l’air. Éviter les sources d’inflammation et contenir l’épandage.'],
            'ADR.INSTR.CLASS_4' => ['Solidi infiammabili, autoriscaldanti o a contatto con l’acqua pericolosi: pericolo di incendio. Non usare acqua sulle materie idroreattive.', 'Flammable solids, self-heating substances and substances dangerous when wet: danger of fire. Do not use water on water-reactive substances.', 'Entzündbare feste Stoffe, selbsterhitzungsfähige und mit Wasser reagierende Stoffe: Brandgefahr. Auf wasserreaktive Stoffe kein Wasser geben.', 'Matières solides inflammables, auto-échauffantes ou dangereuses au contact de l’eau: danger d’incendie. Ne pas utiliser d’eau sur les matières hydroréactives.'],
            'ADR.INSTR.CLASS_5' => ['Comburenti e perossidi organici: pericolo di incendio ed esplosione a contatto con materie combustibili. Evitare ogni contatto con materie infiammabili.', 'Oxidisers and organic peroxides: danger of fire and explosion in contact with combustible materials. Avoid any contact with combustibles.', 'Oxidierende Stoffe und organische Peroxide: Gefahr von Brand und Explosion bei Berührung mit brennbaren Stoffen. Jeden Kontakt mit brennbaren Stoffen vermeiden.', 'Comburants et peroxydes organiques: danger d’incendie et d’explosion au contact de matières combustibles. Éviter tout contact avec des matières combustibles.'],
            'ADR.INSTR.CLASS_6' => ['Materie tossiche e infettive: pericolo per la salute per inalazione, contatto o ingestione. Evitare il contatto, usare i dispositivi di protezione.', 'Toxic and infectious substances: health hazard by inhalation, contact or ingestion. Avoid contact and use the protective equipment.', 'Giftige und ansteckungsgefährliche Stoffe: Gesundheitsgefahr durch Einatmen, Kontakt oder Verschlucken. Kontakt vermeiden und Schutzausrüstung verwenden.', 'Matières toxiques et infectieuses: danger pour la santé par inhalation, contact ou ingestion. Éviter le contact et utiliser les équipements de protection.'],
            'ADR.INSTR.CLASS_7' => ['Materie radioattive: pericolo di irradiazione e contaminazione. Limitare il tempo di esposizione e informare subito le autorità competenti.', 'Radioactive material: danger of radiation and contamination. Limit the exposure time and inform the competent authorities immediately.', 'Radioaktive Stoffe: Gefahr durch Strahlung und Kontamination. Aufenthaltsdauer begrenzen und sofort die zuständigen Behörden informieren.', 'Matières radioactives: danger d’irradiation et de contamination. Limiter le temps d’exposition et informer immédiatement les autorités compétentes.'],
            'ADR.INSTR.CLASS_8' => ['Materie corrosive: pericolo di gravi ustioni a pelle, occhi e vie respiratorie, corrosione dei metalli. Evitare il contatto e risciacquare con acqua.', 'Corrosive substances: danger of severe burns to skin, eyes and airways, corrosion of metals. Avoid contact and rinse with water.', 'Ätzende Stoffe: Gefahr schwerer Verätzungen von Haut, Augen und Atemwegen, Korrosion von Metallen. Kontakt vermeiden und mit Wasser spülen.', 'Matières corrosives: danger de brûlures graves de la peau, des yeux et des voies respiratoires, corrosion des métaux. Éviter le contact et rincer à l’eau.'],
            'ADR.INSTR.CLASS_9' => ['Materie e oggetti pericolosi diversi: pericoli vari (batterie al litio, materie pericolose per l’ambiente). Evitare la dispersione nell’ambiente.', 'Miscellaneous dangerous substances and articles: various hazards (lithium batteries, environmentally hazardous substances). Prevent release to the environment.', 'Verschiedene gefährliche Stoffe und Gegenstände: unterschiedliche Gefahren (Lithiumbatterien, umweltgefährdende Stoffe). Freisetzung in die Umwelt verhindern.', 'Matières et objets dangereux divers: dangers variés (batteries au lithium, matières dangereuses pour l’environnement). Empêcher le rejet dans l’environnement.'],
            'ADR.INSTR.EQUIPMENT_TITLE' => ['Dotazione di bordo obbligatoria (ADR 8.1.5)', 'Equipment to be carried on board (ADR 8.1.5)', 'Mitzuführende Ausrüstung (ADR 8.1.5)', 'Équipement à bord (ADR 8.1.5)'],
            'ADR.INSTR.EQUIPMENT_1' => ['Un cuneo d’arresto per ogni veicolo, di dimensioni adeguate al peso e al diametro delle ruote', 'One wheel chock per vehicle, of a size suited to the vehicle mass and wheel diameter', 'Ein Unterlegkeil je Fahrzeug, in einer Größe passend zur Fahrzeugmasse und zum Raddurchmesser', 'Une cale d’immobilisation par véhicule, de dimension adaptée à la masse du véhicule et au diamètre des roues'],
            'ADR.INSTR.EQUIPMENT_2' => ['Due segnali di avvertimento autoportanti', 'Two self-standing warning signs', 'Zwei selbststehende Warnzeichen', 'Deux signaux d’avertissement autoportants'],
            'ADR.INSTR.EQUIPMENT_3' => ['Liquido per il lavaggio degli occhi', 'Eye rinsing liquid', 'Augenspülflüssigkeit', 'Liquide de rinçage pour les yeux'],
            'ADR.INSTR.EQUIPMENT_4' => ['Per ogni membro dell’equipaggio: giubbotto di segnalazione', 'For each crew member: a warning vest', 'Für jedes Mitglied der Besatzung: eine Warnweste', 'Pour chaque membre de l’équipage: un gilet de signalisation'],
            'ADR.INSTR.EQUIPMENT_5' => ['Per ogni membro dell’equipaggio: apparecchio di illuminazione portatile', 'For each crew member: portable lighting apparatus', 'Für jedes Mitglied der Besatzung: ein tragbares Beleuchtungsgerät', 'Pour chaque membre de l’équipage: un appareil d’éclairage portatif'],
            'ADR.INSTR.EQUIPMENT_6' => ['Per ogni membro dell’equipaggio: un paio di guanti di protezione', 'For each crew member: a pair of protective gloves', 'Für jedes Mitglied der Besatzung: ein Paar Schutzhandschuhe', 'Pour chaque membre de l’équipage: une paire de gants de protection'],
            'ADR.INSTR.EQUIPMENT_7' => ['Per ogni membro dell’equipaggio: dispositivo di protezione degli occhi', 'For each crew member: eye protection', 'Für jedes Mitglied der Besatzung: eine Augenschutzausrüstung', 'Pour chaque membre de l’équipage: un équipement de protection des yeux'],
            'ADR.INSTR.EQUIPMENT_8' => ['Per le classi 3, 4.1, 4.3, 8 e 9: pala, tappo per fognature e recipiente di raccolta', 'For classes 3, 4.1, 4.3, 8 and 9: a shovel, a drain seal and a collecting container', 'Für die Klassen 3, 4.1, 4.3, 8 und 9: eine Schaufel, eine Kanalabdeckung und ein Auffangbehälter', 'Pour les classes 3, 4.1, 4.3, 8 et 9: une pelle, une protection pour les égouts et un récipient de collecte'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function mailAndLedger(): array
    {
        return [
            'ADR.MAIL.SUBJECT' => ['Scheda di dati di sicurezza: {product} (versione {version})', 'Safety data sheet: {product} (version {version})', 'Sicherheitsdatenblatt: {product} (Version {version})', 'Fiche de données de sécurité: {product} (version {version})'],
            'ADR.MAIL.BODY' => ['In allegato la scheda di dati di sicurezza di {product}, versione {version} del {date}, ai sensi dell’art. 31 del Regolamento REACH e dell’OPChim. La preghiamo di conservarla e di inoltrarla ai suoi utilizzatori.', 'Please find attached the safety data sheet of {product}, version {version} of {date}, under art. 31 of the REACH Regulation and the Swiss OPChim. Please keep it and pass it on to your users.', 'Im Anhang finden Sie das Sicherheitsdatenblatt von {product}, Version {version} vom {date}, gemäß Art. 31 der REACH-Verordnung und der ChemV (OPChim). Bitte bewahren Sie es auf und geben Sie es an Ihre Anwender weiter.', 'Veuillez trouver ci-joint la fiche de données de sécurité de {product}, version {version} du {date}, au titre de l’art. 31 du règlement REACH et de l’OChim. Nous vous prions de la conserver et de la transmettre à vos utilisateurs.'],
            'ADR.LEDGER.TITLE' => ['Registro probatorio degli invii delle schede di sicurezza (REACH art. 31, OPChim art. 53-55)', 'Evidentiary ledger of the safety data sheet dispatches (REACH art. 31, OPChim art. 53-55)', 'Nachweisregister der Versendungen von Sicherheitsdatenblättern (REACH Art. 31, ChemV Art. 53-55)', 'Registre probatoire des envois de fiches de données de sécurité (REACH art. 31, OChim art. 53-55)'],
            'ADR.LEDGER.COL_SENT_AT' => ['Data invio', 'Sent at', 'Versendet am', 'Envoyé le'],
            'ADR.LEDGER.COL_CUSTOMER' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'ADR.LEDGER.COL_PRODUCT' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'ADR.LEDGER.COL_REVISION' => ['Revisione', 'Revision', 'Revision', 'Révision'],
            'ADR.LEDGER.COL_LANGUAGE' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'ADR.LEDGER.COL_TRIGGER' => ['Motivo', 'Trigger', 'Auslöser', 'Déclencheur'],
            'ADR.LEDGER.COL_CHANNEL' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'ADR.LEDGER.COL_RECIPIENT' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'ADR.LEDGER.COL_SHA256' => ['Impronta SHA-256', 'SHA-256 fingerprint', 'SHA-256-Fingerabdruck', 'Empreinte SHA-256'],
            'ADR.LEDGER.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'ADR.LEDGER.COL_MESSAGE_ID' => ['ID messaggio', 'Message ID', 'Nachrichten-ID', 'ID du message'],
            'ADR.LEDGER.COL_ERROR' => ['Errore', 'Error', 'Fehler', 'Erreur'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'ADR.V.TRIGGER.first_supply_ddt' => ['Prima fornitura (DDT)', 'First supply (delivery note)', 'Erstlieferung (Lieferschein)', 'Première livraison (bon de livraison)'],
            'ADR.V.TRIGGER.first_supply_invoice' => ['Prima fornitura (fattura)', 'First supply (invoice)', 'Erstlieferung (Rechnung)', 'Première livraison (facture)'],
            'ADR.V.TRIGGER.revision_update_12m' => ['Aggiornamento revisione (12 mesi)', 'Revision update (12 months)', 'Revisionsaktualisierung (12 Monate)', 'Mise à jour de révision (12 mois)'],
            'ADR.V.TRIGGER.manual_resend' => ['Reinvio manuale', 'Manual resend', 'Manueller Neuversand', 'Renvoi manuel'],
            'ADR.V.DELIVERY_STATUS.queued' => ['In coda', 'Queued', 'In Warteschlange', 'En file'],
            'ADR.V.DELIVERY_STATUS.sent' => ['Inviato', 'Sent', 'Gesendet', 'Envoyé'],
            'ADR.V.DELIVERY_STATUS.delivered' => ['Consegnato', 'Delivered', 'Zugestellt', 'Remis'],
            'ADR.V.DELIVERY_STATUS.bounced' => ['Respinto', 'Bounced', 'Zurückgewiesen', 'Rejeté'],
            'ADR.V.DELIVERY_STATUS.failed' => ['Non riuscito', 'Failed', 'Fehlgeschlagen', 'Échec'],
            'ADR.V.CHANNEL.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'ADR.V.CHANNEL.pec' => ['PEC', 'PEC', 'PEC', 'PEC'],
            'ADR.V.SDS_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'ADR.V.SDS_STATUS.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'ADR.V.SDS_STATUS.superseded' => ['Sostituita', 'Superseded', 'Ersetzt', 'Remplacée'],
            'ADR.V.SIGNAL_WORD.danger' => ['Pericolo', 'Danger', 'Gefahr', 'Danger'],
            'ADR.V.SIGNAL_WORD.warning' => ['Attenzione', 'Warning', 'Achtung', 'Attention'],
            'ADR.V.SIGNAL_WORD.none' => ['Nessuna', 'None', 'Keines', 'Aucun'],
            'ADR.V.RULE.allowed' => ['Consentito', 'Allowed', 'Erlaubt', 'Autorisé'],
            'ADR.V.RULE.prohibited' => ['Vietato', 'Prohibited', 'Verboten', 'Interdit'],
            'ADR.V.RULE.conditional_segregation' => ['Con segregazione', 'With segregation', 'Mit Trennung', 'Avec ségrégation'],
            'ADR.V.LANGUAGE.it' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'ADR.V.LANGUAGE.de' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'ADR.V.LANGUAGE.fr' => ['Francese', 'French', 'Französisch', 'Français'],
            'ADR.V.LANGUAGE.en' => ['Inglese', 'English', 'Englisch', 'Anglais'],
            'ADR.V.SEVERITY.error' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'ADR.V.SEVERITY.warning' => ['Avviso', 'Warning', 'Warnung', 'Avertissement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'ADR.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'ADR.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'ADR.UI.close' => ['Chiudi', 'Close', 'Schließen', 'Fermer'],
            'ADR.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'ADR.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'ADR.UI.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'ADR.UI.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'ADR.UI.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'ADR.UI.confirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'ADR.UI.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'ADR.UI.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'ADR.UI.language' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'ADR.UI.none' => ['Nessuno', 'None', 'Keine', 'Aucun'],
            'ADR.UI.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'ADR.UI.no' => ['No', 'No', 'Nein', 'Non'],
            'ADR.UI.from' => ['Dal', 'From', 'Von', 'Du'],
            'ADR.UI.to' => ['Al', 'To', 'Bis', 'Au'],
            'ADR.UI.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'ADR.UI.deleted' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'ADR.UI.load_error' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'ADR.UI.save_error' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'ADR.UI.empty' => ['Nessun dato.', 'No data.', 'Keine Daten.', 'Aucune donnée.'],
            'ADR.UI.download' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'ADR.UI.export_csv' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'ADR.UI.export_pdf' => ['Esporta PDF', 'Export PDF', 'PDF exportieren', 'Exporter en PDF'],
            'ADR.UI.catalog_title' => ['Catalogo di riferimento ADR dei numeri UN', 'ADR UN number reference catalogue', 'ADR-Referenzkatalog der UN-Nummern', 'Catalogue de référence ADR des numéros ONU'],
            'ADR.UI.catalog_hint' => ['Le voci globali sono in sola lettura; aggiungere qui le voci proprie (per esempio le voci N.A.S.).', 'Global entries are read-only; add your own entries here (for example the N.O.S. entries).', 'Globale Einträge sind schreibgeschützt; hier eigene Einträge ergänzen (zum Beispiel N.A.G.-Einträge).', 'Les entrées globales sont en lecture seule; ajoutez ici vos propres entrées (par exemple les entrées N.S.A.).'],
            'ADR.UI.search_placeholder' => ['Numero UN, nome, classe…', 'UN number, name, class…', 'UN-Nummer, Name, Klasse…', 'Numéro ONU, nom, classe…'],
            'ADR.UI.col_un' => ['UN', 'UN', 'UN', 'ONU'],
            'ADR.UI.col_name' => ['Designazione ufficiale', 'Proper shipping name', 'Offizielle Benennung', 'Désignation officielle'],
            'ADR.UI.col_class' => ['Classe', 'Class', 'Klasse', 'Classe'],
            'ADR.UI.col_pg' => ['GI', 'PG', 'VG', 'GE'],
            'ADR.UI.col_labels' => ['Etichette', 'Labels', 'Gefahrzettel', 'Étiquettes'],
            'ADR.UI.col_tunnel' => ['Galleria', 'Tunnel', 'Tunnel', 'Tunnel'],
            'ADR.UI.col_category' => ['Cat.', 'Cat.', 'Kat.', 'Cat.'],
            'ADR.UI.col_lq' => ['LQ', 'LQ', 'LQ', 'LQ'],
            'ADR.UI.col_env' => ['Ambiente', 'Environment', 'Umwelt', 'Environnement'],
            'ADR.UI.global_badge' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'ADR.UI.own_badge' => ['Propria', 'Own', 'Eigener', 'Propre'],
            'ADR.UI.new_entry' => ['Nuova voce', 'New entry', 'Neuer Eintrag', 'Nouvelle entrée'],
            'ADR.UI.edit_entry' => ['Modifica voce', 'Edit entry', 'Eintrag bearbeiten', 'Modifier l’entrée'],
            'ADR.UI.f_un_number' => ['Numero UN (4 cifre)', 'UN number (4 digits)', 'UN-Nummer (4 Ziffern)', 'Numéro ONU (4 chiffres)'],
            'ADR.UI.f_name_it' => ['Designazione (IT)', 'Proper shipping name (IT)', 'Benennung (IT)', 'Désignation (IT)'],
            'ADR.UI.f_name_de' => ['Designazione (DE)', 'Proper shipping name (DE)', 'Benennung (DE)', 'Désignation (DE)'],
            'ADR.UI.f_name_fr' => ['Designazione (FR)', 'Proper shipping name (FR)', 'Benennung (FR)', 'Désignation (FR)'],
            'ADR.UI.f_name_en' => ['Designazione (EN)', 'Proper shipping name (EN)', 'Benennung (EN)', 'Désignation (EN)'],
            'ADR.UI.f_class' => ['Classe di pericolo', 'Hazard class', 'Gefahrklasse', 'Classe de danger'],
            'ADR.UI.f_class_code' => ['Codice di classificazione', 'Classification code', 'Klassifizierungscode', 'Code de classification'],
            'ADR.UI.f_pg' => ['Gruppo di imballaggio', 'Packing group', 'Verpackungsgruppe', 'Groupe d’emballage'],
            'ADR.UI.f_labels' => ['Etichette di pericolo', 'Danger labels', 'Gefahrzettel', 'Étiquettes de danger'],
            'ADR.UI.f_tunnel' => ['Codice di restrizione in galleria', 'Tunnel restriction code', 'Tunnelbeschränkungscode', 'Code de restriction en tunnel'],
            'ADR.UI.f_category' => ['Categoria di trasporto (0-4)', 'Transport category (0-4)', 'Beförderungskategorie (0-4)', 'Catégorie de transport (0-4)'],
            'ADR.UI.f_basis' => ['Base della quantità', 'Quantity basis', 'Mengenbasis', 'Base de la quantité'],
            'ADR.UI.f_lq_max' => ['Quantità limitata massima', 'Maximum limited quantity', 'Höchstmenge je begrenzte Menge', 'Quantité limitée maximale'],
            'ADR.UI.f_lq_unit' => ['Unità LQ', 'LQ unit', 'LQ-Einheit', 'Unité LQ'],
            'ADR.UI.f_eq' => ['Codice quantità esenti (EQ)', 'Excepted quantity code (EQ)', 'Code freigestellte Mengen (EQ)', 'Code quantités exceptées (EQ)'],
            'ADR.UI.f_special' => ['Disposizioni speciali', 'Special provisions', 'Sondervorschriften', 'Dispositions spéciales'],
            'ADR.UI.f_env' => ['Pericoloso per l’ambiente', 'Environmentally hazardous', 'Umweltgefährdend', 'Dangereux pour l’environnement'],
            'ADR.UI.f_nos' => ['Voce N.A.S. (serve il nome tecnico)', 'N.O.S. entry (needs the technical name)', 'N.A.G.-Eintrag (technische Benennung nötig)', 'Entrée N.S.A. (nom technique requis)'],
            'ADR.UI.ledger_title' => ['Registro invii delle schede di sicurezza', 'Safety data sheet dispatch ledger', 'Versandregister der Sicherheitsdatenblätter', 'Registre d’envoi des fiches de données de sécurité'],
            'ADR.UI.ledger_hint' => ['Registro probatorio immutabile: ogni invio resta con la sua impronta SHA-256.', 'Immutable evidentiary ledger: every dispatch is kept with its SHA-256 fingerprint.', 'Unveränderliches Nachweisregister: Jeder Versand bleibt mit seinem SHA-256-Fingerabdruck erhalten.', 'Registre probatoire immuable: chaque envoi est conservé avec son empreinte SHA-256.'],
            'ADR.UI.col_customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'ADR.UI.col_product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'ADR.UI.col_revision' => ['Revisione', 'Revision', 'Revision', 'Révision'],
            'ADR.UI.col_language' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'ADR.UI.col_trigger' => ['Motivo', 'Trigger', 'Auslöser', 'Déclencheur'],
            'ADR.UI.col_channel' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'ADR.UI.col_recipient' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'ADR.UI.col_sha' => ['Impronta SHA-256', 'SHA-256 fingerprint', 'SHA-256-Fingerabdruck', 'Empreinte SHA-256'],
            'ADR.UI.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'ADR.UI.col_sent' => ['Data', 'Date', 'Datum', 'Date'],
            'ADR.UI.f_status' => ['Stato di consegna', 'Delivery status', 'Zustellstatus', 'Statut de remise'],
            'ADR.UI.f_trigger' => ['Motivo dell’invio', 'Dispatch trigger', 'Versandauslöser', 'Déclencheur de l’envoi'],
            'ADR.UI.manual_resend' => ['Reinvia manualmente', 'Resend manually', 'Manuell erneut senden', 'Renvoyer manuellement'],
            'ADR.UI.resend_title' => ['Reinvio manuale della scheda di sicurezza', 'Manual resend of the safety data sheet', 'Manueller Neuversand des Sicherheitsdatenblatts', 'Renvoi manuel de la fiche de données de sécurité'],
            'ADR.UI.resend_customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'ADR.UI.resend_product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'ADR.UI.resent' => ['Scheda accodata per l’invio.', 'Sheet queued for dispatch.', 'Datenblatt zum Versand eingereiht.', 'Fiche mise en file d’envoi.'],
            'ADR.UI.equipment_title' => ['Patentini ADR e dotazioni dei veicoli', 'ADR certificates and vehicle equipment', 'ADR-Bescheinigungen und Fahrzeugausrüstung', 'Certificats ADR et équipement des véhicules'],
            'ADR.UI.drivers_title' => ['Conducenti (patentino CFP ADR)', 'Drivers (CFP ADR certificate)', 'Fahrer (CFP-ADR-Bescheinigung)', 'Conducteurs (certificat CFP ADR)'],
            'ADR.UI.vehicles_title' => ['Veicoli (dotazione ADR)', 'Vehicles (ADR equipment)', 'Fahrzeuge (ADR-Ausrüstung)', 'Véhicules (équipement ADR)'],
            'ADR.UI.driver_name' => ['Conducente', 'Driver', 'Fahrer', 'Conducteur'],
            'ADR.UI.cfp_number' => ['Numero patentino', 'Certificate number', 'Bescheinigungsnummer', 'Numéro du certificat'],
            'ADR.UI.cfp_classes' => ['Classi coperte', 'Classes covered', 'Abgedeckte Klassen', 'Classes couvertes'],
            'ADR.UI.cfp_classes_hint' => ['base, tank, 1, 7 o il numero della classe', 'base, tank, 1, 7 or the class number', 'base, tank, 1, 7 oder die Klassennummer', 'base, tank, 1, 7 ou le numéro de la classe'],
            'ADR.UI.cfp_expiry' => ['Scadenza', 'Expiry', 'Ablauf', 'Échéance'],
            'ADR.UI.expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'ADR.UI.valid' => ['Valido', 'Valid', 'Gültig', 'Valide'],
            'ADR.UI.plate' => ['Targa', 'Licence plate', 'Kennzeichen', 'Plaque'],
            'ADR.UI.orange_plates' => ['Pannelli arancioni', 'Orange plates', 'Orangefarbene Tafeln', 'Panneaux orange'],
            'ADR.UI.adr_kit' => ['Dotazione ADR', 'ADR equipment kit', 'ADR-Ausrüstung', 'Équipement ADR'],
            'ADR.UI.vehicle_cert_expiry' => ['Scadenza certificato veicolo', 'Vehicle certificate expiry', 'Ablauf des Fahrzeugzeugnisses', 'Échéance du certificat du véhicule'],
            'ADR.UI.tunnel_permit' => ['Categoria galleria', 'Tunnel category', 'Tunnelkategorie', 'Catégorie de tunnel'],
            'ADR.UI.simulator_title' => ['Simulatore della regola dei 1.000 punti', '1,000 point rule simulator', 'Simulator der 1000-Punkte-Regel', 'Simulateur de la règle des 1 000 points'],
            'ADR.UI.simulator_hint' => ['Calcolo in tempo reale su ordini, bozze di DDT o giri di consegna multipli.', 'Real-time calculation on orders, delivery note drafts or multi-drop tours.', 'Echtzeitberechnung für Aufträge, Lieferscheinentwürfe oder Mehrstopp-Touren.', 'Calcul en temps réel sur des commandes, brouillons de bons de livraison ou tournées multi-points.'],
            'ADR.UI.add_line' => ['Aggiungi riga', 'Add line', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'ADR.UI.line_product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'ADR.UI.line_quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'ADR.UI.line_unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'ADR.UI.run' => ['Calcola', 'Calculate', 'Berechnen', 'Calculer'],
            'ADR.UI.transport_date' => ['Data di trasporto', 'Transport date', 'Beförderungsdatum', 'Date de transport'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function profileInterface(): array
    {
        return [
            'ADR.UI.profile_title' => ['Merci pericolose e REACH / OPChim', 'Dangerous goods and REACH / OPChim', 'Gefahrgut und REACH / OPChim', 'Marchandises dangereuses et REACH / OPChim'],
            'ADR.UI.is_dangerous' => ['Merce pericolosa / sostanza pericolosa (ADR / CLP)', 'Dangerous good / hazardous substance (ADR / CLP)', 'Gefahrgut / gefährlicher Stoff (ADR / CLP)', 'Marchandise dangereuse / substance dangereuse (ADR / CLP)'],
            'ADR.UI.section_adr' => ['Trasporto ADR / SDR / RID', 'ADR / SDR / RID transport', 'ADR / SDR / RID-Beförderung', 'Transport ADR / SDR / RID'],
            'ADR.UI.section_clp' => ['Classificazione CLP / GHS', 'CLP / GHS classification', 'CLP- / GHS-Einstufung', 'Classification CLP / SGH'],
            'ADR.UI.section_reach' => ['REACH, UFI e registro svizzero dei prodotti chimici', 'REACH, UFI and the Swiss chemical products register', 'REACH, UFI und das Schweizer Produkteregister', 'REACH, UFI et registre suisse des produits chimiques'],
            'ADR.UI.section_sds' => ['Schede di dati di sicurezza (SDS)', 'Safety data sheets (SDS)', 'Sicherheitsdatenblätter (SDB)', 'Fiches de données de sécurité (FDS)'],
            'ADR.UI.un_search' => ['Voce del catalogo UN', 'UN catalogue entry', 'UN-Katalogeintrag', 'Entrée du catalogue ONU'],
            'ADR.UI.un_search_placeholder' => ['Cerca per numero UN o nome…', 'Search by UN number or name…', 'Nach UN-Nummer oder Name suchen…', 'Rechercher par numéro ONU ou nom…'],
            'ADR.UI.selected_entry' => ['Dati dalla voce UN', 'Data from the UN entry', 'Daten aus dem UN-Eintrag', 'Données de l’entrée ONU'],
            'ADR.UI.tech_name_it' => ['Nome tecnico (IT)', 'Technical name (IT)', 'Technische Benennung (IT)', 'Nom technique (IT)'],
            'ADR.UI.tech_name_de' => ['Nome tecnico (DE)', 'Technical name (DE)', 'Technische Benennung (DE)', 'Nom technique (DE)'],
            'ADR.UI.tech_name_fr' => ['Nome tecnico (FR)', 'Technical name (FR)', 'Technische Benennung (FR)', 'Nom technique (FR)'],
            'ADR.UI.tech_name_en' => ['Nome tecnico (EN)', 'Technical name (EN)', 'Technische Benennung (EN)', 'Nom technique (EN)'],
            'ADR.UI.nem' => ['Massa esplosiva netta (kg)', 'Net explosive mass (kg)', 'Netto-Explosivstoffmasse (kg)', 'Masse nette de matière explosible (kg)'],
            'ADR.UI.density' => ['Densità (kg/L)', 'Density (kg/L)', 'Dichte (kg/L)', 'Densité (kg/L)'],
            'ADR.UI.content_per_unit' => ['Contenuto netto per unità di vendita', 'Net content per sales unit', 'Nettoinhalt je Verkaufseinheit', 'Contenu net par unité de vente'],
            'ADR.UI.content_unit' => ['Unità del contenuto', 'Content unit', 'Inhaltseinheit', 'Unité du contenu'],
            'ADR.UI.lq_flag' => ['Quantità limitata (LQ — ADR 3.4)', 'Limited quantity (LQ — ADR 3.4)', 'Begrenzte Menge (LQ — ADR 3.4)', 'Quantité limitée (LQ — ADR 3.4)'],
            'ADR.UI.eq_flag' => ['Quantità esente (EQ — ADR 3.5)', 'Excepted quantity (EQ — ADR 3.5)', 'Freigestellte Menge (EQ — ADR 3.5)', 'Quantité exceptée (EQ — ADR 3.5)'],
            'ADR.UI.ghs_title' => ['Pittogrammi GHS', 'GHS pictograms', 'GHS-Piktogramme', 'Pictogrammes SGH'],
            'ADR.UI.signal_word' => ['Avvertenza', 'Signal word', 'Signalwort', 'Mention d’avertissement'],
            'ADR.UI.h_phrases' => ['Indicazioni di pericolo (H)', 'Hazard statements (H)', 'Gefahrenhinweise (H)', 'Mentions de danger (H)'],
            'ADR.UI.p_phrases' => ['Consigli di prudenza (P)', 'Precautionary statements (P)', 'Sicherheitshinweise (P)', 'Conseils de prudence (P)'],
            'ADR.UI.ufi' => ['Codice UFI', 'UFI code', 'UFI-Code', 'Code UFI'],
            'ADR.UI.ufi_hint' => ['16 caratteri alfanumerici nel formato XXXX-XXXX-XXXX-XXXX', '16 alphanumeric characters in the format XXXX-XXXX-XXXX-XXXX', '16 alphanumerische Zeichen im Format XXXX-XXXX-XXXX-XXXX', '16 caractères alphanumériques au format XXXX-XXXX-XXXX-XXXX'],
            'ADR.UI.ufi_invalid' => ['Codice UFI non valido: servono 16 caratteri alfanumerici.', 'Invalid UFI code: 16 alphanumeric characters are needed.', 'Ungültiger UFI-Code: Es sind 16 alphanumerische Zeichen nötig.', 'Code UFI non valide: 16 caractères alphanumériques sont requis.'],
            'ADR.UI.szid' => ['Numero SZID (registro svizzero dei prodotti chimici, UFSP)', 'SZID number (Swiss chemical products register, FOPH)', 'SZID-Nummer (Schweizer Produkteregister Chemikalien, BAG)', 'Numéro SZID (registre suisse des produits chimiques, OFSP)'],
            'ADR.UI.cas' => ['Numeri CAS', 'CAS numbers', 'CAS-Nummern', 'Numéros CAS'],
            'ADR.UI.ec' => ['Numeri CE', 'EC numbers', 'EG-Nummern', 'Numéros CE'],
            'ADR.UI.storage_class' => ['Classe di stoccaggio (TRGS 510)', 'Storage class (TRGS 510)', 'Lagerklasse (TRGS 510)', 'Classe de stockage (TRGS 510)'],
            'ADR.UI.suva_notes' => ['Note SUVA / VKF', 'SUVA / VKF notes', 'SUVA- / VKF-Hinweise', 'Notes SUVA / AEAI'],
            'ADR.UI.profile_saved' => ['Profilo salvato.', 'Profile saved.', 'Profil gespeichert.', 'Profil enregistré.'],
            'ADR.UI.sds_title' => ['Revisioni della scheda di sicurezza', 'Safety data sheet revisions', 'Revisionen des Sicherheitsdatenblatts', 'Révisions de la fiche de données de sécurité'],
            'ADR.UI.sds_upload' => ['Carica nuova revisione', 'Upload a new revision', 'Neue Revision hochladen', 'Téléverser une nouvelle révision'],
            'ADR.UI.sds_file' => ['File PDF', 'PDF file', 'PDF-Datei', 'Fichier PDF'],
            'ADR.UI.sds_file_required' => ['Selezionare un file PDF.', 'Select a PDF file.', 'Eine PDF-Datei auswählen.', 'Sélectionner un fichier PDF.'],
            'ADR.UI.sds_version' => ['Versione', 'Version', 'Version', 'Version'],
            'ADR.UI.sds_version_hint' => ['Vuoto: numero automatico (1.0, 2.0…)', 'Empty: automatic number (1.0, 2.0…)', 'Leer: automatische Nummer (1.0, 2.0…)', 'Vide: numéro automatique (1.0, 2.0…)'],
            'ADR.UI.sds_revision_date' => ['Data di revisione', 'Revision date', 'Revisionsdatum', 'Date de révision'],
            'ADR.UI.sds_effective_date' => ['Data di efficacia', 'Effective date', 'Gültig ab', 'Date d’effet'],
            'ADR.UI.sds_reach' => ['Conforme REACH', 'REACH compliant', 'REACH-konform', 'Conforme REACH'],
            'ADR.UI.sds_opchim' => ['Conforme OPChim', 'OPChim compliant', 'ChemV-konform (OPChim)', 'Conforme OChim'],
            'ADR.UI.sds_esds' => ['Scheda estesa (eSDS)', 'Extended SDS (eSDS)', 'Erweitertes SDB (eSDB)', 'FDS étendue (eFDS)'],
            'ADR.UI.sds_change_summary' => ['Sintesi delle modifiche', 'Change summary', 'Zusammenfassung der Änderungen', 'Résumé des modifications'],
            'ADR.UI.sds_uploaded' => ['Revisione caricata come bozza.', 'Revision uploaded as a draft.', 'Revision als Entwurf hochgeladen.', 'Révision téléversée en brouillon.'],
            'ADR.UI.sds_none' => ['Nessuna revisione caricata.', 'No revision uploaded.', 'Keine Revision hochgeladen.', 'Aucune révision téléversée.'],
            'ADR.UI.sds_publish' => ['Pubblica', 'Publish', 'Veröffentlichen', 'Publier'],
            'ADR.UI.sds_publish_title' => ['Pubblicare la revisione {version} ({language})?', 'Publish revision {version} ({language})?', 'Revision {version} ({language}) veröffentlichen?', 'Publier la révision {version} ({language})?'],
            'ADR.UI.sds_publish_count' => ['{count} clienti che hanno acquistato il prodotto negli ultimi 12 mesi riceveranno automaticamente la scheda aggiornata.', '{count} customers who bought the product in the last 12 months will automatically receive the updated sheet.', '{count} Kunden, die das Produkt in den letzten 12 Monaten gekauft haben, erhalten das aktualisierte Datenblatt automatisch.', '{count} clients ayant acheté le produit au cours des 12 derniers mois recevront automatiquement la fiche mise à jour.'],
            'ADR.UI.sds_publish_none' => ['Nessun cliente degli ultimi 12 mesi riceverà questa revisione.', 'No customer of the last 12 months will receive this revision.', 'Kein Kunde der letzten 12 Monate erhält diese Revision.', 'Aucun client des 12 derniers mois ne recevra cette révision.'],
            'ADR.UI.sds_published' => ['Revisione pubblicata; invio ai clienti avviato.', 'Revision published; dispatch to the customers started.', 'Revision veröffentlicht; Versand an die Kunden gestartet.', 'Révision publiée; envoi aux clients lancé.'],
            'ADR.UI.sds_published_at' => ['Pubblicata il', 'Published on', 'Veröffentlicht am', 'Publiée le'],
            'ADR.UI.sds_hash' => ['SHA-256', 'SHA-256', 'SHA-256', 'SHA-256'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function panelInterface(): array
    {
        return [
            'ADR.UI.panel_title' => ['Conformità ADR del trasporto', 'ADR compliance of the transport', 'ADR-Konformität der Beförderung', 'Conformité ADR du transport'],
            'ADR.UI.panel_none' => ['Il documento non contiene merci pericolose.', 'The document contains no dangerous goods.', 'Das Dokument enthält kein Gefahrgut.', 'Le document ne contient pas de marchandises dangereuses.'],
            'ADR.UI.gauge_title' => ['Regola dei 1.000 punti (ADR 1.1.3.6)', '1,000 point rule (ADR 1.1.3.6)', '1000-Punkte-Regel (ADR 1.1.3.6)', 'Règle des 1 000 points (ADR 1.1.3.6)'],
            'ADR.UI.points_of' => ['{points} / {threshold} punti', '{points} / {threshold} points', '{points} / {threshold} Punkte', '{points} / {threshold} points'],
            'ADR.UI.exempt' => ['Trasporto esente (ADR 1.1.3.6)', 'Exempt transport (ADR 1.1.3.6)', 'Freigestellte Beförderung (ADR 1.1.3.6)', 'Transport exempté (ADR 1.1.3.6)'],
            'ADR.UI.full_adr' => ['ADR completo richiesto', 'Full ADR required', 'Volles ADR erforderlich', 'ADR complet requis'],
            'ADR.UI.breakdown_title' => ['Dettaglio per categoria di trasporto', 'Breakdown by transport category', 'Aufschlüsselung nach Beförderungskategorie', 'Détail par catégorie de transport'],
            'ADR.UI.col_qty' => ['Quantità netta', 'Net quantity', 'Nettomenge', 'Quantité nette'],
            'ADR.UI.col_mult' => ['Moltiplicatore', 'Multiplier', 'Multiplikator', 'Multiplicateur'],
            'ADR.UI.col_points' => ['Punti', 'Points', 'Punkte', 'Points'],
            'ADR.UI.total' => ['Totale', 'Total', 'Summe', 'Total'],
            'ADR.UI.tunnel_code' => ['Codice galleria più restrittivo', 'Most restrictive tunnel code', 'Restriktivster Tunnelcode', 'Code tunnel le plus restrictif'],
            'ADR.UI.lq_summary' => ['Quantità limitate: {kg} kg lordi', 'Limited quantities: {kg} kg gross', 'Begrenzte Mengen: {kg} kg brutto', 'Quantités limitées: {kg} kg brut'],
            'ADR.UI.mixed_title' => ['Carico misto (ADR 7.5.2)', 'Mixed loading (ADR 7.5.2)', 'Zusammenladen (ADR 7.5.2)', 'Chargement en commun (ADR 7.5.2)'],
            'ADR.UI.mixed_ok' => ['Nessun conflitto di carico misto.', 'No mixed loading conflict.', 'Kein Zusammenladekonflikt.', 'Aucun conflit de chargement en commun.'],
            'ADR.UI.mixed_blocked' => ['Conferma del DDT bloccata: classi incompatibili nello stesso carico.', 'Delivery note confirmation blocked: incompatible classes in the same load.', 'Bestätigung des Lieferscheins gesperrt: unverträgliche Klassen in derselben Ladung.', 'Confirmation du bon de livraison bloquée: classes incompatibles dans le même chargement.'],
            'ADR.UI.mixed_conditional' => ['Carico misto con condizioni di segregazione.', 'Mixed loading with segregation conditions.', 'Zusammenladen mit Trennungsbedingungen.', 'Chargement en commun avec conditions de ségrégation.'],
            'ADR.UI.driver_title' => ['Conducente e veicolo', 'Driver and vehicle', 'Fahrer und Fahrzeug', 'Conducteur et véhicule'],
            'ADR.UI.driver_select' => ['Patentino ADR del conducente', 'Driver ADR certificate', 'ADR-Bescheinigung des Fahrers', 'Certificat ADR du conducteur'],
            'ADR.UI.vehicle_select' => ['Veicolo ADR', 'ADR vehicle', 'ADR-Fahrzeug', 'Véhicule ADR'],
            'ADR.UI.driver_valid' => ['Patentino ADR valido', 'ADR certificate valid', 'ADR-Bescheinigung gültig', 'Certificat ADR valide'],
            'ADR.UI.driver_invalid' => ['Patentino ADR non valido per questo trasporto', 'ADR certificate not valid for this transport', 'ADR-Bescheinigung für diese Beförderung nicht gültig', 'Certificat ADR non valide pour ce transport'],
            'ADR.UI.requirements_title' => ['Obblighi del trasporto', 'Transport requirements', 'Anforderungen an die Beförderung', 'Exigences du transport'],
            'ADR.UI.warnings_title' => ['Avvisi', 'Warnings', 'Warnungen', 'Avertissements'],
            'ADR.UI.lines_title' => ['Descrizioni ufficiali ADR 5.4.1.1.1', 'Official descriptions ADR 5.4.1.1.1', 'Offizielle Beschreibungen ADR 5.4.1.1.1', 'Descriptions officielles ADR 5.4.1.1.1'],
            'ADR.UI.print_instructions' => ['Istruzioni scritte ADR 5.4.3 (PDF)', 'ADR 5.4.3 instructions in writing (PDF)', 'Schriftliche Weisungen ADR 5.4.3 (PDF)', 'Consignes écrites ADR 5.4.3 (PDF)'],
            'ADR.UI.instructions_language' => ['Lingua del conducente', 'Driver language', 'Sprache des Fahrers', 'Langue du conducteur'],
            'ADR.UI.recalculate' => ['Ricalcola', 'Recalculate', 'Neu berechnen', 'Recalculer'],
        ];
    }
}
