<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the supplier qualification (compliance dossier) part of the supplier portal: the document templates of the
 * Italian and Swiss checklists (SUPPLIER_QUALIFICATION.DOC.<CODE>.NAME and .DESCRIPTION), statuses, criticality, the
 * dossier screens, emergency overrides, the passwordless login of the portal with its second factor, the portal users and
 * their roles, the notification texts and the codes the API reports (SUPPLIER_QUALIFICATION.ERROR.<code>).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (DURC, SOA, SDI, PEC, AVS, SUVA, LPP, UID, IVA) stay untranslated. Placeholders use {{name}}.
 */
final class SupplierQualificationFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        $definitions = [];

        foreach (self::documents() as $code => [$name, $description]) {
            $definitions["SUPPLIER_QUALIFICATION.DOC.{$code}.NAME"] = $name;
            $definitions["SUPPLIER_QUALIFICATION.DOC.{$code}.DESCRIPTION"] = $description;
        }

        return [...$definitions, ...self::screens(), ...self::portal(), ...self::errors()];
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
     * The document templates: name and description for every code of the catalogue.
     *
     * @return array<string, array{0: array{0: string, 1: string, 2: string, 3: string}, 1: array{0: string, 1: string, 2: string, 3: string}}>
     */
    private static function documents(): array
    {
        return [
            'DURC' => [
                ['DURC (documento unico di regolarità contributiva)', 'DURC (certificate of regular social security contributions)', 'DURC (Bescheinigung über die ordnungsgemässe Entrichtung der Sozialbeiträge)', 'DURC (certificat de régularité des cotisations sociales)'],
                ['Attesta la regolarità dei versamenti a INPS, INAIL e Casse Edili; richiesto per appalti e lavori. Validità 120 giorni.', 'Certifies that contributions to INPS, INAIL and the construction funds are paid; required for contract work. Valid 120 days.', 'Bescheinigt die Zahlung der Beiträge an INPS, INAIL und die Baukassen; für Werkverträge erforderlich. 120 Tage gültig.', 'Atteste le paiement des cotisations à l\'INPS, à l\'INAIL et aux caisses du bâtiment ; requis pour les marchés de travaux. Valable 120 jours.'],
            ],
            'VISURA_CAMERALE' => [
                ['Visura camerale (CCIAA)', 'Chamber of commerce extract (visura camerale)', 'Handelskammerauszug (Visura camerale)', 'Extrait de la chambre de commerce (visura camerale)'],
                ['Estratto del Registro delle Imprese: ragione sociale, legali rappresentanti, stato dell\'impresa e procedure concorsuali.', 'Extract of the business register: company name, legal representatives, status and insolvency proceedings.', 'Auszug aus dem Unternehmensregister: Firma, gesetzliche Vertreter, Status und Insolvenzverfahren.', 'Extrait du registre des entreprises : raison sociale, représentants légaux, statut et procédures collectives.'],
            ],
            'ANTIMAFIA' => [
                ['Certificazione antimafia', 'Anti-mafia certificate', 'Antimafia-Bescheinigung', 'Certificat antimafia'],
                ['Comunicazione o informazione antimafia della Prefettura (D.Lgs. 159/2011), richiesta per contratti pubblici e settori a rischio.', 'Anti-mafia communication or information of the Prefecture (D.Lgs. 159/2011), required for public contracts and risk sectors.', 'Antimafia-Mitteilung oder -Auskunft der Präfektur (D.Lgs. 159/2011), für öffentliche Aufträge und Risikobranchen erforderlich.', 'Communication ou information antimafia de la préfecture (D.Lgs. 159/2011), requise pour les marchés publics et les secteurs à risque.'],
            ],
            'DVR_POS' => [
                ['DVR e POS (valutazione dei rischi e piano operativo di sicurezza)', 'Risk assessment (DVR) and operational safety plan (POS)', 'Gefährdungsbeurteilung (DVR) und Sicherheitsplan (POS)', 'Évaluation des risques (DVR) et plan de sécurité (POS)'],
                ['Documento di valutazione dei rischi e piano operativo di sicurezza per lavori presso la sede o in cantiere (D.Lgs. 81/2008).', 'Risk assessment and operational safety plan for work on the premises or on site (D.Lgs. 81/2008).', 'Gefährdungsbeurteilung und Sicherheitsplan für Arbeiten vor Ort oder auf der Baustelle (D.Lgs. 81/2008).', 'Évaluation des risques et plan de sécurité pour les travaux sur site ou sur chantier (D.Lgs. 81/2008).'],
            ],
            'SOA' => [
                ['Attestazione SOA', 'SOA qualification attestation', 'SOA-Qualifikationsbescheinigung', 'Attestation de qualification SOA'],
                ['Attestazione di qualificazione per l\'esecuzione di lavori pubblici, con categorie e classifiche. Validità cinque anni.', 'Qualification attestation for public works, with categories and classes. Valid five years.', 'Qualifikationsbescheinigung für öffentliche Bauarbeiten mit Kategorien und Klassen. Fünf Jahre gültig.', 'Attestation de qualification pour les travaux publics, avec catégories et classes. Valable cinq ans.'],
            ],
            'F24_RITENUTE_APPALTI' => [
                ['F24 versamento ritenute negli appalti', 'F24 payment of withholding taxes on contract work', 'F24-Zahlung der Quellensteuern bei Werkverträgen', 'F24 versement des retenues sur marchés de travaux'],
                ['Modello F24 con le ritenute fiscali versate per i dipendenti impiegati nell\'appalto (art. 29 D.Lgs. 276/2003, art. 17-bis D.Lgs. 241/1997).', 'F24 form with the withholding taxes paid for the employees working on the contract (art. 29 D.Lgs. 276/2003, art. 17-bis D.Lgs. 241/1997).', 'F24-Formular mit den für die im Auftrag eingesetzten Mitarbeitenden abgeführten Quellensteuern (Art. 29 D.Lgs. 276/2003, Art. 17-bis D.Lgs. 241/1997).', 'Formulaire F24 des retenues fiscales versées pour les salariés employés sur le marché (art. 29 D.Lgs. 276/2003, art. 17-bis D.Lgs. 241/1997).'],
            ],
            'POLIZZA_RCT_RCO' => [
                ['Polizza RCT/RCO', 'Third party and employer liability policy (RCT/RCO)', 'Haftpflichtpolice Dritte und Arbeitgeber (RCT/RCO)', 'Police responsabilité civile tiers et employeurs (RCT/RCO)'],
                ['Polizza di responsabilità civile verso terzi e verso prestatori di lavoro con massimali adeguati; allegare quietanza di pagamento del premio.', 'Third party and employer liability policy with adequate limits; attach the premium payment receipt.', 'Haftpflichtpolice für Dritte und Arbeitnehmende mit angemessenen Deckungssummen; Prämienquittung beilegen.', 'Police de responsabilité civile envers les tiers et les salariés avec plafonds adéquats ; joindre la quittance de la prime.'],
            ],
            'UID_EXTRACT' => [
                ['Estratto del registro UID', 'UID register extract', 'UID-Registerauszug', 'Extrait du registre IDE (UID)'],
                ['Estratto del registro federale delle imprese (numero UID CHE-xxx.xxx.xxx) con ragione sociale e sede.', 'Extract of the federal enterprise register (UID number CHE-xxx.xxx.xxx) with company name and seat.', 'Auszug aus dem Unternehmens-Identifikationsregister (UID-Nummer CHE-xxx.xxx.xxx) mit Firma und Sitz.', 'Extrait du registre fédéral des entreprises (numéro IDE CHE-xxx.xxx.xxx) avec raison sociale et siège.'],
            ],
            'HANDELSREGISTER_EXTRACT' => [
                ['Estratto del registro di commercio', 'Commercial register extract', 'Handelsregisterauszug', 'Extrait du registre du commerce'],
                ['Estratto del registro di commercio cantonale con organi, diritto di firma e scopo sociale.', 'Extract of the cantonal commercial register with officers, signing authority and business purpose.', 'Auszug aus dem kantonalen Handelsregister mit Organen, Zeichnungsberechtigung und Zweck.', 'Extrait du registre du commerce cantonal avec organes, pouvoir de signature et but social.'],
            ],
            'SOCIAL_INSURANCE_CH' => [
                ['Conformità assicurazioni sociali (AVS/SUVA)', 'Social insurance compliance (AVS/SUVA)', 'Nachweis Sozialversicherungen (AHV/SUVA)', 'Conformité aux assurances sociales (AVS/SUVA)'],
                ['Conferma di affiliazione e di regolare pagamento dei contributi alle assicurazioni sociali svizzere.', 'Confirmation of affiliation and regular payment of contributions to the Swiss social insurances.', 'Bestätigung der Anschlusspflicht und der ordnungsgemässen Beitragszahlung an die Schweizer Sozialversicherungen.', 'Confirmation d\'affiliation et du paiement régulier des cotisations aux assurances sociales suisses.'],
            ],
            'BETREIBUNGSAUSZUG' => [
                ['Estratto dell\'Ufficio esecuzioni e fallimenti (Betreibungsauszug)', 'Debt enforcement register extract (Betreibungsauszug)', 'Betreibungsregisterauszug', 'Extrait du registre des poursuites (Betreibungsauszug)'],
                ['Estratto del registro delle esecuzioni: mostra procedure di esecuzione e attestati di carenza beni. Validità 90 giorni.', 'Extract of the debt enforcement register: shows enforcement proceedings and loss certificates. Valid 90 days.', 'Auszug aus dem Betreibungsregister: zeigt Betreibungen und Verlustscheine. 90 Tage gültig.', 'Extrait du registre des poursuites : montre les poursuites et les actes de défaut de biens. Valable 90 jours.'],
            ],
            'AVS_AI_IPG' => [
                ['Attestato AVS/AI/IPG', 'AVS/AI/IPG contribution certificate', 'AHV/IV/EO-Bescheinigung (AVS/AI/IPG)', 'Attestation AVS/AI/APG (AVS/AI/IPG)'],
                ['Attestato della cassa di compensazione: contributi AVS, AI e IPG pagati regolarmente.', 'Certificate of the compensation fund: AVS, AI and IPG contributions paid regularly.', 'Bescheinigung der Ausgleichskasse: AHV-, IV- und EO-Beiträge ordnungsgemäss bezahlt.', 'Attestation de la caisse de compensation : cotisations AVS, AI et APG payées régulièrement.'],
            ],
            'SUVA_LAINF' => [
                ['Attestato SUVA/LAINF (assicurazione infortuni)', 'SUVA / LAINF accident insurance certificate', 'SUVA/UVG-Bescheinigung (Unfallversicherung, LAINF)', 'Attestation SUVA/LAA (assurance accidents, LAINF)'],
                ['Conferma della copertura assicurativa contro gli infortuni dei collaboratori secondo la LAINF.', 'Confirmation of the accident insurance cover of the employees under the LAINF.', 'Bestätigung des Unfallversicherungsschutzes der Mitarbeitenden nach UVG (LAINF).', 'Confirmation de la couverture d\'assurance accidents des collaborateurs selon la LAA (LAINF).'],
            ],
            'LPP_PENSION' => [
                ['Attestato LPP (previdenza professionale)', 'LPP occupational pension certificate', 'BVG-Bescheinigung (berufliche Vorsorge, LPP)', 'Attestation LPP (prévoyance professionnelle)'],
                ['Conferma dell\'affiliazione a un istituto di previdenza e del pagamento dei contributi LPP.', 'Confirmation of affiliation to a pension fund and payment of LPP contributions.', 'Bestätigung des Anschlusses an eine Vorsorgeeinrichtung und der Zahlung der BVG-Beiträge.', 'Confirmation de l\'affiliation à une institution de prévoyance et du paiement des cotisations LPP.'],
            ],
            'POSTING_DECLARATION' => [
                ['Dichiarazione di distacco dei lavoratori (LDist/EntsG)', 'Posted workers declaration (LDist/EntsG)', 'Meldung entsandter Arbeitnehmer (EntsG/LDist)', 'Déclaration de détachement de travailleurs (LDist/EntsG)'],
                ['Notifica all\'autorità cantonale del mercato del lavoro prima dell\'inizio dei lavori dei lavoratori distaccati in Svizzera.', 'Notification to the cantonal labour market authority before posted workers start work in Switzerland.', 'Meldung an die kantonale Arbeitsmarktbehörde vor Arbeitsbeginn entsandter Arbeitnehmer in der Schweiz.', 'Annonce à l\'autorité cantonale du marché du travail avant le début des travaux des travailleurs détachés en Suisse.'],
            ],
            'PROFESSIONAL_LIABILITY_CH' => [
                ['Polizza RC professionale', 'Professional liability insurance', 'Berufshaftpflichtversicherung', 'Assurance responsabilité civile professionnelle'],
                ['Polizza di responsabilità civile professionale per servizi e consulenze, con massimale e scadenza.', 'Professional liability policy for services and consulting, with limit and expiry.', 'Berufshaftpflichtpolice für Dienstleistungen und Beratung mit Deckungssumme und Ablaufdatum.', 'Police de responsabilité civile professionnelle pour services et conseils, avec plafond et échéance.'],
            ],
            'INSURANCE_RC' => [
                ['Certificato assicurativo di responsabilità civile', 'Liability insurance certificate', 'Haftpflichtversicherungsbestätigung', 'Attestation d\'assurance responsabilité civile'],
                ['Certificato della compagnia di assicurazione con massimali e periodo di copertura; richiesto a ogni fornitore.', 'Certificate of the insurer with limits and period of cover; required from every supplier.', 'Bescheinigung des Versicherers mit Deckungssummen und Deckungszeitraum; von jedem Lieferanten verlangt.', 'Attestation de l\'assureur avec plafonds et période de couverture ; requise de chaque fournisseur.'],
            ],
            'ISO_9001' => [
                ['Certificato ISO 9001 (gestione della qualità)', 'ISO 9001 quality management certificate', 'ISO-9001-Zertifikat (Qualitätsmanagement)', 'Certificat ISO 9001 (management de la qualité)'],
                ['Certificato di un organismo accreditato per il sistema di gestione della qualità.', 'Certificate of an accredited body for the quality management system.', 'Zertifikat einer akkreditierten Stelle für das Qualitätsmanagementsystem.', 'Certificat d\'un organisme accrédité pour le système de management de la qualité.'],
            ],
            'ISO_14001' => [
                ['Certificato ISO 14001 (gestione ambientale)', 'ISO 14001 environmental management certificate', 'ISO-14001-Zertifikat (Umweltmanagement)', 'Certificat ISO 14001 (management environnemental)'],
                ['Certificato di un organismo accreditato per il sistema di gestione ambientale.', 'Certificate of an accredited body for the environmental management system.', 'Zertifikat einer akkreditierten Stelle für das Umweltmanagementsystem.', 'Certificat d\'un organisme accrédité pour le système de management environnemental.'],
            ],
            'ISO_45001' => [
                ['Certificato ISO 45001 (salute e sicurezza sul lavoro)', 'ISO 45001 occupational health and safety certificate', 'ISO-45001-Zertifikat (Arbeits- und Gesundheitsschutz)', 'Certificat ISO 45001 (santé et sécurité au travail)'],
                ['Certificato di un organismo accreditato per il sistema di gestione della salute e sicurezza sul lavoro.', 'Certificate of an accredited body for the occupational health and safety management system.', 'Zertifikat einer akkreditierten Stelle für das Managementsystem Arbeits- und Gesundheitsschutz.', 'Certificat d\'un organisme accrédité pour le système de management de la santé et sécurité au travail.'],
            ],
        ];
    }

    /**
     * Statuses, criticality, dossier screens, overrides, templates and notifications of the internal side.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            // Back office additions (issue #453, frontend back office screens).
            'SUPPLIER_QUALIFICATION.DOSSIER.OPEN' => ['Apri dossier', 'Open dossier', 'Dossier öffnen', 'Ouvrir le dossier'],
            'SUPPLIER_QUALIFICATION.DOSSIER.NO_SUPPLIERS' => ['Nessun fornitore corrisponde ai filtri.', 'No supplier matches the filters.', 'Kein Lieferant entspricht den Filtern.', 'Aucun fournisseur ne correspond aux filtres.'],
            'SUPPLIER_QUALIFICATION.DOSSIER.REVIEW' => ['Verifica', 'Review', 'Prüfen', 'Vérifier'],
            'SUPPLIER_QUALIFICATION.DOSSIER.TAB_DOCUMENTS' => ['Documenti', 'Documents', 'Dokumente', 'Documents'],
            'SUPPLIER_QUALIFICATION.DOSSIER.DECIDED_OK' => ['Decisione sul documento registrata.', 'Decision on the document recorded.', 'Entscheidung zum Dokument erfasst.', 'Décision sur le document enregistrée.'],
            'SUPPLIER_QUALIFICATION.DOSSIER.NO_PREVIEW' => ['Anteprima non disponibile per questo tipo di file: scarica il documento.', 'No preview for this file type: download the document.', 'Für diesen Dateityp ist keine Vorschau verfügbar: Dokument herunterladen.', 'Aucun aperçu pour ce type de fichier : téléchargez le document.'],
            'SUPPLIER_QUALIFICATION.DOSSIER.PREVIEW_FAILED' => ['Impossibile caricare il file.', 'The file could not be loaded.', 'Die Datei konnte nicht geladen werden.', 'Le fichier n’a pas pu être chargé.'],
            'SUPPLIER_QUALIFICATION.DOSSIER.REASON_REQUIRED' => ['Indica il motivo del rifiuto: il fornitore lo vedrà.', 'Give the reason for the rejection: the supplier will see it.', 'Geben Sie den Ablehnungsgrund an: Der Lieferant sieht ihn.', 'Indiquez le motif du refus : le fournisseur le verra.'],
            'SUPPLIER_QUALIFICATION.DOSSIER.HISTORY_EMPTY' => ['Nessuna versione precedente.', 'No earlier version.', 'Keine frühere Version.', 'Aucune version précédente.'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.EMPTY' => ['Nessuna deroga di emergenza.', 'No emergency override.', 'Keine Notfall-Ausnahme.', 'Aucune dérogation d’urgence.'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.USES' => ['Utilizzi', 'Uses', 'Verwendungen', 'Utilisations'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.GRANTED_OK' => ['Deroga concessa.', 'Override granted.', 'Ausnahme erteilt.', 'Dérogation accordée.'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.REVOKED_OK' => ['Deroga revocata.', 'Override revoked.', 'Ausnahme widerrufen.', 'Dérogation révoquée.'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.EMPTY' => ['Nessun utente del portale.', 'No portal user.', 'Keine Portalbenutzer.', 'Aucun utilisateur du portail.'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.INVITED_OK' => ['Invito inviato.', 'Invitation sent.', 'Einladung gesendet.', 'Invitation envoyée.'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.SENT_OK' => ['Invito inviato di nuovo.', 'Invitation sent again.', 'Einladung erneut gesendet.', 'Invitation renvoyée.'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.UPDATED_OK' => ['Utente aggiornato.', 'User updated.', 'Benutzer aktualisiert.', 'Utilisateur mis à jour.'],
            'SUPPLIER_QUALIFICATION.STATUS.APPROVED' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'SUPPLIER_QUALIFICATION.STATUS.PENDING_REVIEW' => ['In verifica', 'Pending review', 'In Prüfung', 'En cours de vérification'],
            'SUPPLIER_QUALIFICATION.STATUS.REJECTED' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],
            'SUPPLIER_QUALIFICATION.STATUS.EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'SUPPLIER_QUALIFICATION.STATUS.MISSING' => ['Mancante', 'Missing', 'Fehlt', 'Manquant'],
            'SUPPLIER_QUALIFICATION.STATUS.SUPERSEDED' => ['Sostituito', 'Superseded', 'Ersetzt', 'Remplacé'],
            'SUPPLIER_QUALIFICATION.REASON.missing' => ['Documento mancante', 'Document missing', 'Dokument fehlt', 'Document manquant'],
            'SUPPLIER_QUALIFICATION.REASON.rejected' => ['Documento rifiutato', 'Document rejected', 'Dokument abgelehnt', 'Document refusé'],
            'SUPPLIER_QUALIFICATION.REASON.expired' => ['Documento scaduto', 'Document expired', 'Dokument abgelaufen', 'Document expiré'],
            'SUPPLIER_QUALIFICATION.CRITICALITY.LABEL' => ['Criticità', 'Criticality', 'Kritikalität', 'Criticité'],
            'SUPPLIER_QUALIFICATION.CRITICALITY.BLOCKING' => ['Bloccante', 'Blocking', 'Blockierend', 'Bloquant'],
            'SUPPLIER_QUALIFICATION.CRITICALITY.WARNING' => ['Avviso', 'Warning', 'Warnung', 'Avertissement'],
            'SUPPLIER_QUALIFICATION.CRITICALITY.BLOCKING_HINT' => ['Se manca, è rifiutato o scaduto, ordini di acquisto e pagamenti al fornitore sono bloccati.', 'When missing, rejected or expired, purchase orders and payments to the supplier are blocked.', 'Fehlt, abgelehnt oder abgelaufen: Bestellungen und Zahlungen an den Lieferanten sind blockiert.', 'S\'il manque, est refusé ou expiré, les commandes et les paiements au fournisseur sont bloqués.'],
            'SUPPLIER_QUALIFICATION.CRITICALITY.WARNING_HINT' => ['Se manca o scade compare solo come avviso nel dossier e negli alert.', 'When missing or expired it only shows as a warning in the dossier and in the alerts.', 'Fehlt oder läuft es ab, erscheint nur eine Warnung im Dossier und in den Alarmen.', 'S\'il manque ou expire, il n\'apparaît que comme avertissement dans le dossier et les alertes.'],
            'SUPPLIER_QUALIFICATION.DOSSIER.TITLE' => ['Dossier di conformità', 'Compliance dossier', 'Compliance-Dossier', 'Dossier de conformité'],
            'SUPPLIER_QUALIFICATION.DOSSIER.SUBTITLE' => ['Documenti richiesti al fornitore per paese e categoria', 'Documents required from the supplier by country and category', 'Vom Lieferanten verlangte Dokumente nach Land und Kategorie', 'Documents requis du fournisseur par pays et catégorie'],
            'SUPPLIER_QUALIFICATION.DOSSIER.COMPLETENESS' => ['Completezza', 'Completeness', 'Vollständigkeit', 'Complétude'],
            'SUPPLIER_QUALIFICATION.DOSSIER.REQUIRED_DOCUMENTS' => ['Documenti richiesti', 'Required documents', 'Erforderliche Dokumente', 'Documents requis'],
            'SUPPLIER_QUALIFICATION.DOSSIER.BLOCKED' => ['Bloccato', 'Blocked', 'Blockiert', 'Bloqué'],
            'SUPPLIER_QUALIFICATION.DOSSIER.COMPLIANT' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
            'SUPPLIER_QUALIFICATION.DOSSIER.BLOCKING_ISSUES' => ['Documenti bloccanti', 'Blocking documents', 'Blockierende Dokumente', 'Documents bloquants'],
            'SUPPLIER_QUALIFICATION.DOSSIER.WARNINGS' => ['Avvisi', 'Warnings', 'Warnungen', 'Avertissements'],
            'SUPPLIER_QUALIFICATION.DOSSIER.EMPTY' => ['Nessun documento richiesto per questo fornitore.', 'No document is required from this supplier.', 'Von diesem Lieferanten sind keine Dokumente verlangt.', 'Aucun document n\'est requis de ce fournisseur.'],
            'SUPPLIER_QUALIFICATION.DOSSIER.COLUMN.DOCUMENT' => ['Documento', 'Document', 'Dokument', 'Document'],
            'SUPPLIER_QUALIFICATION.DOSSIER.COLUMN.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'SUPPLIER_QUALIFICATION.DOSSIER.COLUMN.EXPIRY' => ['Scadenza', 'Expiry', 'Ablauf', 'Échéance'],
            'SUPPLIER_QUALIFICATION.DOSSIER.COLUMN.CRITICALITY' => ['Criticità', 'Criticality', 'Kritikalität', 'Criticité'],
            'SUPPLIER_QUALIFICATION.DOSSIER.COLUMN.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'SUPPLIER_QUALIFICATION.DOSSIER.EXPIRES_IN_DAYS' => ['Scade tra {{days}} giorni', 'Expires in {{days}} days', 'Läuft in {{days}} Tagen ab', 'Expire dans {{days}} jours'],
            'SUPPLIER_QUALIFICATION.DOSSIER.EXPIRES_TODAY' => ['Scade oggi', 'Expires today', 'Läuft heute ab', 'Expire aujourd\'hui'],
            'SUPPLIER_QUALIFICATION.DOSSIER.EXPIRED_DAYS_AGO' => ['Scaduto da {{days}} giorni', 'Expired {{days}} days ago', 'Seit {{days}} Tagen abgelaufen', 'Expiré depuis {{days}} jours'],
            'SUPPLIER_QUALIFICATION.DOSSIER.NO_EXPIRY' => ['Senza scadenza', 'No expiry', 'Ohne Ablauf', 'Sans échéance'],
            'SUPPLIER_QUALIFICATION.DOSSIER.LEGAL_REFERENCE' => ['Riferimento normativo', 'Legal reference', 'Rechtsgrundlage', 'Référence légale'],
            'SUPPLIER_QUALIFICATION.DOSSIER.ISSUING_AUTHORITY' => ['Ente emittente', 'Issuing authority', 'Ausstellende Stelle', 'Autorité émettrice'],
            'SUPPLIER_QUALIFICATION.DOSSIER.REFERENCE' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'SUPPLIER_QUALIFICATION.DOSSIER.ISSUED_AT' => ['Data di emissione', 'Issue date', 'Ausstellungsdatum', 'Date d\'émission'],
            'SUPPLIER_QUALIFICATION.DOSSIER.EXPIRES_AT' => ['Data di scadenza', 'Expiry date', 'Ablaufdatum', 'Date d\'échéance'],
            'SUPPLIER_QUALIFICATION.DOSSIER.UPLOAD' => ['Carica documento', 'Upload document', 'Dokument hochladen', 'Téléverser le document'],
            'SUPPLIER_QUALIFICATION.DOSSIER.REPLACE' => ['Sostituisci documento', 'Replace document', 'Dokument ersetzen', 'Remplacer le document'],
            'SUPPLIER_QUALIFICATION.DOSSIER.HISTORY' => ['Storico', 'History', 'Verlauf', 'Historique'],
            'SUPPLIER_QUALIFICATION.DOSSIER.PREVIEW' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'SUPPLIER_QUALIFICATION.DOSSIER.DOWNLOAD' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'SUPPLIER_QUALIFICATION.DOSSIER.APPROVE' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'SUPPLIER_QUALIFICATION.DOSSIER.REJECT' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'SUPPLIER_QUALIFICATION.DOSSIER.REJECTION_REASON' => ['Motivo del rifiuto', 'Rejection reason', 'Ablehnungsgrund', 'Motif du refus'],
            'SUPPLIER_QUALIFICATION.DOSSIER.REVIEWER_NOTES' => ['Note del revisore', 'Reviewer notes', 'Notizen der Prüfung', 'Notes du vérificateur'],
            'SUPPLIER_QUALIFICATION.DOSSIER.PENDING_RENEWAL' => ['Rinnovo in verifica', 'Renewal under review', 'Erneuerung in Prüfung', 'Renouvellement en cours de vérification'],
            'SUPPLIER_QUALIFICATION.DOSSIER.FILTER.SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPPLIER_QUALIFICATION.DOSSIER.FILTER.STATUS' => ['Stato verifica', 'Verification status', 'Prüfstatus', 'Statut de vérification'],
            'SUPPLIER_QUALIFICATION.DOSSIER.FILTER.EXPIRING_WITHIN' => ['In scadenza entro (giorni)', 'Expiring within (days)', 'Läuft ab innerhalb (Tage)', 'Expire dans (jours)'],
            'SUPPLIER_QUALIFICATION.DOSSIER.FILTER.ONLY_BLOCKED' => ['Solo fornitori bloccati', 'Blocked suppliers only', 'Nur blockierte Lieferanten', 'Fournisseurs bloqués uniquement'],
            'SUPPLIER_QUALIFICATION.DOSSIER.FILTER.ALL' => ['Tutti', 'All', 'Alle', 'Tous'],
            'SUPPLIER_QUALIFICATION.DOSSIER.SUPPLIERS_TITLE' => ['Conformità dei fornitori', 'Supplier compliance', 'Lieferanten-Compliance', 'Conformité des fournisseurs'],
            'SUPPLIER_QUALIFICATION.TEMPLATES.TITLE' => ['Modelli di conformità', 'Compliance templates', 'Compliance-Vorlagen', 'Modèles de conformité'],
            'SUPPLIER_QUALIFICATION.TEMPLATES.SEED' => ['Crea i modelli standard IT e CH', 'Create the standard IT and CH templates', 'Standardvorlagen IT und CH erstellen', 'Créer les modèles standard IT et CH'],
            'SUPPLIER_QUALIFICATION.TEMPLATES.APPLY_CRITICALITY' => ['Allinea anche criticità e obbligatorietà dei modelli esistenti', 'Also align criticality and mandatory flag of the existing templates', 'Auch Kritikalität und Pflichtkennzeichen bestehender Vorlagen angleichen', 'Aligner aussi la criticité et le caractère obligatoire des modèles existants'],
            'SUPPLIER_QUALIFICATION.TEMPLATES.RESULT' => ['{{created}} modelli creati, {{updated}} aggiornati', '{{created}} templates created, {{updated}} updated', '{{created}} Vorlagen erstellt, {{updated}} aktualisiert', '{{created}} modèles créés, {{updated}} mis à jour'],
            'SUPPLIER_QUALIFICATION.TEMPLATES.ALREADY_PRESENT' => ['Già presente', 'Already present', 'Bereits vorhanden', 'Déjà présent'],
            'SUPPLIER_QUALIFICATION.REQUIREMENT.CATEGORY' => ['Categoria fornitore', 'Supplier category', 'Lieferantenkategorie', 'Catégorie de fournisseur'],
            'SUPPLIER_QUALIFICATION.REQUIREMENT.ALERT_STEPS' => ['Avvisi (giorni prima della scadenza)', 'Alerts (days before expiry)', 'Warnungen (Tage vor Ablauf)', 'Alertes (jours avant l\'échéance)'],
            'SUPPLIER_QUALIFICATION.REQUIREMENT.ALERT_STEPS_HINT' => ['Di default 30, 15 e 7 giorni prima e il giorno della scadenza.', 'By default 30, 15 and 7 days before and on the expiry day.', 'Standardmässig 30, 15 und 7 Tage vorher und am Ablauftag.', 'Par défaut 30, 15 et 7 jours avant et le jour de l\'échéance.'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.TITLE' => ['Sblocchi d\'emergenza', 'Emergency overrides', 'Notfallfreigaben', 'Dérogations d\'urgence'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.GRANT' => ['Concedi sblocco', 'Grant override', 'Freigabe erteilen', 'Accorder une dérogation'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.REVOKE' => ['Revoca sblocco', 'Revoke override', 'Freigabe widerrufen', 'Révoquer la dérogation'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.SCOPE_LABEL' => ['Ambito', 'Scope', 'Geltungsbereich', 'Portée'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.SCOPE.PURCHASE_ORDER' => ['Ordini di acquisto', 'Purchase orders', 'Bestellungen', 'Commandes'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.SCOPE.PAYMENT' => ['Pagamenti', 'Payments', 'Zahlungen', 'Paiements'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.SCOPE.BOTH' => ['Ordini e pagamenti', 'Orders and payments', 'Bestellungen und Zahlungen', 'Commandes et paiements'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.REASON' => ['Motivo (obbligatorio)', 'Reason (required)', 'Begründung (Pflicht)', 'Motif (obligatoire)'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.EXPIRES_AT' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu\'au'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.ACTIVE' => ['Sblocco attivo', 'Override active', 'Freigabe aktiv', 'Dérogation active'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.INACTIVE' => ['Scaduto o revocato', 'Expired or revoked', 'Abgelaufen oder widerrufen', 'Expirée ou révoquée'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.USED_TIMES' => ['Usato {{count}} volte', 'Used {{count}} times', '{{count}}-mal verwendet', 'Utilisée {{count}} fois'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.GRANTED_BY' => ['Concesso da', 'Granted by', 'Erteilt von', 'Accordée par'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.CONFIRM_REVOKE' => ['Revocare lo sblocco? Il blocco di ordini e pagamenti tornerà attivo.', 'Revoke the override? The block on orders and payments applies again.', 'Freigabe widerrufen? Die Sperre für Bestellungen und Zahlungen gilt wieder.', 'Révoquer la dérogation ? Le blocage des commandes et paiements s\'applique de nouveau.'],
            'SUPPLIER_QUALIFICATION.OVERRIDE.WARNING' => ['Ogni uso dello sblocco è registrato nel registro di audit.', 'Every use of the override is recorded in the audit ledger.', 'Jede Verwendung der Freigabe wird im Audit-Protokoll festgehalten.', 'Chaque utilisation de la dérogation est consignée dans le journal d\'audit.'],
            'SUPPLIER_QUALIFICATION.NOTIFICATION.EXPIRING' => ['Il documento "{{document}}" del fornitore {{supplier}} scade il {{date}} (tra {{days}} giorni).', 'The document "{{document}}" of supplier {{supplier}} expires on {{date}} (in {{days}} days).', 'Das Dokument "{{document}}" des Lieferanten {{supplier}} läuft am {{date}} ab (in {{days}} Tagen).', 'Le document "{{document}}" du fournisseur {{supplier}} expire le {{date}} (dans {{days}} jours).'],
            'SUPPLIER_QUALIFICATION.NOTIFICATION.EXPIRY_DAY' => ['Il documento "{{document}}" del fornitore {{supplier}} scade oggi ({{date}}).', 'The document "{{document}}" of supplier {{supplier}} expires today ({{date}}).', 'Das Dokument "{{document}}" des Lieferanten {{supplier}} läuft heute ab ({{date}}).', 'Le document "{{document}}" du fournisseur {{supplier}} expire aujourd\'hui ({{date}}).'],
            'SUPPLIER_QUALIFICATION.NOTIFICATION.EXPIRED' => ['Il documento "{{document}}" del fornitore {{supplier}} è scaduto il {{date}}.', 'The document "{{document}}" of supplier {{supplier}} expired on {{date}}.', 'Das Dokument "{{document}}" des Lieferanten {{supplier}} ist am {{date}} abgelaufen.', 'Le document "{{document}}" du fournisseur {{supplier}} a expiré le {{date}}.'],
            'SUPPLIER_QUALIFICATION.PORTAL_NOTIFICATION.EXPIRING' => ['Il tuo documento "{{document}}" scade il {{date}} (tra {{days}} giorni).', 'Your document "{{document}}" expires on {{date}} (in {{days}} days).', 'Ihr Dokument "{{document}}" läuft am {{date}} ab (in {{days}} Tagen).', 'Votre document "{{document}}" expire le {{date}} (dans {{days}} jours).'],
            'SUPPLIER_QUALIFICATION.PORTAL_NOTIFICATION.EXPIRY_DAY' => ['Il tuo documento "{{document}}" scade oggi ({{date}}).', 'Your document "{{document}}" expires today ({{date}}).', 'Ihr Dokument "{{document}}" läuft heute ab ({{date}}).', 'Votre document "{{document}}" expire aujourd\'hui ({{date}}).'],
            'SUPPLIER_QUALIFICATION.PORTAL_NOTIFICATION.EXPIRED' => ['Il tuo documento "{{document}}" è scaduto il {{date}}.', 'Your document "{{document}}" expired on {{date}}.', 'Ihr Dokument "{{document}}" ist am {{date}} abgelaufen.', 'Votre document "{{document}}" a expiré le {{date}}.'],
        ];
    }

    /**
     * The supplier side: blocked orders warning, passwordless login, second factor, portal users and roles.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function portal(): array
    {
        return [
            'SUPPLIER_QUALIFICATION.PORTAL.DOSSIER_TITLE' => ['Il mio dossier di conformità', 'My compliance dossier', 'Mein Compliance-Dossier', 'Mon dossier de conformité'],
            'SUPPLIER_QUALIFICATION.PORTAL.BLOCKED_WARNING' => ['Ordini di acquisto e pagamenti sono sospesi finché i documenti bloccanti elencati non sono validi. Carica i documenti rinnovati.', 'Purchase orders and payments are on hold until the blocking documents listed are valid. Upload the renewed documents.', 'Bestellungen und Zahlungen sind ausgesetzt, bis die aufgeführten blockierenden Dokumente gültig sind. Laden Sie die erneuerten Dokumente hoch.', 'Les commandes et les paiements sont suspendus tant que les documents bloquants listés ne sont pas valides. Téléversez les documents renouvelés.'],
            'SUPPLIER_QUALIFICATION.PORTAL.UPLOAD_HINT' => ['PDF, JPG o PNG fino a 10 MB. Un nuovo documento sostituisce quello in attesa di verifica.', 'PDF, JPG or PNG up to 10 MB. A new document replaces the one waiting for review.', 'PDF, JPG oder PNG bis 10 MB. Ein neues Dokument ersetzt das in Prüfung befindliche.', 'PDF, JPG ou PNG jusqu\'à 10 Mo. Un nouveau document remplace celui en attente de vérification.'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.TITLE' => ['Accedi al portale fornitori', 'Log in to the supplier portal', 'Im Lieferantenportal anmelden', 'Se connecter au portail fournisseurs'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.EMAIL' => ['Email', 'Email', 'E-Mail', 'E-mail'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.SEND_CODE' => ['Invia il codice', 'Send the code', 'Code senden', 'Envoyer le code'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.CODE_SENT' => ['Se l\'indirizzo è registrato, riceverai un codice a 6 cifre e un link valido 10 minuti.', 'If the address is registered, you will receive a 6-digit code and a link valid for 10 minutes.', 'Ist die Adresse registriert, erhalten Sie einen 6-stelligen Code und einen 10 Minuten gültigen Link.', 'Si l\'adresse est enregistrée, vous recevrez un code à 6 chiffres et un lien valable 10 minutes.'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.CODE' => ['Codice a 6 cifre', '6-digit code', '6-stelliger Code', 'Code à 6 chiffres'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.VERIFY' => ['Accedi', 'Log in', 'Anmelden', 'Se connecter'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.RESEND' => ['Invia un nuovo codice', 'Send a new code', 'Neuen Code senden', 'Envoyer un nouveau code'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.SECOND_FACTOR_TITLE' => ['Verifica in due passaggi', 'Two-step verification', 'Zwei-Schritt-Verifizierung', 'Vérification en deux étapes'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.SECOND_FACTOR_TOTP' => ['Inserisci il codice dell\'app di autenticazione.', 'Enter the code of your authenticator app.', 'Geben Sie den Code Ihrer Authenticator-App ein.', 'Saisissez le code de votre application d\'authentification.'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.SECOND_FACTOR_EMAIL' => ['Abbiamo inviato un codice alla tua email.', 'We sent a code to your email.', 'Wir haben einen Code an Ihre E-Mail gesendet.', 'Nous avons envoyé un code à votre e-mail.'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.LOGOUT' => ['Esci', 'Log out', 'Abmelden', 'Se déconnecter'],
            'SUPPLIER_QUALIFICATION.PORTAL.LOGIN.SESSION_EXPIRED' => ['La sessione è scaduta. Accedi di nuovo.', 'Your session has expired. Log in again.', 'Ihre Sitzung ist abgelaufen. Melden Sie sich erneut an.', 'Votre session a expiré. Reconnectez-vous.'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.TITLE' => ['Verifica in due passaggi', 'Two-step verification', 'Zwei-Schritt-Verifizierung', 'Vérification en deux étapes'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.ENABLE' => ['Attiva', 'Enable', 'Aktivieren', 'Activer'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.DISABLE' => ['Disattiva', 'Disable', 'Deaktivieren', 'Désactiver'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.METHOD' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.METHOD_TOTP' => ['App di autenticazione', 'Authenticator app', 'Authenticator-App', 'Application d\'authentification'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.METHOD_EMAIL' => ['Codice via email', 'Code by email', 'Code per E-Mail', 'Code par e-mail'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.SCAN' => ['Inquadra il codice QR con l\'app oppure inserisci la chiave segreta.', 'Scan the QR code with the app or enter the secret key.', 'Scannen Sie den QR-Code mit der App oder geben Sie den geheimen Schlüssel ein.', 'Scannez le code QR avec l\'application ou saisissez la clé secrète.'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.SECRET' => ['Chiave segreta', 'Secret key', 'Geheimer Schlüssel', 'Clé secrète'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.ENTER_CODE' => ['Inserisci il codice per confermare', 'Enter the code to confirm', 'Code zur Bestätigung eingeben', 'Saisissez le code pour confirmer'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.SEND_CODE' => ['Invia il codice via email', 'Send the code by email', 'Code per E-Mail senden', 'Envoyer le code par e-mail'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.ENABLED' => ['Verifica in due passaggi attiva', 'Two-step verification is on', 'Zwei-Schritt-Verifizierung ist aktiv', 'La vérification en deux étapes est activée'],
            'SUPPLIER_QUALIFICATION.PORTAL.TWO_FACTOR.DISABLED' => ['Verifica in due passaggi non attiva', 'Two-step verification is off', 'Zwei-Schritt-Verifizierung ist nicht aktiv', 'La vérification en deux étapes est désactivée'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.TITLE' => ['Utenti del portale', 'Portal users', 'Portalbenutzer', 'Utilisateurs du portail'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.INVITE' => ['Invita un utente', 'Invite a user', 'Benutzer einladen', 'Inviter un utilisateur'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.EMAIL' => ['Email', 'Email', 'E-Mail', 'E-mail'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.ROLE' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.LAST_LOGIN' => ['Ultimo accesso', 'Last login', 'Letzte Anmeldung', 'Dernière connexion'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.TWO_FACTOR' => ['Verifica in due passaggi', 'Two-step verification', 'Zwei-Schritt-Verifizierung', 'Vérification en deux étapes'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.SUSPEND' => ['Sospendi', 'Suspend', 'Sperren', 'Suspendre'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.REACTIVATE' => ['Riattiva', 'Reactivate', 'Reaktivieren', 'Réactiver'],
            'SUPPLIER_QUALIFICATION.PORTAL.USERS.RESEND_INVITATION' => ['Reinvia l\'invito', 'Resend the invitation', 'Einladung erneut senden', 'Renvoyer l\'invitation'],
            'SUPPLIER_QUALIFICATION.PORTAL.ROLE.OWNER' => ['Proprietario', 'Owner', 'Eigentümer', 'Propriétaire'],
            'SUPPLIER_QUALIFICATION.PORTAL.ROLE.ADMIN' => ['Amministratore', 'Administrator', 'Administrator', 'Administrateur'],
            'SUPPLIER_QUALIFICATION.PORTAL.ROLE.ACCOUNTING' => ['Amministrazione e contabilità', 'Accounting', 'Buchhaltung', 'Comptabilité'],
            'SUPPLIER_QUALIFICATION.PORTAL.ROLE.LOGISTICS' => ['Logistica', 'Logistics', 'Logistik', 'Logistique'],
            'SUPPLIER_QUALIFICATION.PORTAL.ROLE.QUALITY' => ['Qualità', 'Quality', 'Qualität', 'Qualité'],
            'SUPPLIER_QUALIFICATION.PORTAL.USER_STATUS.ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'SUPPLIER_QUALIFICATION.PORTAL.USER_STATUS.INVITED' => ['Invitato', 'Invited', 'Eingeladen', 'Invité'],
            'SUPPLIER_QUALIFICATION.PORTAL.USER_STATUS.SUSPENDED' => ['Sospeso', 'Suspended', 'Gesperrt', 'Suspendu'],
        ];
    }

    /**
     * The codes the API reports in invalid_params[].code.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'SUPPLIER_QUALIFICATION.ERROR.supplier_compliance_blocked' => ['Operazione bloccata: il fornitore ha documenti di conformità bloccanti non validi.', 'Operation blocked: the supplier has blocking compliance documents that are not valid.', 'Vorgang blockiert: Der Lieferant hat blockierende Compliance-Dokumente, die nicht gültig sind.', 'Opération bloquée : le fournisseur a des documents de conformité bloquants non valides.'],
            'SUPPLIER_QUALIFICATION.ERROR.override_reason_required' => ['Per concedere uno sblocco d\'emergenza serve un motivo.', 'A reason is required to grant an emergency override.', 'Für eine Notfallfreigabe ist eine Begründung erforderlich.', 'Un motif est requis pour accorder une dérogation d\'urgence.'],
            'SUPPLIER_QUALIFICATION.ERROR.override_expiry_in_past' => ['La scadenza dello sblocco deve essere nel futuro.', 'The expiry of the override must be in the future.', 'Das Ablaufdatum der Freigabe muss in der Zukunft liegen.', 'L\'échéance de la dérogation doit être dans le futur.'],
            'SUPPLIER_QUALIFICATION.ERROR.override_expiry_too_far' => ['Uno sblocco non può durare più di {{days}} giorni.', 'An override cannot last more than {{days}} days.', 'Eine Freigabe darf höchstens {{days}} Tage dauern.', 'Une dérogation ne peut pas durer plus de {{days}} jours.'],
            'SUPPLIER_QUALIFICATION.ERROR.override_already_revoked' => ['Questo sblocco è già stato revocato.', 'This override has already been revoked.', 'Diese Freigabe wurde bereits widerrufen.', 'Cette dérogation a déjà été révoquée.'],
            'SUPPLIER_QUALIFICATION.ERROR.invalid_code' => ['Il codice o il link non è valido o è scaduto. Richiedi un nuovo codice.', 'The code or link is not valid or has expired. Request a new code.', 'Der Code oder Link ist ungültig oder abgelaufen. Fordern Sie einen neuen Code an.', 'Le code ou le lien n\'est pas valide ou a expiré. Demandez un nouveau code.'],
            'SUPPLIER_QUALIFICATION.ERROR.invalid_second_factor' => ['Il codice del secondo fattore non è valido o è scaduto.', 'The second factor code is not valid or has expired.', 'Der Code des zweiten Faktors ist ungültig oder abgelaufen.', 'Le code du second facteur n\'est pas valide ou a expiré.'],
            'SUPPLIER_QUALIFICATION.ERROR.account_suspended' => ['Questo account è sospeso. Contatta il tuo cliente.', 'This account is suspended. Contact your customer.', 'Dieses Konto ist gesperrt. Wenden Sie sich an Ihren Kunden.', 'Ce compte est suspendu. Contactez votre client.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_credentials_required' => ['Serve un token fornitore o un token di sessione.', 'A supplier token or a session token is required.', 'Ein Lieferanten-Token oder ein Sitzungstoken ist erforderlich.', 'Un jeton fournisseur ou un jeton de session est requis.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_token_invalid' => ['Il token del fornitore non è valido o è scaduto.', 'The supplier token is not valid or has expired.', 'Das Lieferanten-Token ist ungültig oder abgelaufen.', 'Le jeton du fournisseur n\'est pas valide ou a expiré.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_session_invalid' => ['La sessione non è valida, è scaduta oppure l\'account è sospeso.', 'The session is not valid, has expired or the account is suspended.', 'Die Sitzung ist ungültig oder abgelaufen, oder das Konto ist gesperrt.', 'La session n\'est pas valide, a expiré ou le compte est suspendu.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_user_required' => ['Questa azione richiede un accesso personale al portale fornitori.', 'This action needs a personal login of the supplier portal.', 'Diese Aktion erfordert eine persönliche Anmeldung im Lieferantenportal.', 'Cette action nécessite une connexion personnelle au portail fournisseurs.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_user_admin_required' => ['Solo i proprietari e gli amministratori dell\'organizzazione possono gestirne gli utenti.', 'Only owners and administrators of the organisation can manage its users.', 'Nur Eigentümer und Administratoren der Organisation können deren Benutzer verwalten.', 'Seuls les propriétaires et les administrateurs de l\'organisation peuvent gérer ses utilisateurs.'],
            'SUPPLIER_QUALIFICATION.ERROR.only_owner_manages_owners' => ['Solo un proprietario può invitare, modificare o sospendere un proprietario.', 'Only an owner can invite, change or suspend an owner.', 'Nur ein Eigentümer kann einen Eigentümer einladen, ändern oder sperren.', 'Seul un propriétaire peut inviter, modifier ou suspendre un propriétaire.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_user_exists' => ['Esiste già un utente con questa email per questo fornitore.', 'A user with this email already exists for this supplier.', 'Für diesen Lieferanten existiert bereits ein Benutzer mit dieser E-Mail-Adresse.', 'Un utilisateur avec cet e-mail existe déjà pour ce fournisseur.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_user_not_invited' => ['Questo utente ha già effettuato l\'accesso: nessun invito in sospeso.', 'This user has already logged in: no invitation is pending.', 'Dieser Benutzer hat sich bereits angemeldet: Es steht keine Einladung aus.', 'Cet utilisateur s\'est déjà connecté : aucune invitation en attente.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_user_already_suspended' => ['Questo utente è già sospeso.', 'This user is already suspended.', 'Dieser Benutzer ist bereits gesperrt.', 'Cet utilisateur est déjà suspendu.'],
            'SUPPLIER_QUALIFICATION.ERROR.portal_user_not_suspended' => ['Questo utente non è sospeso.', 'This user is not suspended.', 'Dieser Benutzer ist nicht gesperrt.', 'Cet utilisateur n\'est pas suspendu.'],
            'SUPPLIER_QUALIFICATION.ERROR.cannot_suspend_yourself' => ['Non puoi sospendere te stesso.', 'You cannot suspend yourself.', 'Sie können sich nicht selbst sperren.', 'Vous ne pouvez pas vous suspendre vous-même.'],
            'SUPPLIER_QUALIFICATION.ERROR.last_owner' => ['L\'organizzazione deve mantenere almeno un proprietario attivo.', 'The organisation must keep at least one active owner.', 'Die Organisation muss mindestens einen aktiven Eigentümer behalten.', 'L\'organisation doit conserver au moins un propriétaire actif.'],
            'SUPPLIER_QUALIFICATION.ERROR.two_factor_already_enabled' => ['Il secondo fattore è già attivo.', 'The second factor is already enabled.', 'Der zweite Faktor ist bereits aktiviert.', 'Le second facteur est déjà activé.'],
            'SUPPLIER_QUALIFICATION.ERROR.two_factor_not_enabled' => ['Il secondo fattore non è attivo.', 'The second factor is not enabled.', 'Der zweite Faktor ist nicht aktiviert.', 'Le second facteur n\'est pas activé.'],
            'SUPPLIER_QUALIFICATION.ERROR.two_factor_code_not_by_email' => ['Il secondo fattore di questo utente è un\'app di autenticazione: usa il suo codice.', 'The second factor of this user is an authenticator app: use its code.', 'Der zweite Faktor dieses Benutzers ist eine Authenticator-App: Verwenden Sie deren Code.', 'Le second facteur de cet utilisateur est une application d\'authentification : utilisez son code.'],
        ];
    }
}
