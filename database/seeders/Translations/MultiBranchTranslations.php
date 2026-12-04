<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the multi-branch module (Mod 185, issue 431) in it / en / de / fr: API errors (BRANCH.ERR) and messages (BRANCH.MSG) and, merged from
 * MultiBranchUiTranslations, the labels of the Angular screens (NAV.*, PAGE_TITLE.*, BRANCH.UI.*, BRANCH.V.*). Each entry is [it, en, de, fr]. Legal and
 * technical acronyms (SDI, REA, ZEFIX, BUR, REE, QR-IBAN, LIPE, F24, ATECO, IVA, MWST) stay untranslated. Placeholders are written {name}.
 */
final class MultiBranchTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            MultiBranchUiTranslations::definitions(),
            self::errors(),
            self::messages(),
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
            'BRANCH.ERR.active_branch_forbidden' => ['Non hai accesso alla sede selezionata.', 'You have no access to the selected branch.', 'Sie haben keinen Zugriff auf den gewählten Standort.', 'Vous n’avez pas accès au site sélectionné.'],
            'BRANCH.ERR.active_branch_not_found' => ['La sede attiva non esiste o non è attiva.', 'The active branch does not exist or is not active.', 'Der aktive Standort existiert nicht oder ist nicht aktiv.', 'Le site actif n’existe pas ou n’est pas actif.'],
            'BRANCH.ERR.amount_invalid' => ['L’importo imponibile deve essere maggiore di zero.', 'The taxable amount must be greater than zero.', 'Der Nettobetrag muss grösser als null sein.', 'Le montant imposable doit être supérieur à zéro.'],
            'BRANCH.ERR.art36_activity_branch_mismatch' => ['L’attività separata della sequenza deve coincidere con quella della sede (art. 36 DPR 633/72).', 'The separate activity of the sequence must be the one of the branch (Art. 36 DPR 633/72).', 'Die separate Tätigkeit der Sequenz muss der des Standorts entsprechen (Art. 36 DPR 633/72).', 'L’activité séparée de la séquence doit être celle du site (art. 36 DPR 633/72).'],
            'BRANCH.ERR.art36_activity_in_use' => ['L’attività separata è usata da sedi, sequenze, passaggi interni o registri IVA e non può essere eliminata.', 'The separate activity is used by branches, sequences, internal transfers or VAT registers and cannot be deleted.', 'Die separate Tätigkeit wird von Standorten, Sequenzen, internen Übertragungen oder MwSt-Registern verwendet und kann nicht gelöscht werden.', 'L’activité séparée est utilisée par des sites, des séquences, des transferts internes ou des registres TVA et ne peut pas être supprimée.'],
            'BRANCH.ERR.art36_activity_inactive' => ['L’attività separata non è attiva.', 'The separate activity is not active.', 'Die separate Tätigkeit ist nicht aktiv.', 'L’activité séparée n’est pas active.'],
            'BRANCH.ERR.art36_activity_not_found' => ['Attività separata non trovata.', 'Separate activity not found.', 'Separate Tätigkeit nicht gefunden.', 'Activité séparée introuvable.'],
            'BRANCH.ERR.art36_activity_required' => ['La sequenza richiede l’attività separata ex art. 36 DPR 633/72.', 'The sequence requires the separate activity of Art. 36 DPR 633/72.', 'Die Sequenz erfordert die separate Tätigkeit nach Art. 36 DPR 633/72.', 'La séquence requiert l’activité séparée de l’art. 36 DPR 633/72.'],
            'BRANCH.ERR.art36_not_applicable_ch' => ['Le attività separate ex art. 36 DPR 633/72 riguardano solo le società italiane.', 'Separate activities under Art. 36 DPR 633/72 apply to Italian companies only.', 'Separate Tätigkeiten nach Art. 36 DPR 633/72 gelten nur für italienische Gesellschaften.', 'Les activités séparées de l’art. 36 DPR 633/72 ne concernent que les sociétés italiennes.'],
            'BRANCH.ERR.art36_same_activity' => ['Il passaggio interno richiede due attività separate diverse.', 'The internal transfer needs two different separate activities.', 'Die interne Übertragung erfordert zwei verschiedene separate Tätigkeiten.', 'Le transfert interne requiert deux activités séparées différentes.'],
            'BRANCH.ERR.branch_has_documents' => ['La sede ha già emesso documenti o numeri e non può essere eliminata: disattivala.', 'The branch has already issued documents or numbers and cannot be deleted: deactivate it.', 'Der Standort hat bereits Belege oder Nummern ausgestellt und kann nicht gelöscht werden: deaktivieren Sie ihn.', 'Le site a déjà émis des documents ou des numéros et ne peut pas être supprimé: désactivez-le.'],
            'BRANCH.ERR.branch_inactive' => ['La sede non è attiva.', 'The branch is not active.', 'Der Standort ist nicht aktiv.', 'Le site n’est pas actif.'],
            'BRANCH.ERR.branch_not_found' => ['Sede non trovata.', 'Branch not found.', 'Standort nicht gefunden.', 'Site introuvable.'],
            'BRANCH.ERR.branch_required_for_transfer' => ['Indica la sede che emette il passaggio interno: nessuna sede è collegata all’attività di partenza.', 'Name the branch that issues the internal transfer: no branch is linked to the originating activity.', 'Geben Sie den ausstellenden Standort an: Mit der ausgehenden Tätigkeit ist kein Standort verknüpft.', 'Indiquez le site émetteur du transfert interne: aucun site n’est lié à l’activité d’origine.'],
            'BRANCH.ERR.bur_ree_invalid' => ['Il numero BUR / REE dello stabilimento non è valido (8 cifre, con o senza prefisso CH).', 'The BUR / REE establishment number is not valid (8 digits, with or without the CH prefix).', 'Die BUR-/REE-Betriebsnummer ist ungültig (8 Ziffern, mit oder ohne Präfix CH).', 'Le numéro BUR / REE de l’établissement n’est pas valide (8 chiffres, avec ou sans préfixe CH).'],
            'BRANCH.ERR.bur_ree_required' => ['Il numero BUR / REE dello stabilimento è obbligatorio.', 'The BUR / REE establishment number is required.', 'Die BUR-/REE-Betriebsnummer ist erforderlich.', 'Le numéro BUR / REE de l’établissement est obligatoire.'],
            'BRANCH.ERR.canton_invalid' => ['Il cantone non è valido.', 'The canton is not valid.', 'Der Kanton ist ungültig.', 'Le canton n’est pas valide.'],
            'BRANCH.ERR.chronological_order_violated' => ['Data non consentita: l’ultimo documento della sequenza ({last_number}) è del {last_date} e il nuovo non può essere datato {date}.', 'Date not allowed: the last document of the sequence ({last_number}) is dated {last_date} and the new one cannot be dated {date}.', 'Datum nicht zulässig: Der letzte Beleg der Sequenz ({last_number}) trägt das Datum {last_date}, der neue darf nicht auf {date} datiert werden.', 'Date non autorisée: le dernier document de la séquence ({last_number}) est daté du {last_date} et le nouveau ne peut pas être daté du {date}.'],
            'BRANCH.ERR.country_not_italian' => ['L’indirizzo della sede deve essere in Italia.', 'The address of the branch must be in Italy.', 'Die Adresse des Standorts muss in Italien liegen.', 'L’adresse du site doit être en Italie.'],
            'BRANCH.ERR.country_not_swiss' => ['L’indirizzo della sede deve essere in Svizzera o nel Liechtenstein.', 'The address of the branch must be in Switzerland or Liechtenstein.', 'Die Adresse des Standorts muss in der Schweiz oder in Liechtenstein liegen.', 'L’adresse du site doit être en Suisse ou au Liechtenstein.'],
            'BRANCH.ERR.default_branch_ambiguous' => ['Una sola sede può essere quella predefinita dell’utente.', 'Only one branch can be the default branch of the user.', 'Nur ein Standort kann der Standardstandort des Benutzers sein.', 'Un seul site peut être le site par défaut de l’utilisateur.'],
            'BRANCH.ERR.document_date_outside_fiscal_year' => ['La data {date} non appartiene all’anno fiscale {year} della sequenza.', 'The date {date} is not in the fiscal year {year} of the sequence.', 'Das Datum {date} liegt nicht im Geschäftsjahr {year} der Sequenz.', 'La date {date} n’appartient pas à l’exercice {year} de la séquence.'],
            'BRANCH.ERR.document_type_invalid' => ['Il tipo di documento non è valido.', 'The document type is not valid.', 'Der Belegtyp ist ungültig.', 'Le type de document n’est pas valide.'],
            'BRANCH.ERR.exchange_rate_missing' => ['Manca il cambio {from} / {to} alla data {date}.', 'The {from} / {to} exchange rate is missing for {date}.', 'Der Wechselkurs {from} / {to} fehlt für den {date}.', 'Le taux de change {from} / {to} manque pour le {date}.'],
            'BRANCH.ERR.internal_transfer_not_applicable_ch' => ['Le fatture di passaggio interno ex art. 36 non esistono per le società svizzere.', 'Internal transfer invoices under Art. 36 do not exist for Swiss companies.', 'Interne Übertragungsrechnungen nach Art. 36 gibt es für Schweizer Gesellschaften nicht.', 'Les factures de transfert interne de l’art. 36 n’existent pas pour les sociétés suisses.'],
            'BRANCH.ERR.language_invalid' => ['La lingua dei documenti non è valida.', 'The language of the documents is not valid.', 'Die Belegsprache ist ungültig.', 'La langue des documents n’est pas valide.'],
            'BRANCH.ERR.language_not_cantonal' => ['La lingua deve essere una lingua ufficiale del cantone (de, fr o it).', 'The language must be an official language of the canton (de, fr or it).', 'Die Sprache muss eine Amtssprache des Kantons sein (de, fr oder it).', 'La langue doit être une langue officielle du canton (de, fr ou it).'],
            'BRANCH.ERR.no_art36_activities' => ['Nessuna attività separata attiva: configurane almeno una.', 'No active separate activity: configure at least one.', 'Keine aktive separate Tätigkeit: Richten Sie mindestens eine ein.', 'Aucune activité séparée active: configurez-en au moins une.'],
            'BRANCH.ERR.override_duplicate' => ['Lo stesso prodotto compare due volte con la stessa quantità minima.', 'The same product appears twice with the same minimum quantity.', 'Dasselbe Produkt kommt zweimal mit derselben Mindestmenge vor.', 'Le même produit apparaît deux fois avec la même quantité minimale.'],
            'BRANCH.ERR.pattern_activity_missing' => ['Il modello usa {{ActivityCode}} ma la sequenza non ha un’attività separata.', 'The pattern uses {{ActivityCode}} but the sequence has no separate activity.', 'Das Muster verwendet {{ActivityCode}}, die Sequenz hat aber keine separate Tätigkeit.', 'Le modèle utilise {{ActivityCode}} mais la séquence n’a pas d’activité séparée.'],
            'BRANCH.ERR.pattern_token_unknown' => ['Segnaposto non supportati nel modello: {tokens}.', 'Unsupported placeholders in the pattern: {tokens}.', 'Nicht unterstützte Platzhalter im Muster: {tokens}.', 'Espaces réservés non pris en charge dans le modèle: {tokens}.'],
            'BRANCH.ERR.period_invalid' => ['Il periodo non è valido.', 'The period is not valid.', 'Die Periode ist ungültig.', 'La période n’est pas valide.'],
            'BRANCH.ERR.price_list_in_use' => ['Il listino è il listino predefinito di una sede e non può essere eliminato.', 'The price list is the default price list of a branch and cannot be deleted.', 'Die Preisliste ist die Standardpreisliste eines Standorts und kann nicht gelöscht werden.', 'La liste de prix est la liste par défaut d’un site et ne peut pas être supprimée.'],
            'BRANCH.ERR.price_list_not_found' => ['Nessun listino geografico applicabile.', 'No geographic price list applies.', 'Keine geografische Preisliste anwendbar.', 'Aucune liste de prix géographique applicable.'],
            'BRANCH.ERR.price_not_found' => ['Nessun prezzo trovato per il prodotto nei listini applicabili.', 'No price found for the product in the applicable price lists.', 'Kein Preis für das Produkt in den anwendbaren Preislisten gefunden.', 'Aucun prix trouvé pour le produit dans les listes de prix applicables.'],
            'BRANCH.ERR.product_not_found' => ['Prodotto non trovato.', 'Product not found.', 'Produkt nicht gefunden.', 'Produit introuvable.'],
            'BRANCH.ERR.qr_iban_invalid' => ['Il QR-IBAN non è valido (IBAN CH/LI di 21 caratteri con QR-IID da 30000 a 31999).', 'The QR-IBAN is not valid (21 character CH/LI IBAN with a QR-IID from 30000 to 31999).', 'Die QR-IBAN ist ungültig (CH/LI-IBAN mit 21 Zeichen und QR-IID von 30000 bis 31999).', 'Le QR-IBAN n’est pas valide (IBAN CH/LI de 21 caractères avec un QR-IID de 30000 à 31999).'],
            'BRANCH.ERR.quantity_invalid' => ['La quantità deve essere maggiore di zero.', 'The quantity must be greater than zero.', 'Die Menge muss grösser als null sein.', 'La quantité doit être supérieure à zéro.'],
            'BRANCH.ERR.rea_province_invalid' => ['La provincia del REA non è valida.', 'The REA province is not valid.', 'Die REA-Provinz ist ungültig.', 'La province du REA n’est pas valide.'],
            'BRANCH.ERR.rea_province_required' => ['La provincia dell’ufficio REA è obbligatoria.', 'The REA office province is required.', 'Die Provinz des REA-Amts ist erforderlich.', 'La province du bureau REA est obligatoire.'],
            'BRANCH.ERR.rea_unit_invalid' => ['Il numero di unità locale REA non è valido (solo cifre, massimo 8).', 'The REA local unit number is not valid (digits only, up to 8).', 'Die REA-Nummer der Lokaleinheit ist ungültig (nur Ziffern, höchstens 8).', 'Le numéro d’unité locale REA n’est pas valide (chiffres uniquement, 8 au maximum).'],
            'BRANCH.ERR.rea_unit_required' => ['Il numero di unità locale REA è obbligatorio.', 'The REA local unit number is required.', 'Die REA-Nummer der Lokaleinheit ist erforderlich.', 'Le numéro d’unité locale REA est obligatoire.'],
            'BRANCH.ERR.sdi_series_duplicate' => ['La serie SDI è già usata da un’altra sequenza dello stesso tipo e anno: ogni sede e attività ha una serie distinta.', 'The SDI series is already used by another sequence of the same type and year: every branch and activity has its own series.', 'Die SDI-Serie wird bereits von einer anderen Sequenz desselben Typs und Jahres verwendet: Jeder Standort und jede Tätigkeit hat eine eigene Serie.', 'La série SDI est déjà utilisée par une autre séquence du même type et de la même année: chaque site et chaque activité a sa propre série.'],
            'BRANCH.ERR.sdi_series_invalid' => ['La serie SDI può contenere solo lettere, cifre, «/» e «-» (massimo 20 caratteri).', 'The SDI series may only contain letters, digits, “/” and “-” (20 characters at most).', 'Die SDI-Serie darf nur Buchstaben, Ziffern, «/» und «-» enthalten (höchstens 20 Zeichen).', 'La série SDI ne peut contenir que des lettres, chiffres, « / » et « - » (20 caractères au maximum).'],
            'BRANCH.ERR.sdi_series_required' => ['La serie SDI è obbligatoria per questo tipo di documento.', 'The SDI series is required for this document type.', 'Die SDI-Serie ist für diesen Belegtyp erforderlich.', 'La série SDI est obligatoire pour ce type de document.'],
            'BRANCH.ERR.sequence_conflict' => ['La numerazione è stata modificata da un’altra operazione: riprova.', 'The numbering was changed by another operation: try again.', 'Die Nummerierung wurde von einem anderen Vorgang geändert: Versuchen Sie es erneut.', 'La numérotation a été modifiée par une autre opération: réessayez.'],
            'BRANCH.ERR.sequence_duplicate' => ['Esiste già una sequenza con lo stesso modello per questa sede, tipo di documento e anno.', 'A sequence with the same pattern already exists for this branch, document type and year.', 'Für diesen Standort, Belegtyp und dieses Jahr existiert bereits eine Sequenz mit demselben Muster.', 'Une séquence avec le même modèle existe déjà pour ce site, ce type de document et cette année.'],
            'BRANCH.ERR.sequence_in_use' => ['La sequenza ha già emesso numeri: {field} non può essere modificato e la sequenza non può essere eliminata.', 'The sequence has already issued numbers: {field} cannot be changed and the sequence cannot be deleted.', 'Die Sequenz hat bereits Nummern vergeben: {field} kann nicht geändert und die Sequenz nicht gelöscht werden.', 'La séquence a déjà émis des numéros: {field} ne peut pas être modifié et la séquence ne peut pas être supprimée.'],
            'BRANCH.ERR.sequence_not_found' => ['Sequenza non trovata.', 'Sequence not found.', 'Sequenz nicht gefunden.', 'Séquence introuvable.'],
            'BRANCH.ERR.sequence_not_specified' => ['Indica la sequenza oppure la sede e il tipo di documento.', 'Give the sequence or the branch and the document type.', 'Geben Sie die Sequenz oder den Standort und den Belegtyp an.', 'Indiquez la séquence ou le site et le type de document.'],
            'BRANCH.ERR.surcharge_percentage_invalid' => ['La percentuale del supplemento deve essere tra 0 e 100.', 'The surcharge percentage must be between 0 and 100.', 'Der Zuschlagsprozentsatz muss zwischen 0 und 100 liegen.', 'Le pourcentage du supplément doit être compris entre 0 et 100.'],
            'BRANCH.ERR.validity_window_invalid' => ['La data di fine validità precede quella di inizio.', 'The end of validity precedes its start.', 'Das Ende der Gültigkeit liegt vor dem Beginn.', 'La fin de validité précède son début.'],
            'BRANCH.ERR.vat_rate_invalid' => ['L’aliquota IVA deve essere maggiore di zero e al massimo 100.', 'The VAT rate must be greater than zero and at most 100.', 'Der MwSt-Satz muss grösser als null und höchstens 100 sein.', 'Le taux de TVA doit être supérieur à zéro et au maximum de 100.'],
            'BRANCH.ERR.vat_section_missing' => ['Manca il registro IVA (sezionale) per registrare il passaggio interno.', 'The VAT register (sectional) to book the internal transfer is missing.', 'Das MwSt-Register (Sektional) für die Verbuchung der internen Übertragung fehlt.', 'Le registre TVA (sectionnel) pour comptabiliser le transfert interne est manquant.'],
            'BRANCH.ERR.weight_tiers_required' => ['Il supplemento per fascia di peso richiede almeno una fascia.', 'The per weight tier surcharge needs at least one tier.', 'Der Zuschlag pro Gewichtsstufe erfordert mindestens eine Stufe.', 'Le supplément par tranche de poids requiert au moins une tranche.'],
            'BRANCH.ERR.zefix_uid_invalid' => ['L’UID ZEFIX della succursale non è valido (formato CHE-123.456.789).', 'The ZEFIX UID of the branch is not valid (format CHE-123.456.789).', 'Die ZEFIX-UID der Zweigniederlassung ist ungültig (Format CHE-123.456.789).', 'L’UID ZEFIX de la succursale n’est pas valide (format CHE-123.456.789).'],
            'BRANCH.ERR.zefix_uid_required' => ['L’UID ZEFIX della succursale è obbligatorio.', 'The ZEFIX UID of the branch is required.', 'Die ZEFIX-UID der Zweigniederlassung ist erforderlich.', 'L’UID ZEFIX de la succursale est obligatoire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'BRANCH.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'BRANCH.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'BRANCH.MSG.branch_saved' => ['Sede salvata.', 'Branch saved.', 'Standort gespeichert.', 'Site enregistré.'],
            'BRANCH.MSG.branch_deleted' => ['Sede eliminata.', 'Branch deleted.', 'Standort gelöscht.', 'Site supprimé.'],
            'BRANCH.MSG.sequence_saved' => ['Sequenza salvata.', 'Sequence saved.', 'Sequenz gespeichert.', 'Séquence enregistrée.'],
            'BRANCH.MSG.sequence_deleted' => ['Sequenza eliminata.', 'Sequence deleted.', 'Sequenz gelöscht.', 'Séquence supprimée.'],
            'BRANCH.MSG.number_allocated' => ['Numero assegnato.', 'Number allocated.', 'Nummer vergeben.', 'Numéro attribué.'],
            'BRANCH.MSG.price_list_saved' => ['Listino salvato.', 'Price list saved.', 'Preisliste gespeichert.', 'Liste de prix enregistrée.'],
            'BRANCH.MSG.price_list_deleted' => ['Listino eliminato.', 'Price list deleted.', 'Preisliste gelöscht.', 'Liste de prix supprimée.'],
            'BRANCH.MSG.price_resolved' => ['Prezzo calcolato.', 'Price calculated.', 'Preis berechnet.', 'Prix calculé.'],
            'BRANCH.MSG.activity_saved' => ['Attività separata salvata.', 'Separate activity saved.', 'Separate Tätigkeit gespeichert.', 'Activité séparée enregistrée.'],
            'BRANCH.MSG.activity_deleted' => ['Attività separata eliminata.', 'Separate activity deleted.', 'Separate Tätigkeit gelöscht.', 'Activité séparée supprimée.'],
            'BRANCH.MSG.transfer_issued' => ['Fattura di passaggio interno emessa e registrata.', 'Internal transfer invoice issued and booked.', 'Interne Übertragungsrechnung ausgestellt und verbucht.', 'Facture de transfert interne émise et comptabilisée.'],
            'BRANCH.MSG.settlement_calculated' => ['Liquidazione calcolata.', 'Settlement calculated.', 'Abrechnung berechnet.', 'Décompte calculé.'],
            'BRANCH.MSG.assignments_saved' => ['Assegnazioni alle sedi salvate.', 'Branch assignments saved.', 'Standortzuweisungen gespeichert.', 'Affectations aux sites enregistrées.'],
        ];
    }
}
