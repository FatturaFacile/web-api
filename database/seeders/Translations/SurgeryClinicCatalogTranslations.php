<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalogue texts of the outpatient surgery clinic vertical (Mod 309): the label of every enumeration value (SURGERY.V.<ENUM>.<value>), the board block
 * kinds (SURGERY.BLOCK.<kind>), the WHO checklist items (SURGERY.CHECKLIST.<phase>.<item>), the sample tariff codes (SURGERY.TARIFF.<SYSTEM>.<code>) and
 * the API messages and error texts (SURGERY.MSG.<code>, SURGERY.ERR.<code>, taken from lang/{locale}/outpatient_surgery_clinic.php). Each entry is
 * [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Legal and regulatory acronyms (WHO, UDI, GTIN,
 * TARMED, TARDOC, SwissDRG, LAMal, LAINF, LCA, FASI, FASDAC, MediData, Sistema TS, SDO, ASA) stay untranslated. Placeholders are written {name}. The
 * interface texts of the screens are in SurgeryClinicUiFrontendTranslations.
 */
final class SurgeryClinicCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::values(), self::blocks(), SurgeryClinicReferenceData::translations());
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

        foreach (['messages' => 'SURGERY.MSG.', 'errors' => 'SURGERY.ERR.'] as $group => $prefix) {
            /** @var array<string, array<string, string>> $lang */
            $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/outpatient_surgery_clinic.php';

            foreach ($lang[$group] as $code => $text) {
                // The API texts use :name placeholders, the clients {name}.
                $resolved[$prefix.$code] = (string) preg_replace('/:([a-z_]+)/', '{$1}', $text);
            }
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function blocks(): array
    {
        return [
            'SURGERY.BLOCK.prep' => ['Preparazione e anestesia', 'Preparation and anaesthesia', 'Vorbereitung und Anästhesie', 'Préparation et anesthésie'],
            'SURGERY.BLOCK.surgery' => ['Intervento in corso', 'Active surgery', 'Laufender Eingriff', 'Intervention en cours'],
            'SURGERY.BLOCK.turnover' => ['Rotazione sala', 'Room turnover', 'Saalwechsel', 'Rotation de salle'],
            'SURGERY.BLOCK.sanitization' => ['Sanificazione', 'Sanitisation', 'Desinfektion', 'Désinfection'],
            'SURGERY.BLOCK.recovery' => ['Degenza in risveglio', 'Recovery bed stay', 'Aufenthalt im Aufwachbett', 'Séjour en salle de réveil'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        $labels = [
            'ROOM_TYPE' => [
                'operating_room' => ['Sala operatoria', 'Operating room', 'Operationssaal', 'Salle d’opération'],
                'recovery_bed' => ['Posto di risveglio', 'Recovery bed', 'Aufwachplatz', 'Lit de réveil'],
            ],
            'STAFF_ROLE' => [
                'surgeon' => ['Primo operatore', 'Lead surgeon', 'Operateur', 'Opérateur principal'],
                'assistant_surgeon' => ['Aiuto chirurgo', 'Assistant surgeon', 'Assistenzarzt', 'Aide opératoire'],
                'anesthesiologist' => ['Anestesista', 'Anaesthesiologist', 'Anästhesist', 'Anesthésiste'],
                'scrub_nurse' => ['Ferrista', 'Scrub nurse', 'Instrumentierende Pflegefachperson', 'Instrumentiste'],
                'nurse' => ['Infermiere', 'Nurse', 'Pflegefachperson', 'Infirmier'],
            ],
            'KIT_STATUS' => [
                'sterile' => ['Sterile', 'Sterile', 'Steril', 'Stérile'],
                'reserved' => ['Prenotato', 'Reserved', 'Reserviert', 'Réservé'],
                'in_use' => ['In uso', 'In use', 'In Verwendung', 'En cours d’utilisation'],
                'contaminated' => ['Da sterilizzare', 'To be sterilised', 'Zu sterilisieren', 'À stériliser'],
                'in_sterilization' => ['In sterilizzazione', 'In sterilisation', 'In Sterilisation', 'En stérilisation'],
            ],
            'PROCEDURE_STATUS' => [
                'scheduled' => ['Programmato', 'Scheduled', 'Geplant', 'Planifié'],
                'checked_in' => ['Accettato in sala', 'Checked in', 'Eingetroffen', 'Admis au bloc'],
                'signed_in' => ['Sign-In completato', 'Sign-In done', 'Sign-In abgeschlossen', 'Sign-In terminé'],
                'timed_out' => ['Time-Out completato', 'Time-Out done', 'Time-Out abgeschlossen', 'Time-Out terminé'],
                'in_surgery' => ['In intervento', 'In surgery', 'Im Eingriff', 'En intervention'],
                'signed_out' => ['Sign-Out completato', 'Sign-Out done', 'Sign-Out abgeschlossen', 'Sign-Out terminé'],
                'completed' => ['Concluso', 'Completed', 'Abgeschlossen', 'Terminé'],
                'cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            ],
            'CHECKLIST_PHASE' => [
                'sign_in' => ['Sign-In (prima dell’anestesia)', 'Sign-In (before anaesthesia)', 'Sign-In (vor der Anästhesie)', 'Sign-In (avant l’anesthésie)'],
                'time_out' => ['Time-Out (prima dell’incisione)', 'Time-Out (before incision)', 'Time-Out (vor dem Hautschnitt)', 'Time-Out (avant l’incision)'],
                'sign_out' => ['Sign-Out (prima dell’uscita dalla sala)', 'Sign-Out (before leaving the room)', 'Sign-Out (vor dem Verlassen des Saals)', 'Sign-Out (avant la sortie de salle)'],
            ],
            'CHECKLIST_STATUS' => [
                'open' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
                'completed' => ['Firmata', 'Signed', 'Unterzeichnet', 'Signée'],
            ],
            'TARIFF_SYSTEM' => [
                'tarmed' => ['TARMED', 'TARMED', 'TARMED', 'TARMED'],
                'tardoc' => ['TARDOC', 'TARDOC', 'TARDOC', 'TARDOC'],
                'swissdrg' => ['SwissDRG', 'SwissDRG', 'SwissDRG', 'SwissDRG'],
                'it_nomenclature' => ['Nomenclatore tariffario italiano', 'Italian tariff nomenclature', 'Italienisches Tarifverzeichnis', 'Nomenclature tarifaire italienne'],
            ],
            'CARE_SETTING' => [
                'ambulatory' => ['Ambulatoriale (day surgery)', 'Ambulatory (day surgery)', 'Ambulant (Tageschirurgie)', 'Ambulatoire (chirurgie de jour)'],
                'stationary' => ['Stazionario (ricovero)', 'Stationary (inpatient)', 'Stationär (Spitalaufenthalt)', 'Stationnaire (hospitalisation)'],
            ],
            'PAYER_TYPE' => [
                'lamal' => ['LAMal (assicurazione malattie obbligatoria)', 'LAMal (compulsory health insurance)', 'KVG (obligatorische Krankenversicherung)', 'LAMal (assurance maladie obligatoire)'],
                'lainf' => ['LAINF (assicurazione infortuni)', 'LAINF (accident insurance)', 'UVG (Unfallversicherung)', 'LAA (assurance accidents)'],
                'lca' => ['LCA (complementare, semiprivato / privato)', 'LCA (supplementary, semi-private / private)', 'VVG (Zusatzversicherung, halbprivat / privat)', 'LCA (complémentaire, demi-privé / privé)'],
                'fasi' => ['FASI', 'FASI', 'FASI', 'FASI'],
                'fasdac' => ['FASDAC', 'FASDAC', 'FASDAC', 'FASDAC'],
                'unisalute' => ['UniSalute', 'UniSalute', 'UniSalute', 'UniSalute'],
                'previmedical' => ['Previmedical', 'Previmedical', 'Previmedical', 'Previmedical'],
                'self_pay' => ['Paziente (saldo a carico)', 'Patient (balance due)', 'Patient (Restbetrag)', 'Patient (solde à charge)'],
            ],
            'CLAIM_STATUS' => [
                'draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'invoiced' => ['Fatturato', 'Invoiced', 'Fakturiert', 'Facturé'],
                'transmitted' => ['Trasmesso', 'Transmitted', 'Übermittelt', 'Transmis'],
                'accepted' => ['Accettato', 'Accepted', 'Akzeptiert', 'Accepté'],
                'rejected' => ['Respinto', 'Rejected', 'Abgelehnt', 'Rejeté'],
            ],
            'FLOW_TYPE' => [
                'medidata' => ['MediData (XML TARMED / TARDOC / SwissDRG)', 'MediData (XML TARMED / TARDOC / SwissDRG)', 'MediData (XML TARMED / TARDOC / SwissDRG)', 'MediData (XML TARMED / TARDOC / SwissDRG)'],
                'sistema_ts' => ['Sistema TS (spese sanitarie)', 'Sistema TS (health expenses)', 'Sistema TS (Gesundheitsausgaben)', 'Sistema TS (dépenses de santé)'],
                'sdo_asa' => ['Flusso regionale SDO / ASA', 'Regional SDO / ASA flow', 'Regionaler SDO-/ASA-Fluss', 'Flux régional SDO / ASA'],
            ],
            'JURISDICTION' => [
                'CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
                'IT' => ['Italia', 'Italy', 'Italien', 'Italie'],
            ],
            'FEE_ROLE' => [
                'lead_surgeon' => ['Primo operatore', 'Lead surgeon', 'Operateur', 'Opérateur principal'],
                'assistant_surgeon' => ['Aiuto chirurgo', 'Assistant surgeon', 'Assistenzarzt', 'Aide opératoire'],
                'anesthesiologist' => ['Anestesista', 'Anaesthesiologist', 'Anästhesist', 'Anesthésiste'],
                'clinic' => ['Struttura / clinica', 'Facility / clinic', 'Einrichtung / Klinik', 'Structure / clinique'],
            ],
            'FEE_RULE_TYPE' => [
                'percentage' => ['Percentuale', 'Percentage', 'Prozentsatz', 'Pourcentage'],
                'fixed' => ['Tariffa fissa per intervento', 'Fixed tariff per procedure', 'Fixtarif pro Eingriff', 'Tarif fixe par intervention'],
            ],
            'FEE_STATUS' => [
                'accrued' => ['Maturato, non incassato', 'Accrued, not collected', 'Aufgelaufen, nicht eingegangen', 'Couru, non encaissé'],
                'partially_collected' => ['Incassato in parte', 'Partially collected', 'Teilweise eingegangen', 'Partiellement encaissé'],
                'liquidatable' => ['Liquidabile', 'Payable', 'Auszahlbar', 'Payable'],
                'settled' => ['Liquidato', 'Settled', 'Ausbezahlt', 'Réglé'],
            ],
            'DRUG_ROUTE' => [
                'iv' => ['Endovenosa', 'Intravenous', 'Intravenös', 'Intraveineuse'],
                'im' => ['Intramuscolare', 'Intramuscular', 'Intramuskulär', 'Intramusculaire'],
                'sc' => ['Sottocutanea', 'Subcutaneous', 'Subkutan', 'Sous-cutanée'],
                'oral' => ['Orale', 'Oral', 'Oral', 'Orale'],
                'inhalation' => ['Inalatoria', 'Inhalation', 'Inhalativ', 'Inhalation'],
                'epidural' => ['Epidurale', 'Epidural', 'Epidural', 'Péridurale'],
                'local' => ['Locale / infiltrazione', 'Local / infiltration', 'Lokal / Infiltration', 'Locale / infiltration'],
                'topical' => ['Topica', 'Topical', 'Topisch', 'Topique'],
            ],
        ];

        $texts = [];

        foreach ($labels as $enum => $values) {
            foreach ($values as $value => $tuple) {
                $texts['SURGERY.V.'.$enum.'.'.$value] = $tuple;
            }
        }

        return $texts;
    }
}
