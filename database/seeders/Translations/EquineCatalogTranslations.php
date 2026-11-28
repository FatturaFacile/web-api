<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalogue texts of the equine veterinary vertical (Mod 377): the label of every enumeration value (EQUINE.V.<value>), the 5 stage pre-purchase
 * examination (EQUINE.PPE.*) with its radiographic projections, the flexion tests, the AAEP lameness grades, the uterine edema grades, the antidoping
 * substances (EQUINE.SUBSTANCE.<code>), the DPA / NON-DPA and FEI legal warnings (EQUINE.WARN.*) and the API messages and error texts
 * (EQUINE.MSG.<code>, EQUINE.ERR.<code>, taken from lang/{locale}/equine_vertical.php). Each entry is [it, en, de, fr]; the Italian text serves it-CH and
 * it-IT, the German text de-CH and the French text fr-CH. Legal acronyms (UELN, FEI, FISE, FSSN, DPA, REV, OMedV, TVD, Agate, PPE, DICOM, AAEP, LFG, SDI, QR-Bill)
 * stay untranslated. Placeholders are written {name}. The interface texts of the screens are in EquineUiFrontendTranslations.
 */
final class EquineCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::values(),
            self::protocol(),
            self::grades(),
            self::substances(),
            self::warnings(),
            self::projections(),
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

        // The warning codes of a medication preview are shown through their EQUINE.MSG.<code> key.
        foreach (self::warnings() as $key => $tuple) {
            if (preg_match('/^EQUINE\.WARN\.([a-z_]+)$/', $key, $match) === 1) {
                $resolved['EQUINE.MSG.'.$match[1]] = $tuple[$index];
            }
        }

        foreach (['messages' => 'EQUINE.MSG.', 'errors' => 'EQUINE.ERR.'] as $group => $prefix) {
            /** @var array<string, array<string, string>> $lang */
            $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/equine_vertical.php';

            foreach ($lang[$group] as $code => $text) {
                $resolved[$prefix.$code] = (string) preg_replace('/:([a-z_]+)/', '{$1}', $text);
            }
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        $v = static fn (string $it, string $en, string $de, string $fr): array => [$it, $en, $de, $fr];

        return [
            // Food chain status
            'EQUINE.V.DPA' => $v('DPA — destinato alla produzione di alimenti', 'DPA — destined for food production', 'DPA — zur Lebensmittelgewinnung bestimmt', 'DPA — destiné à la production alimentaire'),
            'EQUINE.V.NON_DPA' => $v('NON DPA — escluso dal consumo umano', 'NON-DPA — excluded from human consumption', 'NON-DPA — vom menschlichen Verzehr ausgeschlossen', 'NON-DPA — exclu de la consommation humaine'),
            // Passport authority
            'EQUINE.V.FEI' => $v('FEI', 'FEI', 'FEI', 'FEI'),
            'EQUINE.V.FISE' => $v('FISE', 'FISE', 'FISE', 'FISE'),
            'EQUINE.V.FSSN' => $v('FSSN', 'FSSN', 'FSSN', 'FSSN'),
            'EQUINE.V.SWISS_EQUESTRIAN' => $v('Swiss Equestrian', 'Swiss Equestrian', 'Swiss Equestrian', 'Swiss Equestrian'),
            'EQUINE.V.AGATE_TVD' => $v('Agate / TVD', 'Agate / TVD', 'Agate / TVD', 'Agate / TVD'),
            // Limbs
            'EQUINE.V.LF' => $v('Anteriore sinistro', 'Left fore', 'Vorne links', 'Antérieur gauche'),
            'EQUINE.V.RF' => $v('Anteriore destro', 'Right fore', 'Vorne rechts', 'Antérieur droit'),
            'EQUINE.V.LH' => $v('Posteriore sinistro', 'Left hind', 'Hinten links', 'Postérieur gauche'),
            'EQUINE.V.RH' => $v('Posteriore destro', 'Right hind', 'Hinten rechts', 'Postérieur droit'),
            // Visit types
            'EQUINE.V.AMBULATORY_VISIT' => $v('Visita ambulatoriale', 'Ambulatory visit', 'Ambulante Visite', 'Visite ambulatoire'),
            'EQUINE.V.HOSPITALIZATION_COLIC_SURGERY' => $v('Ricovero per colica / chirurgia', 'Hospitalization for colic / surgery', 'Klinikaufenthalt wegen Kolik / Operation', 'Hospitalisation pour colique / chirurgie'),
            'EQUINE.V.LAMENESS_EXAM' => $v('Visita per zoppia', 'Lameness exam', 'Lahmheitsuntersuchung', 'Examen de boiterie'),
            'EQUINE.V.DENTISTRY' => $v('Odontoiatria', 'Dentistry', 'Zahnheilkunde', 'Dentisterie'),
            'EQUINE.V.PRE_PURCHASE_EXAM_PPE' => $v('Visita di compravendita (PPE)', 'Pre-purchase examination (PPE)', 'Ankaufsuntersuchung (PPE)', "Examen d'achat (PPE)"),
            // Hospitalization
            'EQUINE.V.NONE' => $v('Nessuno', 'None', 'Keiner', 'Aucun'),
            'EQUINE.V.ADMITTED' => $v('Ricoverato', 'Admitted', 'Aufgenommen', 'Admis'),
            'EQUINE.V.DISCHARGED' => $v('Dimesso', 'Discharged', 'Entlassen', 'Sorti'),
            // Sex
            'EQUINE.V.STALLION' => $v('Stallone', 'Stallion', 'Hengst', 'Étalon'),
            'EQUINE.V.MARE' => $v('Fattrice', 'Mare', 'Stute', 'Jument'),
            'EQUINE.V.GELDING' => $v('Castrone', 'Gelding', 'Wallach', 'Hongre'),
            // Jurisdiction
            'EQUINE.V.IT' => $v('Italia', 'Italy', 'Italien', 'Italie'),
            'EQUINE.V.CH' => $v('Svizzera', 'Switzerland', 'Schweiz', 'Suisse'),
            // Compliance
            'EQUINE.V.OK' => $v('In regola', 'Compliant', 'In Ordnung', 'En règle'),
            'EQUINE.V.DUE_SOON' => $v('In scadenza', 'Due soon', 'Bald fällig', 'Bientôt dû'),
            'EQUINE.V.OVERDUE' => $v('Scaduto', 'Overdue', 'Überfällig', 'En retard'),
            'EQUINE.V.MISSING' => $v('Mancante', 'Missing', 'Fehlend', 'Manquant'),
            'EQUINE.V.FEI_FLU' => $v('Influenza FEI', 'FEI influenza', 'FEI-Influenza', 'Grippe FEI'),
            'EQUINE.V.EHV' => $v('EHV-1/4', 'EHV-1/4', 'EHV-1/4', 'EHV-1/4'),
            'EQUINE.V.COGGINS' => $v('Test di Coggins', 'Coggins test', 'Coggins-Test', 'Test de Coggins'),
            'EQUINE.V.DEWORMING' => $v('Sverminazione', 'Deworming', 'Entwurmung', 'Vermifuge'),
            'EQUINE.V.FARRIER' => $v('Maniscalco', 'Farrier', 'Hufschmied', 'Maréchal-ferrant'),
            // Substance categories
            'EQUINE.V.NSAID' => $v('FANS', 'NSAID', 'NSAID', 'AINS'),
            'EQUINE.V.CORTICOSTEROID' => $v('Corticosteroide', 'Corticosteroid', 'Kortikosteroid', 'Corticostéroïde'),
            'EQUINE.V.SEDATIVE' => $v('Sedativo', 'Sedative', 'Sedativum', 'Sédatif'),
            'EQUINE.V.ANTIBIOTIC' => $v('Antibiotico', 'Antibiotic', 'Antibiotikum', 'Antibiotique'),
            'EQUINE.V.GASTRO' => $v('Gastroprotettore', 'Gastroprotectant', 'Magenschutz', 'Gastroprotecteur'),
            'EQUINE.V.OTHER' => $v('Altro', 'Other', 'Andere', 'Autre'),
            // Routes
            'EQUINE.V.INTRA_ARTICULAR' => $v('Intra-articolare', 'Intra-articular', 'Intraartikulär', 'Intra-articulaire'),
            'EQUINE.V.INTRAVENOUS' => $v('Endovenosa', 'Intravenous', 'Intravenös', 'Intraveineuse'),
            'EQUINE.V.INTRAMUSCULAR' => $v('Intramuscolare', 'Intramuscular', 'Intramuskulär', 'Intramusculaire'),
            'EQUINE.V.ORAL' => $v('Orale', 'Oral', 'Oral', 'Orale'),
            'EQUINE.V.TOPICAL' => $v('Topica', 'Topical', 'Topisch', 'Topique'),
            // Regulatory record
            'EQUINE.V.NOT_REQUIRED' => $v('Non richiesto', 'Not required', 'Nicht erforderlich', 'Non requis'),
            'EQUINE.V.PENDING' => $v('In attesa', 'Pending', 'Ausstehend', 'En attente'),
            'EQUINE.V.TRANSMITTED' => $v('Trasmesso', 'Transmitted', 'Übermittelt', 'Transmis'),
            'EQUINE.V.FAILED' => $v('Non riuscito', 'Failed', 'Fehlgeschlagen', 'Échoué'),
            'EQUINE.V.REV' => $v('REV (Ricetta Elettronica Veterinaria)', 'REV (veterinary e-prescription)', 'REV (elektronisches Tierarztrezept)', 'REV (ordonnance vétérinaire électronique)'),
            'EQUINE.V.OMEDV' => $v('OMedV / Agate', 'OMedV / Agate', 'TAMV / Agate', 'OMédV / Agate'),
            // Lots
            'EQUINE.V.CLINIC' => $v('Clinica', 'Clinic', 'Klinik', 'Clinique'),
            'EQUINE.V.VAN' => $v('Furgone ambulatoriale', 'Ambulatory van', 'Ambulanzfahrzeug', 'Véhicule ambulatoire'),
            // Farrier
            'EQUINE.V.TRIMMING' => $v('Pareggio', 'Trimming', 'Hufbearbeitung', 'Parage'),
            'EQUINE.V.STANDARD_FRONT_SHOEING' => $v('Ferratura standard anteriore', 'Standard front shoeing', 'Standardbeschlag vorne', 'Ferrure standard antérieure'),
            'EQUINE.V.FULL_4_SHOEING' => $v('Ferratura completa a 4 arti', 'Full 4-limb shoeing', 'Vollbeschlag an 4 Beinen', 'Ferrure complète des 4 membres'),
            'EQUINE.V.ORTHOPEDIC_HEART_BAR' => $v('Ortopedica a cuore (heart bar)', 'Orthopedic heart bar', 'Orthopädisches Herzeisen', 'Fer orthopédique en cœur'),
            'EQUINE.V.ORTHOPEDIC_EGG_BAR' => $v('Ortopedica a uovo (egg bar)', 'Orthopedic egg bar', 'Orthopädisches Eiereisen', 'Fer orthopédique en œuf'),
            'EQUINE.V.SILICONE_PADS_THERAPEUTIC' => $v('Zeppe in silicone terapeutiche', 'Therapeutic silicone pads', 'Therapeutische Silikonpolster', 'Coussinets en silicone thérapeutiques'),
            // Breeding
            'EQUINE.V.LIVE_FOAL_GUARANTEE_LFG_48H' => $v('Garanzia puledro vivo (LFG 48 ore)', 'Live foal guarantee (LFG 48 hours)', 'Lebendfohlen-Garantie (LFG 48 Stunden)', 'Garantie poulain vivant (LFG 48 heures)'),
            'EQUINE.V.PER_DOSE' => $v('A dose', 'Per dose', 'Pro Dosis', 'À la dose'),
            'EQUINE.V.SEASON_CONTRACT' => $v('Contratto di stagione', 'Season contract', 'Saisonvertrag', 'Contrat de saison'),
            'EQUINE.V.NOT_APPLICABLE' => $v('Non applicabile', 'Not applicable', 'Nicht anwendbar', 'Non applicable'),
            'EQUINE.V.LIVE_FOAL_48H' => $v('Vivo a 48 ore', 'Alive at 48 hours', 'Lebend nach 48 Stunden', 'Vivant à 48 heures'),
            'EQUINE.V.FRESH' => $v('Seme fresco', 'Fresh semen', 'Frischsperma', 'Semence fraîche'),
            'EQUINE.V.COOLED' => $v('Seme refrigerato', 'Cooled semen', 'Kühlsperma', 'Semence réfrigérée'),
            'EQUINE.V.FROZEN' => $v('Seme congelato', 'Frozen semen', 'Gefriersperma', 'Semence congelée'),
            // Stable
            'EQUINE.V.MAIN_BARN' => $v('Scuderia principale', 'Main barn', 'Hauptstall', 'Écurie principale'),
            'EQUINE.V.ISOLATION' => $v('Isolamento', 'Isolation', 'Isolation', 'Isolement'),
            'EQUINE.V.FOALING_BOX' => $v('Box da parto', 'Foaling box', 'Abfohlbox', 'Box de poulinage'),
            'EQUINE.V.PADDOCK' => $v('Paddock', 'Paddock', 'Paddock', 'Paddock'),
            'EQUINE.V.OCCUPIED' => $v('Occupato', 'Occupied', 'Belegt', 'Occupé'),
            'EQUINE.V.AVAILABLE' => $v('Libero', 'Available', 'Frei', 'Libre'),
            'EQUINE.V.QUARANTINE' => $v('Quarantena', 'Quarantine', 'Quarantäne', 'Quarantaine'),
            'EQUINE.V.MAINTENANCE' => $v('Manutenzione', 'Maintenance', 'Wartung', 'Maintenance'),
            // Expenses and invoices
            'EQUINE.V.BOARDING' => $v('Pensione in box', 'Box boarding', 'Boxenpension', 'Pension en box'),
            'EQUINE.V.VETERINARY' => $v('Prestazioni veterinarie', 'Veterinary services', 'Tierärztliche Leistungen', 'Prestations vétérinaires'),
            'EQUINE.V.MEDICATION' => $v('Farmaci', 'Medication', 'Medikamente', 'Médicaments'),
            'EQUINE.V.REPRODUCTION' => $v('Riproduzione', 'Reproduction', 'Fortpflanzung', 'Reproduction'),
            'EQUINE.V.FATTURAPA' => $v('FatturaPA (SDI)', 'FatturaPA (SDI)', 'FatturaPA (SDI)', 'FatturaPA (SDI)'),
            'EQUINE.V.QR_BILL' => $v('QR-Bill svizzera', 'Swiss QR-Bill', 'Schweizer QR-Rechnung', 'QR-facture suisse'),
            // Shipments
            'EQUINE.V.PREPARED' => $v('Preparata', 'Prepared', 'Vorbereitet', 'Préparée'),
            'EQUINE.V.DISPATCHED' => $v('Spedita', 'Dispatched', 'Versandt', 'Expédiée'),
            'EQUINE.V.DELIVERED' => $v('Consegnata', 'Delivered', 'Geliefert', 'Livrée'),
            // PPE
            'EQUINE.V.DRAFT' => $v('Bozza', 'Draft', 'Entwurf', 'Brouillon'),
            'EQUINE.V.COMPLETED' => $v('Completata e firmata', 'Completed and signed', 'Abgeschlossen und unterzeichnet', 'Terminé et signé'),
            'EQUINE.V.SUITABLE' => $v('Idoneo', 'Suitable', 'Geeignet', 'Apte'),
            'EQUINE.V.SUITABLE_WITH_RESERVATIONS' => $v('Idoneo con riserve', 'Suitable with reservations', 'Geeignet mit Vorbehalten', 'Apte avec réserves'),
            'EQUINE.V.NOT_SUITABLE' => $v('Non idoneo', 'Not suitable', 'Nicht geeignet', 'Inapte'),
            'EQUINE.V.LUNGE' => $v('Alla longia', 'On the lunge', 'An der Longe', 'À la longe'),
            'EQUINE.V.RIDDEN' => $v('Montato', 'Ridden', 'Geritten', 'Monté'),
            // Cryo
            'EQUINE.V.ADD' => $v('Aggiungi paillette', 'Add straws', 'Strohhalme hinzufügen', 'Ajouter des paillettes'),
            'EQUINE.V.ADJUST' => $v('Rettifica giacenza', 'Adjust stock', 'Bestand berichtigen', 'Ajuster le stock'),
            'EQUINE.V.RESERVE' => $v('Riserva', 'Reserve', 'Reservieren', 'Réserver'),
            'EQUINE.V.RELEASE' => $v('Rilascia riserva', 'Release reservation', 'Reservierung aufheben', 'Libérer la réservation'),
            'EQUINE.V.CONSUME' => $v('Preleva', 'Withdraw', 'Entnehmen', 'Prélever'),
            // Laryngeal grades
            'EQUINE.V.LARYNGEAL_I' => $v('Grado I — movimento sincrono e simmetrico', 'Grade I — synchronous, symmetric movement', 'Grad I — synchrone, symmetrische Bewegung', 'Grade I — mouvement synchrone et symétrique'),
            'EQUINE.V.LARYNGEAL_II' => $v('Grado II — asincronia transitoria', 'Grade II — transient asynchrony', 'Grad II — vorübergehende Asynchronie', 'Grade II — asynchronie transitoire'),
            'EQUINE.V.LARYNGEAL_III' => $v('Grado III — emiplegia laringea parziale', 'Grade III — partial laryngeal hemiplegia', 'Grad III — partielle Kehlkopflähmung', 'Grade III — hémiplégie laryngée partielle'),
            'EQUINE.V.LARYNGEAL_IV' => $v('Grado IV — emiplegia laringea completa', 'Grade IV — complete laryngeal hemiplegia', 'Grad IV — vollständige Kehlkopflähmung', 'Grade IV — hémiplégie laryngée complète'),
            // PPE stage keys
            'EQUINE.V.stage_1_rest' => $v('Fase 1 — esame clinico a riposo', 'Stage 1 — clinical examination at rest', 'Stufe 1 — klinische Untersuchung in Ruhe', 'Étape 1 — examen clinique au repos'),
            'EQUINE.V.stage_2_movement' => $v('Fase 2 — movimento alla mano', 'Stage 2 — movement in hand', 'Stufe 2 — Bewegung an der Hand', 'Étape 2 — mouvement en main'),
            'EQUINE.V.stage_3_flexion' => $v('Fase 3 — test di flessione', 'Stage 3 — flexion tests', 'Stufe 3 — Beugeproben', 'Étape 3 — tests de flexion'),
            'EQUINE.V.stage_4_exercise' => $v('Fase 4 — esercizio', 'Stage 4 — exercise', 'Stufe 4 — Belastung', 'Étape 4 — effort'),
            'EQUINE.V.stage_5_radiography' => $v('Fase 5 — radiografie ed endoscopia', 'Stage 5 — radiography and endoscopy', 'Stufe 5 — Röntgen und Endoskopie', 'Étape 5 — radiographie et endoscopie'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function protocol(): array
    {
        return [
            'EQUINE.PPE.STAGE_1' => ['Esame clinico a riposo', 'Clinical examination at rest', 'Klinische Untersuchung in Ruhe', 'Examen clinique au repos'],
            'EQUINE.PPE.STAGE_1_DESC' => ["Apparato cardiovascolare, respiratorio, oculare e palpazione dell'apparato muscolo-scheletrico.", 'Cardiovascular, respiratory and ophthalmic examination and palpation of the musculoskeletal system.', 'Herz-Kreislauf-, Atem- und Augenuntersuchung sowie Palpation des Bewegungsapparats.', "Examen cardiovasculaire, respiratoire et ophtalmique et palpation de l'appareil locomoteur."],
            'EQUINE.PPE.STAGE_2' => ['Movimento alla mano', 'Movement in hand', 'Bewegung an der Hand', 'Mouvement en main'],
            'EQUINE.PPE.STAGE_2_DESC' => ['Passo e trotto in linea retta e sul cerchio, su terreno duro e morbido.', 'Walk and trot in a straight line and on circles, on hard and soft ground.', 'Schritt und Trab auf gerader Linie und auf dem Zirkel, auf hartem und weichem Boden.', 'Pas et trot en ligne droite et sur le cercle, sur sol dur et meuble.'],
            'EQUINE.PPE.STAGE_3' => ['Test di flessione', 'Flexion tests', 'Beugeproben', 'Tests de flexion'],
            'EQUINE.PPE.STAGE_3_DESC' => ['Flessioni digitale, del nodello, carpale, tarsale e spavin per ogni arto, con grado AAEP prima e dopo la flessione.', 'Digital, fetlock, carpal, tarsal and spavin flexions for each limb, with the AAEP grade before and after the flexion.', 'Zehen-, Fesselgelenks-, Karpal-, Tarsal- und Spatbeugeproben je Gliedmasse, mit AAEP-Grad vor und nach der Beugung.', 'Flexions digitale, du boulet, carpienne, tarsienne et éparvin pour chaque membre, avec le grade AAEP avant et après la flexion.'],
            'EQUINE.PPE.STAGE_4' => ['Esercizio alla longia o montato', 'Exercise on the lunge or ridden', 'Belastung an der Longe oder geritten', 'Effort à la longe ou monté'],
            'EQUINE.PPE.STAGE_4_DESC' => ['Verifica dei rumori respiratori sotto sforzo e misura della frequenza cardiaca di recupero.', 'Check for respiratory noise under exercise and measurement of the recovery heart rate.', 'Kontrolle der Atemgeräusche unter Belastung und Messung der Erholungsherzfrequenz.', "Contrôle des bruits respiratoires à l'effort et mesure de la fréquence cardiaque de récupération."],
            'EQUINE.PPE.STAGE_5' => ['Radiografie ed endoscopia', 'Radiography and endoscopy', 'Röntgen und Endoskopie', 'Radiographie et endoscopie'],
            'EQUINE.PPE.STAGE_5_DESC' => ['Protocollo radiografico standardizzato da 24 a 42 proiezioni DICOM e endoscopia delle vie aeree superiori con grado laringeo I-IV.', 'Standardized radiographic protocol of 24 to 42 DICOM projections and upper airway endoscopy with laryngeal grade I-IV.', 'Standardisiertes Röntgenprotokoll mit 24 bis 42 DICOM-Projektionen und Endoskopie der oberen Atemwege mit Kehlkopfgrad I-IV.', 'Protocole radiographique standardisé de 24 à 42 projections DICOM et endoscopie des voies aériennes supérieures avec grade laryngé I-IV.'],
            'EQUINE.PPE.FLEXION.DIGITAL' => ['Flessione digitale', 'Digital flexion', 'Zehenbeugeprobe', 'Flexion digitale'],
            'EQUINE.PPE.FLEXION.FETLOCK' => ['Flessione del nodello', 'Fetlock flexion', 'Fesselbeugeprobe', 'Flexion du boulet'],
            'EQUINE.PPE.FLEXION.CARPAL' => ['Flessione carpale', 'Carpal flexion', 'Karpalbeugeprobe', 'Flexion carpienne'],
            'EQUINE.PPE.FLEXION.TARSAL' => ['Flessione tarsale', 'Tarsal flexion', 'Tarsalbeugeprobe', 'Flexion tarsienne'],
            'EQUINE.PPE.FLEXION.SPAVIN' => ['Test dello spavin', 'Spavin test', 'Spattest', "Test de l'éparvin"],
            'EQUINE.PPE.REGION.FOOT' => ['Piede', 'Foot', 'Huf', 'Pied'],
            'EQUINE.PPE.REGION.FETLOCK' => ['Nodello', 'Fetlock', 'Fesselgelenk', 'Boulet'],
            'EQUINE.PPE.REGION.HOCK' => ['Garretto', 'Hock', 'Sprunggelenk', 'Jarret'],
            'EQUINE.PPE.REGION.STIFLE' => ['Ginocchio', 'Stifle', 'Kniegelenk', 'Grasset'],
            'EQUINE.PPE.REGION.SPINE' => ['Colonna', 'Spine', 'Wirbelsäule', 'Colonne vertébrale'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function grades(): array
    {
        return [
            'EQUINE.LAMENESS.0' => ['0 — nessuna zoppia percepibile in nessuna condizione', '0 — lameness not perceptible under any circumstances', '0 — Lahmheit unter keinen Umständen wahrnehmbar', '0 — boiterie non perceptible en toutes circonstances'],
            'EQUINE.LAMENESS.1' => ['1 — zoppia difficile da osservare, non costante', '1 — lameness difficult to observe, not consistently apparent', '1 — Lahmheit schwer zu erkennen, nicht konstant', '1 — boiterie difficile à observer, non constante'],
            'EQUINE.LAMENESS.2' => ['2 — zoppia lieve, visibile al trotto in linea retta in alcune condizioni', '2 — slight lameness, seen at the trot in a straight line under certain circumstances', '2 — geringgradige Lahmheit, im Trab auf gerader Linie unter bestimmten Umständen sichtbar', '2 — boiterie légère, visible au trot en ligne droite dans certaines conditions'],
            'EQUINE.LAMENESS.3' => ['3 — zoppia costantemente visibile al trotto', '3 — lameness consistently observable at the trot', '3 — Lahmheit im Trab konstant sichtbar', '3 — boiterie constamment visible au trot'],
            'EQUINE.LAMENESS.4' => ['4 — zoppia evidente al passo', '4 — obvious lameness at the walk', '4 — deutliche Lahmheit im Schritt', '4 — boiterie évidente au pas'],
            'EQUINE.LAMENESS.5' => ['5 — impossibilità di appoggiare l\'arto o di muoversi', '5 — minimal weight bearing in motion and/or at rest, or inability to move', '5 — minimale Belastung in Bewegung und/oder in Ruhe, oder Bewegungsunfähigkeit', '5 — appui minimal en mouvement et/ou au repos, ou impossibilité de se déplacer'],
            'EQUINE.EDEMA.0' => ['0 — assenza di edema uterino', '0 — no uterine edema', '0 — kein Gebärmutterödem', "0 — absence d'œdème utérin"],
            'EQUINE.EDEMA.1' => ['1 — edema minimo', '1 — minimal edema', '1 — minimales Ödem', '1 — œdème minimal'],
            'EQUINE.EDEMA.2' => ['2 — edema lieve', '2 — mild edema', '2 — leichtes Ödem', '2 — œdème léger'],
            'EQUINE.EDEMA.3' => ['3 — edema moderato (aspetto a ruota di carro)', '3 — moderate edema (cartwheel pattern)', '3 — mässiges Ödem (Speichenradmuster)', '3 — œdème modéré (aspect en roue de charrette)'],
            'EQUINE.EDEMA.4' => ['4 — edema marcato', '4 — marked edema', '4 — ausgeprägtes Ödem', '4 — œdème marqué'],
            'EQUINE.EDEMA.5' => ['5 — edema massivo', '5 — massive edema', '5 — massives Ödem', '5 — œdème massif'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function substances(): array
    {
        return [
            'EQUINE.SUBSTANCE.phenylbutazone' => ['Fenilbutazone', 'Phenylbutazone', 'Phenylbutazon', 'Phénylbutazone'],
            'EQUINE.SUBSTANCE.flunixin_meglumine' => ['Flunixin meglumina', 'Flunixin meglumine', 'Flunixin-Meglumin', 'Flunixine méglumine'],
            'EQUINE.SUBSTANCE.meloxicam' => ['Meloxicam', 'Meloxicam', 'Meloxicam', 'Méloxicam'],
            'EQUINE.SUBSTANCE.dexamethasone' => ['Desametasone', 'Dexamethasone', 'Dexamethason', 'Dexaméthasone'],
            'EQUINE.SUBSTANCE.triamcinolone_acetonide' => ['Triamcinolone acetonide', 'Triamcinolone acetonide', 'Triamcinolonacetonid', 'Acétonide de triamcinolone'],
            'EQUINE.SUBSTANCE.methylprednisolone_acetate' => ['Metilprednisolone acetato', 'Methylprednisolone acetate', 'Methylprednisolonacetat', 'Acétate de méthylprednisolone'],
            'EQUINE.SUBSTANCE.betamethasone' => ['Betametasone', 'Betamethasone', 'Betamethason', 'Bétaméthasone'],
            'EQUINE.SUBSTANCE.detomidine' => ['Detomidina', 'Detomidine', 'Detomidin', 'Détomidine'],
            'EQUINE.SUBSTANCE.xylazine' => ['Xilazina', 'Xylazine', 'Xylazin', 'Xylazine'],
            'EQUINE.SUBSTANCE.acepromazine' => ['Acepromazina', 'Acepromazine', 'Acepromazin', 'Acépromazine'],
            'EQUINE.SUBSTANCE.omeprazole' => ['Omeprazolo', 'Omeprazole', 'Omeprazol', 'Oméprazole'],
            'EQUINE.SUBSTANCE.procaine_penicillin' => ['Penicillina procaina', 'Procaine penicillin', 'Procain-Penicillin', 'Pénicilline procaïne'],
            'EQUINE.SUBSTANCE.trimethoprim_sulfa' => ['Trimetoprim-sulfonamide', 'Trimethoprim-sulfonamide', 'Trimethoprim-Sulfonamid', 'Triméthoprime-sulfamide'],
            'EQUINE.SUBSTANCE.gentamicin' => ['Gentamicina', 'Gentamicin', 'Gentamicin', 'Gentamicine'],
            'EQUINE.SUBSTANCE.chloramphenicol' => ['Cloramfenicolo', 'Chloramphenicol', 'Chloramphenicol', 'Chloramphénicol'],
            'EQUINE.SUBSTANCE.clenbuterol' => ['Clenbuterolo', 'Clenbuterol', 'Clenbuterol', 'Clenbutérol'],
            'EQUINE.SUBSTANCE.hyaluronic_acid' => ['Acido ialuronico', 'Hyaluronic acid', 'Hyaluronsäure', 'Acide hyaluronique'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function warnings(): array
    {
        return [
            'EQUINE.WARN.passport_endorsement_required' => ['Sostanza essenziale: annotare subito il trattamento sul passaporto.', 'Essential substance: annotate the treatment on the passport immediately.', 'Essenzielle Substanz: die Behandlung sofort im Pass eintragen.', 'Substance essentielle : annoter immédiatement le traitement sur le passeport.'],
            'EQUINE.WARN.essential_substance_withdrawal' => ['Sospensione obbligatoria di 6 mesi (180 giorni) per un cavallo DPA (Reg. UE 1950/2006, OMedV).', 'Mandatory 6-month (180-day) withdrawal for a DPA horse (Reg. EU 1950/2006, OMedV).', 'Obligatorische Absetzfrist von 6 Monaten (180 Tagen) für ein DPA-Pferd (VO EU 1950/2006, TAMV).', 'Délai d\'attente obligatoire de 6 mois (180 jours) pour un cheval DPA (Règl. UE 1950/2006, OMédV).'],
            'EQUINE.WARN.food_withdrawal_applies' => ['Per un cavallo DPA vale il tempo di sospensione indicato: nessuna macellazione prima di quella data.', 'The withdrawal time applies to a DPA horse: no slaughter before that date.', 'Für ein DPA-Pferd gilt die angegebene Absetzfrist: keine Schlachtung vor diesem Datum.', "Le délai d'attente s'applique à un cheval DPA : aucun abattage avant cette date."],
            'EQUINE.WARN.fei_clearance_pending' => ['Il cavallo non può gareggiare FEI / FISE / Swiss Equestrian prima della data di liberatoria antidoping.', 'The horse may not compete under FEI / FISE / Swiss Equestrian before the antidoping clearance date.', 'Das Pferd darf vor dem Antidoping-Freigabedatum nicht an FEI- / FISE- / Swiss-Equestrian-Wettkämpfen teilnehmen.', "Le cheval ne peut pas concourir FEI / FISE / Swiss Equestrian avant la date d'autorisation antidopage."],
            'EQUINE.WARN.substance_banned_for_dpa' => ['Molecola vietata per i cavalli DPA: la somministrazione è bloccata.', 'Molecule prohibited for DPA horses: the administration is blocked.', 'Für DPA-Pferde verbotenes Molekül: die Verabreichung ist gesperrt.', 'Molécule interdite pour les chevaux DPA : l\'administration est bloquée.'],
            'EQUINE.WARN.DPA_IRREVERSIBLE' => ['Lo stato NON DPA è definitivo e irreversibile: il cavallo sarà escluso per sempre dal consumo umano.', 'The NON-DPA status is final and irreversible: the horse will be excluded from human consumption for life.', 'Der NON-DPA-Status ist endgültig und unumkehrbar: Das Pferd wird für immer vom menschlichen Verzehr ausgeschlossen.', 'Le statut NON-DPA est définitif et irréversible : le cheval sera exclu à vie de la consommation humaine.'],
            'EQUINE.WARN.DPA_RESTRICTIONS' => ['Cavallo DPA: alcune molecole sono vietate e vanno rispettati i tempi di sospensione.', 'DPA horse: some molecules are prohibited and withdrawal times must be respected.', 'DPA-Pferd: Einige Moleküle sind verboten und Absetzfristen sind einzuhalten.', 'Cheval DPA : certaines molécules sont interdites et les délais d\'attente doivent être respectés.'],
            'EQUINE.WARN.FEI_FLU_RULE' => ['Richiamo influenza FEI: ogni 6 mesi, più 7 giorni di margine prima della gara.', 'FEI influenza booster: every 6 months, plus a 7-day competition buffer.', 'FEI-Influenza-Auffrischung: alle 6 Monate, plus 7 Tage Wettkampfpuffer.', 'Rappel grippe FEI : tous les 6 mois, plus 7 jours de marge avant la compétition.'],
            'EQUINE.WARN.SHARES_TOTAL' => ['Le quote attive devono sommare esattamente 100,0000 %.', 'The active shares must total exactly 100.0000%.', 'Die aktiven Anteile müssen genau 100,0000 % ergeben.', 'Les parts actives doivent totaliser exactement 100,0000 %.'],
        ];
    }

    /**
     * Texts of the radiographic projections: region, limb and view composed in each language.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function projections(): array
    {
        $views = [
            'DP' => ['dorso-palmare', 'dorsopalmar', 'dorsopalmar', 'dorso-palmaire'],
            'LM' => ['latero-mediale', 'lateromedial', 'lateromedial', 'latéro-médiale'],
            'DP_UPRIGHT' => ['dorso-palmare in appoggio verticale', 'upright dorsopalmar', 'dorsopalmar im Stand', 'dorso-palmaire en appui vertical'],
            'SKYLINE' => ['skyline del navicolare', 'navicular skyline', 'Strahlbein-Skyline', 'skyline du naviculaire'],
            'DMPLO' => ['obliqua dorsomediale-palmarolaterale', 'dorsomedial-palmarolateral oblique', 'dorsomedial-palmarolateral schräg', 'oblique dorsomédiale-palmarolatérale'],
            'DLPMO' => ['obliqua dorsolaterale-palmaromediale', 'dorsolateral-palmaromedial oblique', 'dorsolateral-palmaromedial schräg', 'oblique dorsolatérale-palmaromédiale'],
            'CDCR' => ['caudo-craniale', 'caudocranial', 'caudokranial', 'caudo-crâniale'],
            'KISSING_CRANIAL' => ['kissing spines — tratto craniale', 'kissing spines — cranial section', 'Kissing Spines — kranialer Abschnitt', 'kissing spines — segment crânial'],
            'KISSING_CAUDAL' => ['kissing spines — tratto caudale', 'kissing spines — caudal section', 'Kissing Spines — kaudaler Abschnitt', 'kissing spines — segment caudal'],
        ];
        $limbs = [
            'LF' => ['anteriore sinistro', 'left fore', 'vorne links', 'antérieur gauche'],
            'RF' => ['anteriore destro', 'right fore', 'vorne rechts', 'antérieur droit'],
            'LH' => ['posteriore sinistro', 'left hind', 'hinten links', 'postérieur gauche'],
            'RH' => ['posteriore destro', 'right hind', 'hinten rechts', 'postérieur droit'],
        ];
        $regions = self::regionTexts();
        $out = [];

        foreach ((array) config('equine_vertical.ppe.projections') as $region) {
            foreach ($region['limbs'] === [] ? [null] : $region['limbs'] as $limb) {
                foreach (array_merge($region['core'], $region['extra']) as $view) {
                    $code = implode('_', array_filter([$region['region'], $limb, $view]));
                    $tuple = [];

                    foreach ([0, 1, 2, 3] as $i) {
                        $tuple[] = trim($regions[$region['region']][$i].' '.($limb === null ? '' : $limbs[$limb][$i].' ').'— '.$views[$view][$i]);
                    }

                    $out['EQUINE.PPE.PROJECTION.'.$code] = $tuple;
                }
            }
        }

        return $out;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function regionTexts(): array
    {
        return [
            'FOOT' => ['Piede', 'Foot', 'Huf', 'Pied'],
            'FETLOCK' => ['Nodello', 'Fetlock', 'Fesselgelenk', 'Boulet'],
            'HOCK' => ['Garretto', 'Hock', 'Sprunggelenk', 'Jarret'],
            'STIFLE' => ['Ginocchio', 'Stifle', 'Kniegelenk', 'Grasset'],
            'SPINE' => ['Colonna', 'Spine', 'Wirbelsäule', 'Colonne vertébrale'],
        ];
    }
}
