<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the HCM master data (issue #170): safety appointments, time bank, multi-step leave approval, work
 * locations, employee master data (emergency contacts, permits, status periods), contract notice and document versions.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text
 * fr-CH. Placeholders are written {name}.
 */
final class HcmMasterDataFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'HCM_MD.SAFETY_APPOINTMENTS' => ['Incarichi di sicurezza', 'Safety appointments', 'Sicherheitsfunktionen', 'Fonctions de sécurité'],
            'HCM_MD.ROLE_RSPP' => ['RSPP', 'RSPP', 'RSPP', 'RSPP'],
            'HCM_MD.ROLE_RLS' => ['RLS', 'RLS', 'RLS', 'RLS'],
            'HCM_MD.ROLE_FIRE_SAFETY_OFFICER' => ['Addetto antincendio', 'Fire safety officer', 'Brandschutzbeauftragter', 'Responsable incendie'],
            'HCM_MD.ROLE_FIRST_AID_OFFICER' => ['Addetto primo soccorso', 'First aid officer', 'Ersthelfer', 'Secouriste'],
            'HCM_MD.ROLE_PREPOSTO' => ['Preposto', 'Preposto (supervisor)', 'Preposto (Vorgesetzter)', 'Preposto (superviseur)'],
            'HCM_MD.ROLE_SAFETY_OFFICER_CH' => ['Incaricato della sicurezza (SiBe)', 'Safety officer (SiBe)', 'Sicherheitsbeauftragter (SiBe)', 'Chargé de sécurité (PERCO)'],
            'HCM_MD.ROLE_ASA_MSSL_CONTACT' => ['Referente ASA / MSSL', 'ASA / MSSL contact', 'ASA- / MSSL-Ansprechperson', 'Référent MSST / ASA'],
            'HCM_MD.ROLE_SUVA_CONTACT' => ['Referente SUVA', 'SUVA contact', 'SUVA-Ansprechperson', 'Référent SUVA'],
            'HCM_MD.VALID_FROM' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valable dès'],
            'HCM_MD.VALID_TO' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'HCM_MD.APPOINTING_DOCUMENT' => ['Documento di nomina', 'Appointing document', 'Ernennungsdokument', 'Document de nomination'],
            'HCM_MD.MISSING_CERTIFICATE' => ['Attestato richiesto mancante o scaduto', 'Required certificate missing or expired', 'Erforderliches Zertifikat fehlt oder ist abgelaufen', 'Certificat requis manquant ou expiré'],

            'HCM_MD.TIME_BANK' => ['Banca ore', 'Time bank', 'Zeitkonto', 'Banque d’heures'],
            'HCM_MD.TIME_BANK_BALANCE' => ['Saldo banca ore', 'Time bank balance', 'Zeitkonto-Saldo', 'Solde de la banque d’heures'],
            'HCM_MD.TIME_BANK_LEDGER' => ['Movimenti', 'Ledger', 'Buchungen', 'Mouvements'],
            'HCM_MD.TIME_BANK_OPENING' => ['Saldo iniziale', 'Opening balance', 'Anfangssaldo', 'Solde initial'],
            'HCM_MD.TIME_BANK_OVERTIME_CREDIT' => ['Accredito da straordinario', 'Overtime credit', 'Gutschrift aus Überzeit', 'Crédit d’heures supplémentaires'],
            'HCM_MD.TIME_BANK_TIME_OFF' => ['Recupero', 'Time off taken', 'Zeitausgleich bezogen', 'Congé compensatoire pris'],
            'HCM_MD.TIME_BANK_ADJUSTMENT' => ['Rettifica manuale', 'Manual adjustment', 'Manuelle Korrektur', 'Correction manuelle'],
            'HCM_MD.TIME_BANK_EXPIRY' => ['Scadenza', 'Expiry', 'Verfall', 'Expiration'],
            'HCM_MD.TIME_BANK_CONVERT' => ['Converti lo straordinario del mese', 'Convert the overtime of the month', 'Überzeit des Monats umwandeln', 'Convertir les heures supplémentaires du mois'],
            'HCM_MD.TIME_BANK_CAP' => ['Limite massimo (minuti)', 'Cap (minutes)', 'Obergrenze (Minuten)', 'Plafond (minutes)'],
            'HCM_MD.TIME_BANK_EXPIRY_MONTHS' => ['Validità dei crediti (mesi)', 'Credit lifetime (months)', 'Gültigkeit der Gutschriften (Monate)', 'Validité des crédits (mois)'],
            'HCM_MD.REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],

            'HCM_MD.APPROVAL_CHAINS' => ['Catene di approvazione', 'Approval chains', 'Genehmigungsketten', 'Chaînes d’approbation'],
            'HCM_MD.APPROVAL_STEP' => ['Fase {n}', 'Step {n}', 'Stufe {n}', 'Étape {n}'],
            'HCM_MD.APPROVER_LINE_MANAGER' => ['Responsabile diretto', 'Line manager', 'Linienvorgesetzter', 'Supérieur direct'],
            'HCM_MD.APPROVER_ROLE' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'HCM_MD.APPROVER_USER' => ['Utente specifico', 'Specific user', 'Bestimmte Person', 'Utilisateur précis'],
            'HCM_MD.DECISION_PENDING' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'HCM_MD.DECISION_APPROVED' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'HCM_MD.DECISION_REJECTED' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],
            'HCM_MD.DECISION_SKIPPED' => ['Saltato', 'Skipped', 'Übersprungen', 'Ignoré'],
            'HCM_MD.STATUS_IN_APPROVAL' => ['In approvazione', 'In approval', 'In Genehmigung', 'En cours d’approbation'],
            'HCM_MD.PENDING_APPROVALS' => ['Approvazioni in attesa', 'Pending approvals', 'Ausstehende Genehmigungen', 'Approbations en attente'],
            'HCM_MD.DELEGATIONS' => ['Deleghe', 'Delegations', 'Stellvertretungen', 'Délégations'],
            'HCM_MD.DELEGATE_TO' => ['Delega a', 'Delegate to', 'Vertretung durch', 'Déléguer à'],
            'HCM_MD.ON_BEHALF_OF' => ['per conto di', 'on behalf of', 'im Auftrag von', 'au nom de'],

            'HCM_MD.WORK_LOCATION' => ['Luogo di lavoro', 'Work location', 'Arbeitsort', 'Lieu de travail'],
            'HCM_MD.WORK_LOCATION_OFFICE' => ['Ufficio', 'Office', 'Büro', 'Bureau'],
            'HCM_MD.WORK_LOCATION_REMOTE' => ['Remoto', 'Remote', 'Remote', 'À distance'],
            'HCM_MD.WORK_LOCATION_SMART_WORKING' => ['Smart working', 'Smart working', 'Smart Working', 'Télétravail'],
            'HCM_MD.WORK_LOCATION_CLIENT_SITE' => ['Presso il cliente', 'Client site', 'Beim Kunden', 'Chez le client'],
            'HCM_MD.WORK_LOCATION_FIELD' => ['Esterno', 'Field', 'Aussendienst', 'Extérieur'],
            'HCM_MD.WORK_LOCATION_UNSPECIFIED' => ['Non indicato', 'Not specified', 'Nicht angegeben', 'Non indiqué'],
            'HCM_MD.REMOTE_WORK_DAYS' => ['Giorni di lavoro da remoto', 'Remote work days', 'Tage im Homeoffice', 'Jours de télétravail'],

            'HCM_MD.EMERGENCY_CONTACTS' => ['Contatti di emergenza', 'Emergency contacts', 'Notfallkontakte', 'Contacts d’urgence'],
            'HCM_MD.RELATIONSHIP' => ['Relazione', 'Relationship', 'Beziehung', 'Lien'],
            'HCM_MD.PRIORITY' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'HCM_MD.EU_CITIZEN' => ['Cittadino UE/SEE/svizzero', 'EU/EEA/Swiss citizen', 'EU/EWR-/Schweizer Staatsangehörige', 'Citoyen UE/EEE/suisse'],
            'HCM_MD.RESIDENCE_PERMITS' => ['Permessi di soggiorno', 'Residence permits', 'Aufenthaltsbewilligungen', 'Permis de séjour'],
            'HCM_MD.PERMIT_EMPLOYMENT' => ['Lavoro subordinato', 'Employment', 'Unselbständige Erwerbstätigkeit', 'Travail salarié'],
            'HCM_MD.PERMIT_SELF_EMPLOYMENT' => ['Lavoro autonomo', 'Self-employment', 'Selbständige Erwerbstätigkeit', 'Travail indépendant'],
            'HCM_MD.PERMIT_FAMILY_REASONS' => ['Motivi familiari', 'Family reasons', 'Familiennachzug', 'Raisons familiales'],
            'HCM_MD.PERMIT_STUDY' => ['Studio', 'Study', 'Studium', 'Études'],
            'HCM_MD.PERMIT_RESEARCH' => ['Ricerca', 'Research', 'Forschung', 'Recherche'],
            'HCM_MD.PERMIT_EU_LONG_TERM' => ['Soggiornante UE di lungo periodo', 'EU long-term resident', 'Langfristig Aufenthaltsberechtigte (EU)', 'Résident de longue durée UE'],
            'HCM_MD.PERMIT_EU_BLUE_CARD' => ['Carta blu UE', 'EU Blue Card', 'Blaue Karte EU', 'Carte bleue européenne'],
            'HCM_MD.PERMIT_OTHER' => ['Altro', 'Other', 'Andere', 'Autre'],
            'HCM_MD.PERMIT_RENEWAL_REQUESTED' => ['Rinnovo richiesto', 'Renewal requested', 'Verlängerung beantragt', 'Renouvellement demandé'],
            'HCM_MD.QR_IBAN' => ['QR-IBAN', 'QR-IBAN', 'QR-IBAN', 'IBAN QR'],
            'HCM_MD.STATUS_SUSPENDED' => ['Sospeso', 'Suspended', 'Suspendiert', 'Suspendu'],
            'HCM_MD.STATUS_PARENTAL_LEAVE' => ['Congedo parentale', 'Parental leave', 'Elternurlaub', 'Congé parental'],
            'HCM_MD.SUSPEND' => ['Sospendi', 'Suspend', 'Suspendieren', 'Suspendre'],
            'HCM_MD.REINSTATE' => ['Riattiva', 'Reinstate', 'Wiedereinsetzen', 'Réintégrer'],
            'HCM_MD.START_PARENTAL_LEAVE' => ['Avvia congedo parentale', 'Start parental leave', 'Elternurlaub beginnen', 'Commencer le congé parental'],
            'HCM_MD.END_PARENTAL_LEAVE' => ['Termina congedo parentale', 'End parental leave', 'Elternurlaub beenden', 'Terminer le congé parental'],

            'HCM_MD.NOTICE_PERIOD' => ['Preavviso', 'Notice period', 'Kündigungsfrist', 'Délai de congé'],
            'HCM_MD.NOTICE_BASIS_CO_335C' => ['Art. 335c CO', 'CO art. 335c', 'Art. 335c OR', 'Art. 335c CO'],
            'HCM_MD.NOTICE_BASIS_CCNL' => ['CCNL', 'Collective agreement (CCNL)', 'Gesamtarbeitsvertrag (CCNL)', 'Convention collective (CCNL)'],
            'HCM_MD.NOTICE_END' => ['Fine del preavviso', 'End of notice', 'Ende der Kündigungsfrist', 'Fin du délai de congé'],
            'HCM_MD.INSTALLMENTS_PER_YEAR' => ['Mensilità annue', 'Installments per year', 'Monatslöhne pro Jahr', 'Mensualités par an'],
            'HCM_MD.DOCUMENT_VERSIONS' => ['Versioni del documento', 'Document versions', 'Dokumentversionen', 'Versions du document'],
            'HCM_MD.UPLOAD_NEW_VERSION' => ['Carica nuova versione', 'Upload new version', 'Neue Version hochladen', 'Téléverser une nouvelle version'],
            'HCM_MD.VERSION_N' => ['Versione {n}', 'Version {n}', 'Version {n}', 'Version {n}'],

            'HCM_MD.ALERT_CONTRACT_EXPIRING' => ['Contratto a termine in scadenza il {date}', 'Fixed-term contract ends on {date}', 'Befristeter Vertrag endet am {date}', 'Contrat à durée déterminée se termine le {date}'],
            'HCM_MD.ALERT_PROBATION_ENDING' => ['Fine del periodo di prova il {date}', 'Probation ends on {date}', 'Probezeit endet am {date}', 'Fin de la période d’essai le {date}'],
            'HCM_MD.ALERT_PERMIT_EXPIRING' => ['Permesso di soggiorno in scadenza il {date}', 'Residence permit expires on {date}', 'Aufenthaltsbewilligung läuft am {date} ab', 'Permis de séjour expire le {date}'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'de' => 2,
            'fr' => 3,
            default => 1,
        };

        return array_map(static fn (array $values): string => $values[$index], self::definitions());
    }
}
