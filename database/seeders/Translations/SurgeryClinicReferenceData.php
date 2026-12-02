<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Reference data of the outpatient surgery clinic vertical (Mod 309): the items of the WHO Surgical Safety Checklist, a sample of tariff codes (TARMED,
 * TARDOC, SwissDRG, Italian nomenclature) and the insurance conventions (LAMal, LAINF, LCA, FASI, FASDAC, UniSalute, Previmedical). The tax points, cost
 * weights, amounts and quotas are REFERENCE values taken as a starting point: the clinic and its billing partner must check them against the current tariff
 * structures and the policies before relying on them. The labels are [it, en, de, fr].
 */
final class SurgeryClinicReferenceData
{
    /**
     * Items by phase: key => [mandatory, [it, en, de, fr]]. The order is the order of the checklist.
     *
     * @return array<string, array<string, array{0: bool, 1: array{0: string, 1: string, 2: string, 3: string}}>>
     */
    public static function checklistItems(): array
    {
        return [
            'sign_in' => [
                'patient_identity_confirmed' => [true, ['Il paziente ha confermato identità, sede dell’intervento, procedura e consenso', 'The patient has confirmed identity, site, procedure and consent', 'Die Patientin oder der Patient hat Identität, Eingriffsort, Eingriff und Einwilligung bestätigt', 'Le patient a confirmé son identité, le site, l’intervention et son consentement']],
                'site_marked' => [false, ['Sede dell’intervento marcata (se applicabile)', 'Surgical site marked (if applicable)', 'Eingriffsstelle markiert (falls zutreffend)', 'Site opératoire marqué (si applicable)']],
                'anesthesia_safety_check_complete' => [true, ['Controllo di sicurezza anestesiologico completato (apparecchio, farmaci)', 'Anaesthesia safety check completed (machine, medication)', 'Anästhesie-Sicherheitscheck abgeschlossen (Gerät, Medikamente)', 'Contrôle de sécurité anesthésique terminé (appareil, médicaments)']],
                'pulse_oximeter_functioning' => [true, ['Pulsossimetro applicato e funzionante', 'Pulse oximeter on the patient and functioning', 'Pulsoximeter angelegt und funktionstüchtig', 'Oxymètre de pouls en place et fonctionnel']],
                'allergies_checked' => [true, ['Allergie note verificate', 'Known allergies checked', 'Bekannte Allergien geprüft', 'Allergies connues vérifiées']],
                'airway_risk_assessed' => [true, ['Rischio di via aerea difficile o aspirazione valutato, attrezzatura disponibile', 'Difficult airway or aspiration risk assessed, equipment available', 'Risiko für schwierigen Atemweg oder Aspiration beurteilt, Ausrüstung verfügbar', 'Risque de voie aérienne difficile ou d’aspiration évalué, matériel disponible']],
                'blood_loss_risk_prepared' => [true, ['Rischio di perdita ematica valutato, accesso venoso e sangue disponibili', 'Blood loss risk assessed, venous access and blood available', 'Blutverlustrisiko beurteilt, venöser Zugang und Blut verfügbar', 'Risque de perte sanguine évalué, accès veineux et sang disponibles']],
            ],
            'time_out' => [
                'team_introduced' => [true, ['Tutti i membri dell’équipe si sono presentati per nome e ruolo', 'All team members have introduced themselves by name and role', 'Alle Teammitglieder haben sich mit Name und Rolle vorgestellt', 'Tous les membres de l’équipe se sont présentés par nom et rôle']],
                'patient_procedure_site_confirmed' => [true, ['Confermati verbalmente paziente, sede e procedura', 'Patient, site and procedure confirmed verbally', 'Patient, Eingriffsort und Eingriff mündlich bestätigt', 'Patient, site et intervention confirmés oralement']],
                'antibiotic_prophylaxis_given' => [true, ['Profilassi antibiotica somministrata negli ultimi 60 minuti (o non indicata)', 'Antibiotic prophylaxis given in the last 60 minutes (or not indicated)', 'Antibiotikaprophylaxe in den letzten 60 Minuten verabreicht (oder nicht indiziert)', 'Antibioprophylaxie administrée dans les 60 dernières minutes (ou non indiquée)']],
                'surgeon_critical_steps_reviewed' => [true, ['Il chirurgo ha illustrato i passaggi critici, la durata e la perdita ematica attesa', 'Surgeon has reviewed critical steps, duration and expected blood loss', 'Die Chirurgin oder der Chirurg hat kritische Schritte, Dauer und erwarteten Blutverlust besprochen', 'Le chirurgien a présenté les étapes critiques, la durée et la perte sanguine prévue']],
                'anesthesia_concerns_reviewed' => [true, ['L’anestesista ha segnalato le criticità specifiche del paziente', 'Anaesthesia team has reviewed patient specific concerns', 'Das Anästhesieteam hat patientenspezifische Besonderheiten besprochen', 'L’équipe d’anesthésie a signalé les particularités du patient']],
                'nursing_sterility_confirmed' => [true, ['Il team infermieristico conferma sterilità (indicatori) e disponibilità dei dispositivi', 'Nursing team confirms sterility (indicators) and availability of equipment', 'Das Pflegeteam bestätigt Sterilität (Indikatoren) und Verfügbarkeit der Geräte', 'L’équipe infirmière confirme la stérilité (indicateurs) et la disponibilité du matériel']],
                'imaging_displayed' => [false, ['Immagini diagnostiche essenziali visualizzate (se applicabile)', 'Essential imaging displayed (if applicable)', 'Wesentliche Bildgebung angezeigt (falls zutreffend)', 'Imagerie essentielle affichée (si applicable)']],
            ],
            'sign_out' => [
                'procedure_recorded' => [true, ['Nome della procedura eseguita registrato', 'Name of the procedure performed recorded', 'Name des durchgeführten Eingriffs dokumentiert', 'Nom de l’intervention réalisée enregistré']],
                'counts_complete' => [true, ['Conta di strumenti, garze e aghi completa e corretta', 'Instrument, sponge and needle counts complete and correct', 'Zählung von Instrumenten, Kompressen und Nadeln vollständig und korrekt', 'Comptage des instruments, compresses et aiguilles complet et correct']],
                'specimen_labelled' => [false, ['Campione istologico etichettato correttamente (se presente)', 'Specimen labelled correctly (if any)', 'Präparat korrekt beschriftet (falls vorhanden)', 'Prélèvement étiqueté correctement (le cas échéant)']],
                'equipment_problems_addressed' => [true, ['Problemi di apparecchiature segnalati e risolti', 'Equipment problems reported and addressed', 'Geräteprobleme gemeldet und behoben', 'Problèmes de matériel signalés et traités']],
                'recovery_concerns_reviewed' => [true, ['Chirurgo, anestesista e infermiere hanno condiviso le indicazioni per il risveglio e il decorso', 'Surgeon, anaesthetist and nurse have reviewed the key concerns for recovery and care', 'Chirurg, Anästhesie und Pflege haben die wichtigsten Punkte für Aufwachphase und Betreuung besprochen', 'Chirurgien, anesthésiste et infirmier ont revu les points clés du réveil et de la prise en charge']],
            ],
        ];
    }

    /**
     * Sample tariff codes: [system, code, points or cost weight, fixed amount, [it, en, de, fr]].
     *
     * @return list<array{0: string, 1: string, 2: float, 3: float|null, 4: array{0: string, 1: string, 2: string, 3: string}}>
     */
    public static function tariffs(): array
    {
        return [
            ['tarmed', '00.0010', 9.57, null, ['Consultazione, primi 5 minuti (esempio)', 'Consultation, first 5 minutes (sample)', 'Konsultation, erste 5 Minuten (Beispiel)', 'Consultation, 5 premières minutes (exemple)']],
            ['tarmed', '00.0020', 8.19, null, ['Consultazione, ogni 5 minuti successivi (esempio)', 'Consultation, each additional 5 minutes (sample)', 'Konsultation, jede weiteren 5 Minuten (Beispiel)', 'Consultation, chaque 5 minutes supplémentaires (exemple)']],
            ['tarmed', '39.0010', 43.40, null, ['Anestesia: prestazione di base (esempio)', 'Anaesthesia: basic service (sample)', 'Anästhesie: Grundleistung (Beispiel)', 'Anesthésie : prestation de base (exemple)']],
            ['tarmed', '39.0300', 1180.00, null, ['Chirurgia ambulatoriale: intervento di media complessità (esempio)', 'Day surgery: intermediate complexity procedure (sample)', 'Ambulante Chirurgie: Eingriff mittlerer Komplexität (Beispiel)', 'Chirurgie ambulatoire : intervention de complexité moyenne (exemple)']],
            ['tardoc', 'AA.00.0010', 11.20, null, ['Consultazione, primi 5 minuti (esempio)', 'Consultation, first 5 minutes (sample)', 'Konsultation, erste 5 Minuten (Beispiel)', 'Consultation, 5 premières minutes (exemple)']],
            ['tardoc', 'AA.00.0020', 9.80, null, ['Consultazione, ogni 5 minuti successivi (esempio)', 'Consultation, each additional 5 minutes (sample)', 'Konsultation, jede weiteren 5 Minuten (Beispiel)', 'Consultation, chaque 5 minutes supplémentaires (exemple)']],
            ['tardoc', 'ZZ.10.0100', 1450.00, null, ['Chirurgia ambulatoriale: intervento di media complessità (esempio)', 'Day surgery: intermediate complexity procedure (sample)', 'Ambulante Chirurgie: Eingriff mittlerer Komplexität (Beispiel)', 'Chirurgie ambulatoire : intervention de complexité moyenne (exemple)']],
            ['swissdrg', 'G09Z', 0.620, null, ['Interventi per ernia inguinale e femorale (esempio DRG)', 'Inguinal and femoral hernia procedures (sample DRG)', 'Eingriffe bei Leisten- und Schenkelhernien (Beispiel-DRG)', 'Interventions pour hernie inguinale et crurale (exemple DRG)']],
            ['swissdrg', 'H08B', 0.870, null, ['Colecistectomia laparoscopica (esempio DRG)', 'Laparoscopic cholecystectomy (sample DRG)', 'Laparoskopische Cholezystektomie (Beispiel-DRG)', 'Cholécystectomie laparoscopique (exemple DRG)']],
            ['it_nomenclature', '53.00', 0.0, 1250.00, ['Riparazione monolaterale di ernia inguinale (esempio)', 'Unilateral repair of inguinal hernia (sample)', 'Einseitige Reparatur einer Leistenhernie (Beispiel)', 'Réparation unilatérale de hernie inguinale (exemple)']],
            ['it_nomenclature', '51.23', 0.0, 2480.00, ['Colecistectomia laparoscopica (esempio)', 'Laparoscopic cholecystectomy (sample)', 'Laparoskopische Cholezystektomie (Beispiel)', 'Cholécystectomie laparoscopique (exemple)']],
            ['it_nomenclature', '13.41', 0.0, 1180.00, ['Facoemulsificazione della cataratta (esempio)', 'Phacoemulsification of cataract (sample)', 'Phakoemulsifikation bei Katarakt (Beispiel)', 'Phacoémulsification de la cataracte (exemple)']],
        ];
    }

    /**
     * Insurance conventions: code => [payer type, jurisdiction, coverage %, deductible, co-pay %, ceiling, display name].
     *
     * @return array<string, array{0: string, 1: string, 2: float, 3: float, 4: float, 5: float|null, 6: string}>
     */
    public static function conventions(): array
    {
        return [
            'LAMAL' => ['lamal', 'CH', 100.0, 300.0, 10.0, null, 'LAMal'],
            'LAINF' => ['lainf', 'CH', 100.0, 0.0, 0.0, null, 'LAINF'],
            'LCA' => ['lca', 'CH', 100.0, 0.0, 0.0, 15000.0, 'LCA (semi-private / private)'],
            'FASI' => ['fasi', 'IT', 80.0, 0.0, 0.0, 60000.0, 'FASI'],
            'FASDAC' => ['fasdac', 'IT', 85.0, 0.0, 0.0, 80000.0, 'FASDAC'],
            'UNISALUTE' => ['unisalute', 'IT', 100.0, 250.0, 10.0, 50000.0, 'UniSalute'],
            'PREVIMEDICAL' => ['previmedical', 'IT', 80.0, 0.0, 20.0, 30000.0, 'Previmedical'],
        ];
    }

    /**
     * Texts of the reference data: SURGERY.CHECKLIST.<phase>.<item> and SURGERY.TARIFF.<system>.<code>.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function translations(): array
    {
        $texts = [];

        foreach (self::checklistItems() as $phase => $items) {
            foreach ($items as $key => [, $labels]) {
                $texts['SURGERY.CHECKLIST.'.$phase.'.'.$key] = $labels;
            }
        }

        foreach (self::tariffs() as [$system, $code, , , $labels]) {
            $texts[self::tariffKey($system, $code)] = $labels;
        }

        return $texts;
    }

    public static function tariffKey(string $system, string $code): string
    {
        return 'SURGERY.TARIFF.'.strtoupper($system).'.'.$code;
    }
}
