<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the smartphone, PC and electronics repair module (Mod 396, Issue #642): menus, page titles, the express intake with the IMEI
 * check, the part quality tiers, the 3x3 pattern lock, the signature pad and the GDPR / nLPD auto-wipe notices, the 20 point checklist, the
 * technician board, the parts and RMA views, the B2B partner shops, loaners, unclaimed devices and buyback, the public tracking page with the
 * 1-click quote approval, enumerations (statuses, tiers, damage, channels) and the codes the API reports (erepair.error.<code>). Each entry is
 * [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Placeholders are {name}.
 * Legal acronyms and brand names (GDPR, nLPD, IMEI, TAC, OEM, OLED, RAEE, WEEE, FaceID, TouchID, WhatsApp, iCloud) stay untranslated.
 */
final class ElectronicsRepairFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::statuses(),
            self::enumerations(),
            self::checks(),
            self::errors(),
            self::fields(),
            self::columns(),
            self::actions(),
            self::sections(),
            self::labels(),
            self::messages(),
            self::public(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.EREPAIR' => ['Riparazioni elettronica (Mod 396)', 'Electronics repair (Mod 396)', 'Elektronikreparatur (Mod 396)', 'Réparation électronique (Mod 396)'],
            'NAV.EREPAIR_INTAKE' => ['Accettazione express', 'Express intake', 'Express-Annahme', 'Réception express'],
            'NAV.EREPAIR_BOARD' => ['Banco di lavoro', 'Workshop board', 'Werkstatt-Board', 'Établi'],
            'NAV.EREPAIR_PARTS' => ['Ricambi e RMA', 'Spare parts and RMA', 'Ersatzteile und RMA', 'Pièces et RMA'],
            'NAV.EREPAIR_NETWORK' => ['Partner, prestiti e ritiri', 'Partners, loaners and pickups', 'Partner, Leihgeräte und Abholungen', 'Partenaires, prêts et retraits'],
            'PAGE_TITLE.EREPAIR_INTAKE' => ['Accettazione express di un dispositivo', 'Express device intake', 'Express-Annahme eines Geräts', 'Réception express d\'un appareil'],
            'PAGE_TITLE.EREPAIR_BOARD' => ['Banco di lavoro dei tecnici', 'Technician workshop board', 'Werkstatt-Board der Techniker', 'Établi des techniciens'],
            'PAGE_TITLE.EREPAIR_PARTS' => ['Ricambi per qualità e RMA fornitori', 'Spare parts by quality and supplier RMA', 'Ersatzteile nach Qualität und Lieferanten-RMA', 'Pièces par qualité et RMA fournisseurs'],
            'PAGE_TITLE.EREPAIR_NETWORK' => ['Laboratori partner, dispositivi sostitutivi, ritiri e acquisti', 'Partner shops, loaners, unclaimed devices and buyback', 'Partnerwerkstätten, Leihgeräte, Abholungen und Ankauf', 'Ateliers partenaires, appareils de courtoisie, retraits et rachat'],
            'PAGE_TITLE.EREPAIR_TRACKING' => ['Stato della tua riparazione', 'Your repair status', 'Status Ihrer Reparatur', 'État de votre réparation'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function statuses(): array
    {
        return [
            'erepair.status.intake' => ['Accettazione', 'Intake', 'Annahme', 'Réception'],
            'erepair.status.waiting_parts' => ['In attesa ricambi', 'Waiting for parts', 'Wartet auf Teile', 'En attente de pièces'],
            'erepair.status.in_progress' => ['In riparazione', 'In repair', 'In Reparatur', 'En réparation'],
            'erepair.status.in_microsoldering' => ['Microsaldatura', 'Microsoldering', 'Mikrolöten', 'Microsoudure'],
            'erepair.status.waiting_quote_approval' => ['In attesa del cliente', 'Waiting for the customer', 'Wartet auf den Kunden', 'En attente du client'],
            'erepair.status.ready_for_pickup' => ['Pronto per il ritiro', 'Ready for pickup', 'Abholbereit', 'Prêt au retrait'],
            'erepair.status.delivered' => ['Consegnato', 'Delivered', 'Übergeben', 'Remis'],
            'erepair.status.abandoned' => ['Non ritirato', 'Abandoned', 'Nicht abgeholt', 'Abandonné'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'erepair.tier.OEM_ServicePack' => ['OEM Service Pack', 'OEM Service Pack', 'OEM Service Pack', 'OEM Service Pack'],
            'erepair.tier.PulledOriginal' => ['Originale recuperato', 'Pulled original', 'Original aus Spender', 'Original récupéré'],
            'erepair.tier.Refurbished' => ['Ricondizionato', 'Refurbished', 'Aufbereitet', 'Reconditionné'],
            'erepair.tier.SoftOLED' => ['Soft OLED', 'Soft OLED', 'Soft OLED', 'Soft OLED'],
            'erepair.tier.InCell_Aftermarket' => ['In-Cell aftermarket', 'In-Cell aftermarket', 'In-Cell Aftermarket', 'In-Cell aftermarket'],
            'erepair.fmi.ON' => ['Attivo', 'On', 'Aktiv', 'Activé'],
            'erepair.fmi.OFF' => ['Disattivato', 'Off', 'Deaktiviert', 'Désactivé'],
            'erepair.fmi.UNKNOWN' => ['Sconosciuto', 'Unknown', 'Unbekannt', 'Inconnu'],
            'erepair.fmi.NOT_APPLICABLE' => ['Non applicabile', 'Not applicable', 'Nicht zutreffend', 'Non applicable'],
            'erepair.damage.SCREEN' => ['Schermo', 'Screen', 'Display', 'Écran'],
            'erepair.damage.BATTERY' => ['Batteria', 'Battery', 'Akku', 'Batterie'],
            'erepair.damage.CHARGING_PORT' => ['Porta di ricarica', 'Charging port', 'Ladebuchse', 'Port de charge'],
            'erepair.damage.LIQUID' => ['Danno da liquidi', 'Liquid damage', 'Flüssigkeitsschaden', 'Dégât des liquides'],
            'erepair.damage.BOARD' => ['Scheda madre', 'Motherboard', 'Hauptplatine', 'Carte mère'],
            'erepair.damage.CAMERA' => ['Fotocamera', 'Camera', 'Kamera', 'Appareil photo'],
            'erepair.damage.SOFTWARE' => ['Software', 'Software', 'Software', 'Logiciel'],
            'erepair.damage.OTHER' => ['Altro', 'Other', 'Sonstiges', 'Autre'],
            'erepair.deviceType.SMARTPHONE' => ['Smartphone', 'Smartphone', 'Smartphone', 'Smartphone'],
            'erepair.deviceType.TABLET' => ['Tablet', 'Tablet', 'Tablet', 'Tablette'],
            'erepair.deviceType.LAPTOP' => ['Portatile', 'Laptop', 'Laptop', 'Ordinateur portable'],
            'erepair.deviceType.DESKTOP' => ['PC fisso', 'Desktop PC', 'Desktop-PC', 'PC fixe'],
            'erepair.deviceType.CONSOLE' => ['Console', 'Console', 'Konsole', 'Console'],
            'erepair.deviceType.OTHER' => ['Altro', 'Other', 'Sonstiges', 'Autre'],
            'erepair.condition.NEW' => ['Nuovo', 'New', 'Neu', 'Neuf'],
            'erepair.condition.GOOD' => ['Buono', 'Good', 'Gut', 'Bon'],
            'erepair.condition.FAIR' => ['Discreto', 'Fair', 'Befriedigend', 'Passable'],
            'erepair.condition.BROKEN' => ['Guasto', 'Broken', 'Defekt', 'Défectueux'],
            'erepair.channel.sms' => ['SMS', 'SMS', 'SMS', 'SMS'],
            'erepair.channel.whatsapp' => ['WhatsApp', 'WhatsApp', 'WhatsApp', 'WhatsApp'],
            'erepair.channel.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'erepair.rma.OPEN' => ['Aperta', 'Open', 'Offen', 'Ouvert'],
            'erepair.rma.SHIPPED' => ['Spedita al fornitore', 'Shipped to supplier', 'An Lieferanten versandt', 'Expédié au fournisseur'],
            'erepair.rma.CREDITED' => ['Accreditata', 'Credited', 'Gutgeschrieben', 'Crédité'],
            'erepair.rma.REJECTED' => ['Respinta', 'Rejected', 'Abgelehnt', 'Refusé'],
            'erepair.dealerService.CPU_REBALLING' => ['Reballing CPU', 'CPU reballing', 'CPU-Reballing', 'Reballing CPU'],
            'erepair.dealerService.TRISTAR_HYDRA_IC' => ['IC Tristar / Hydra', 'Tristar / Hydra IC', 'Tristar-/Hydra-IC', 'CI Tristar / Hydra'],
            'erepair.dealerService.NAND_DATA_RECOVERY' => ['Recupero dati NAND', 'NAND data recovery', 'NAND-Datenrettung', 'Récupération de données NAND'],
            'erepair.dealerService.BGA_MICROSOLDERING' => ['Microsaldatura BGA', 'BGA microsoldering', 'BGA-Mikrolöten', 'Microsoudure BGA'],
            'erepair.dealerService.OTHER' => ['Altro livello 3', 'Other level 3 repair', 'Andere Level-3-Reparatur', 'Autre réparation niveau 3'],
            'erepair.dealerStatus.SUBMITTED' => ['Inviato', 'Submitted', 'Eingereicht', 'Soumis'],
            'erepair.dealerStatus.IN_PROGRESS' => ['In lavorazione', 'In progress', 'In Arbeit', 'En cours'],
            'erepair.dealerStatus.COMPLETED' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'erepair.dealerStatus.BILLED' => ['Fatturato', 'Billed', 'Abgerechnet', 'Facturé'],
            'erepair.priceTier.STANDARD' => ['Standard', 'Standard', 'Standard', 'Standard'],
            'erepair.priceTier.SILVER' => ['Argento', 'Silver', 'Silber', 'Argent'],
            'erepair.priceTier.GOLD' => ['Oro', 'Gold', 'Gold', 'Or'],
            'erepair.purpose.REFURBISH' => ['Ricondizionamento', 'Refurbishing', 'Aufbereitung', 'Reconditionnement'],
            'erepair.purpose.PARTS_HARVEST' => ['Recupero ricambi', 'Spare parts harvesting', 'Teilegewinnung', 'Récupération de pièces'],
            'erepair.quoteStatus.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'erepair.quoteStatus.approved' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'erepair.quoteStatus.rejected' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],
            'erepair.wipeEvent.WIPED' => ['Cancellate', 'Wiped', 'Gelöscht', 'Effacés'],
            'erepair.wipeEvent.VIEWED' => ['Consultate', 'Viewed', 'Eingesehen', 'Consultés'],
            'erepair.wipeTrigger.DELIVERY' => ['Consegna', 'Handover', 'Übergabe', 'Remise'],
            'erepair.wipeTrigger.INVOICE' => ['Emissione fattura', 'Invoice issued', 'Rechnungsstellung', 'Émission de la facture'],
            'erepair.wipeTrigger.MANUAL' => ['Chiusura del ticket', 'Ticket closure', 'Auftragsabschluss', 'Clôture du ticket'],
            'erepair.wipeTrigger.TECHNICIAN' => ['Tecnico', 'Technician', 'Techniker', 'Technicien'],
            'erepair.flag.LIQUID' => ['Liquidi', 'Liquid', 'Flüssigkeit', 'Liquide'],
            'erepair.flag.UNTESTED' => ['Non testato', 'Untested', 'Ungetestet', 'Non testé'],
            'erepair.flag.FMI_ON' => ['iCloud attivo', 'iCloud on', 'iCloud aktiv', 'iCloud activé'],
            'erepair.result.ok' => ['OK', 'OK', 'OK', 'OK'],
            'erepair.result.fail' => ['Guasto', 'Fail', 'Defekt', 'Défaut'],
            'erepair.result.na' => ['N/D', 'N/A', 'N/A', 'N/D'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function checks(): array
    {
        return [
            'erepair.check.biometric' => ['FaceID / TouchID', 'FaceID / TouchID', 'FaceID / TouchID', 'FaceID / TouchID'],
            'erepair.check.front_camera' => ['Fotocamera frontale', 'Front camera', 'Frontkamera', 'Caméra frontale'],
            'erepair.check.rear_camera_main' => ['Fotocamera posteriore 1x', 'Rear camera 1x', 'Rückkamera 1x', 'Caméra arrière 1x'],
            'erepair.check.rear_camera_secondary' => ['Fotocamere posteriori 0,5x / 3x', 'Rear cameras 0.5x / 3x', 'Rückkameras 0,5x / 3x', 'Caméras arrière 0,5x / 3x'],
            'erepair.check.earpiece' => ['Auricolare', 'Earpiece', 'Hörmuschel', 'Écouteur'],
            'erepair.check.loudspeaker' => ['Altoparlante', 'Loudspeaker', 'Lautsprecher', 'Haut-parleur'],
            'erepair.check.microphones' => ['Microfoni', 'Microphones', 'Mikrofone', 'Microphones'],
            'erepair.check.charging_port' => ['Porta di ricarica USB-C / Lightning', 'Charging port USB-C / Lightning', 'Ladebuchse USB-C / Lightning', 'Port de charge USB-C / Lightning'],
            'erepair.check.wireless_charging' => ['Ricarica wireless', 'Wireless charging', 'Kabelloses Laden', 'Charge sans fil'],
            'erepair.check.wifi' => ['Wi-Fi', 'Wi-Fi', 'WLAN', 'Wi-Fi'],
            'erepair.check.bluetooth' => ['Bluetooth', 'Bluetooth', 'Bluetooth', 'Bluetooth'],
            'erepair.check.cellular_sim' => ['Rete cellulare / SIM', 'Cellular / SIM', 'Mobilfunk / SIM', 'Réseau mobile / SIM'],
            'erepair.check.proximity_sensor' => ['Sensore di prossimità', 'Proximity sensor', 'Näherungssensor', 'Capteur de proximité'],
            'erepair.check.lidar_gyroscope' => ['LiDAR / giroscopio', 'LiDAR / gyroscope', 'LiDAR / Gyroskop', 'LiDAR / gyroscope'],
            'erepair.check.true_tone' => ['True Tone', 'True Tone', 'True Tone', 'True Tone'],
            'erepair.check.battery_health' => ['Salute della batteria', 'Battery health', 'Akkuzustand', 'Santé de la batterie'],
            'erepair.check.buttons' => ['Tasti volume / accensione', 'Volume / power buttons', 'Lautstärke- / Ein-Aus-Tasten', 'Boutons volume / marche'],
            'erepair.check.haptic' => ['Vibrazione / aptico', 'Haptic / vibration', 'Haptik / Vibration', 'Haptique / vibration'],
            'erepair.check.touchscreen' => ['Digitizer touchscreen', 'Touchscreen digitizer', 'Touchscreen-Digitizer', 'Numériseur tactile'],
            'erepair.check.liquid_contact_indicator' => ['Indicatore contatto liquidi (LCI)', 'Liquid contact indicator (LCI)', 'Flüssigkeitskontaktindikator (LCI)', 'Indicateur de contact avec liquide (LCI)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'erepair.error.unknown' => ['Si è verificato un errore.', 'Something went wrong.', 'Es ist ein Fehler aufgetreten.', 'Une erreur s\'est produite.'],
            'erepair.error.invalid_imei' => ['L\'IMEI non è valido (controllo Luhn fallito).', 'The IMEI is not valid (Luhn check failed).', 'Die IMEI ist ungültig (Luhn-Prüfung fehlgeschlagen).', 'L\'IMEI n\'est pas valide (contrôle de Luhn échoué).'],
            'erepair.error.liquid_waiver_required' => ['Un danno da liquidi richiede la presa d\'atto di esclusione dalla garanzia.', 'Liquid damage requires the no-warranty acknowledgement.', 'Flüssigkeitsschäden erfordern die Bestätigung des Garantieausschlusses.', 'Un dégât des liquides exige la reconnaissance d\'exclusion de garantie.'],
            'erepair.error.signature_required' => ['La firma del cliente è obbligatoria.', 'The customer signature is required.', 'Die Unterschrift des Kunden ist erforderlich.', 'La signature du client est obligatoire.'],
            'erepair.error.invalid_pattern' => ['La sequenza di sblocco non è valida: servono almeno 4 punti distinti.', 'The unlock pattern is not valid: it needs at least 4 distinct dots.', 'Das Entsperrmuster ist ungültig: mindestens 4 verschiedene Punkte.', 'Le schéma de déverrouillage n\'est pas valide : au moins 4 points distincts.'],
            'erepair.error.intake_checklist_incomplete' => ['Mancano {missing} prove nella checklist di accettazione.', 'The intake checklist misses {missing} tests.', 'In der Annahme-Checkliste fehlen {missing} Tests.', 'Il manque {missing} tests dans la checklist de réception.'],
            'erepair.error.esd_tray_in_use' => ['Il vassoio ESD {tray} è già in uso.', 'ESD tray {tray} is already in use.', 'Die ESD-Schale {tray} ist bereits belegt.', 'Le bac ESD {tray} est déjà utilisé.'],
            'erepair.error.no_free_tray' => ['Nessun vassoio ESD libero.', 'No free ESD tray.', 'Keine freie ESD-Schale.', 'Aucun bac ESD libre.'],
            'erepair.error.loaner_unavailable' => ['Il dispositivo sostitutivo non è disponibile.', 'The loaner device is not available.', 'Das Leihgerät ist nicht verfügbar.', 'L\'appareil de courtoisie n\'est pas disponible.'],
            'erepair.error.ticket_not_found' => ['Ticket non trovato.', 'Ticket not found.', 'Auftrag nicht gefunden.', 'Ticket introuvable.'],
            'erepair.error.ticket_not_on_bench' => ['Il ticket è {status} e non è più in lavorazione.', 'The ticket is {status} and no longer on the bench.', 'Der Auftrag ist {status} und nicht mehr in Arbeit.', 'Le ticket est {status} et n\'est plus à l\'établi.'],
            'erepair.error.quote_already_pending' => ['Esiste già un preventivo in attesa di risposta.', 'A quote is already waiting for an answer.', 'Ein Angebot wartet bereits auf Antwort.', 'Un devis attend déjà une réponse.'],
            'erepair.error.quote_not_found' => ['Preventivo non trovato.', 'Quote not found.', 'Angebot nicht gefunden.', 'Devis introuvable.'],
            'erepair.error.quote_already_answered' => ['Hai già risposto a questo preventivo.', 'This quote was already answered.', 'Dieses Angebot wurde bereits beantwortet.', 'Ce devis a déjà reçu une réponse.'],
            'erepair.error.quote_expired' => ['Il link di approvazione è scaduto: contatta il negozio.', 'The approval link expired: please contact the shop.', 'Der Genehmigungslink ist abgelaufen: bitte die Werkstatt kontaktieren.', 'Le lien d\'approbation a expiré : veuillez contacter l\'atelier.'],
            'erepair.error.ticket_not_in_repair' => ['Il ticket è {status}: la riparazione non è in corso.', 'The ticket is {status}: no repair is under way.', 'Der Auftrag ist {status}: es läuft keine Reparatur.', 'Le ticket est {status} : aucune réparation en cours.'],
            'erepair.error.checklist_incomplete' => ['Mancano {missing} prove nella checklist finale: completarla o chiedere la deroga a un responsabile.', 'The exit checklist misses {missing} tests: complete it or ask a manager to override.', 'In der Abschluss-Checkliste fehlen {missing} Tests: vervollständigen oder Freigabe der Leitung einholen.', 'Il manque {missing} tests dans la checklist de sortie : la compléter ou demander une dérogation.'],
            'erepair.error.insufficient_stock' => ['Giacenza insufficiente per {sku} (disponibili {available}).', 'Not enough stock for {sku} ({available} available).', 'Nicht genügend Bestand für {sku} ({available} verfügbar).', 'Stock insuffisant pour {sku} ({available} disponibles).'],
            'erepair.error.ticket_not_ready' => ['Il ticket è {status}: non è pronto per la consegna.', 'The ticket is {status}: it is not ready for handover.', 'Der Auftrag ist {status}: er ist nicht abholbereit.', 'Le ticket est {status} : il n\'est pas prêt pour la remise.'],
            'erepair.error.status_change_refused' => ['Passaggio da {from} a {to} non consentito.', 'Moving from {from} to {to} is not allowed.', 'Der Wechsel von {from} zu {to} ist nicht erlaubt.', 'Le passage de {from} à {to} n\'est pas autorisé.'],
            'erepair.error.ticket_closed' => ['Il ticket è chiuso.', 'The ticket is closed.', 'Der Auftrag ist abgeschlossen.', 'Le ticket est clôturé.'],
            'erepair.error.ticket_has_loaner' => ['Il ticket ha già un dispositivo sostitutivo.', 'The ticket already has a loaner device.', 'Der Auftrag hat bereits ein Leihgerät.', 'Le ticket a déjà un appareil de courtoisie.'],
            'erepair.error.credentials_wiped' => ['Le credenziali sono già state cancellate.', 'The credentials were already wiped.', 'Die Zugangsdaten wurden bereits gelöscht.', 'Les identifiants ont déjà été effacés.'],
            'erepair.error.variant_not_found' => ['Ricambio non trovato.', 'Spare part not found.', 'Ersatzteil nicht gefunden.', 'Pièce détachée introuvable.'],
            'erepair.error.stock_below_zero' => ['La giacenza non può scendere sotto zero (disponibili {available}).', 'The stock cannot drop below zero ({available} available).', 'Der Bestand darf nicht unter null fallen ({available} verfügbar).', 'Le stock ne peut pas passer sous zéro ({available} disponibles).'],
            'erepair.error.part_not_found' => ['Nessun ricambio per questo codice a barre.', 'No spare part found for this barcode.', 'Kein Ersatzteil zu diesem Barcode gefunden.', 'Aucune pièce trouvée pour ce code-barres.'],
            'erepair.error.part_deducted' => ['Il ricambio è già stato scaricato dal magazzino.', 'The part was already deducted from stock.', 'Das Teil wurde bereits vom Bestand abgebucht.', 'La pièce a déjà été déduite du stock.'],
            'erepair.error.rma_exists' => ['Esiste già una pratica RMA per questo ricambio.', 'An RMA claim already exists for this part.', 'Für dieses Teil existiert bereits ein RMA-Vorgang.', 'Un dossier RMA existe déjà pour cette pièce.'],
            'erepair.error.rma_not_found' => ['Pratica RMA non trovata.', 'RMA claim not found.', 'RMA-Vorgang nicht gefunden.', 'Dossier RMA introuvable.'],
            'erepair.error.rma_closed' => ['La pratica RMA è già chiusa.', 'The RMA claim is already closed.', 'Der RMA-Vorgang ist bereits abgeschlossen.', 'Le dossier RMA est déjà clôturé.'],
            'erepair.error.loaner_on_loan' => ['Il dispositivo sostitutivo è in prestito: non può essere eliminato.', 'The loaner device is on loan and cannot be deleted.', 'Das Leihgerät ist verliehen und kann nicht gelöscht werden.', 'L\'appareil de courtoisie est prêté et ne peut pas être supprimé.'],
            'erepair.error.dealer_has_open_orders' => ['Il laboratorio ha ordini non ancora fatturati.', 'The partner shop has orders that are not billed yet.', 'Die Partnerwerkstatt hat noch nicht abgerechnete Aufträge.', 'L\'atelier a des commandes non encore facturées.'],
            'erepair.error.dealer_inactive' => ['Il laboratorio partner è disattivato.', 'The partner shop is inactive.', 'Die Partnerwerkstatt ist deaktiviert.', 'L\'atelier partenaire est désactivé.'],
            'erepair.error.order_not_found' => ['Ordine non trovato.', 'Order not found.', 'Auftrag nicht gefunden.', 'Commande introuvable.'],
            'erepair.error.order_billed' => ['L\'ordine è già stato fatturato.', 'The order is already billed.', 'Der Auftrag ist bereits abgerechnet.', 'La commande est déjà facturée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'erepair.field.imei' => ['IMEI / numero di serie', 'IMEI / serial number', 'IMEI / Seriennummer', 'IMEI / numéro de série'],
            'erepair.field.imeiPlaceholder' => ['Scansiona il codice a barre o digita l\'IMEI', 'Scan the barcode or type the IMEI', 'Barcode scannen oder IMEI eingeben', 'Scannez le code-barres ou saisissez l\'IMEI'],
            'erepair.field.deviceStatus' => ['Controllo dispositivo', 'Device check', 'Gerätekontrolle', 'Contrôle de l\'appareil'],
            'erepair.field.deviceType' => ['Tipo di dispositivo', 'Device type', 'Gerätetyp', 'Type d\'appareil'],
            'erepair.field.brand' => ['Marca', 'Brand', 'Marke', 'Marque'],
            'erepair.field.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'erepair.field.fmi' => ['Blocco Find My / iCloud', 'Find My / iCloud lock', 'Find My- / iCloud-Sperre', 'Verrouillage Find My / iCloud'],
            'erepair.field.damage' => ['Tipo di guasto', 'Fault type', 'Schadensart', 'Type de panne'],
            'erepair.field.problem' => ['Descrizione del problema', 'Problem description', 'Problembeschreibung', 'Description du problème'],
            'erepair.field.customerName' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'erepair.field.phone' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'erepair.field.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'erepair.field.channel' => ['Canale di avviso', 'Notification channel', 'Benachrichtigungskanal', 'Canal de notification'],
            'erepair.field.quoted' => ['Preventivo', 'Quote', 'Angebot', 'Devis'],
            'erepair.field.express' => ['Riparazione express', 'Express repair', 'Express-Reparatur', 'Réparation express'],
            'erepair.field.loaner' => ['Dispositivo sostitutivo', 'Loaner device', 'Leihgerät', 'Appareil de courtoisie'],
            'erepair.field.passcode' => ['PIN o password di sblocco', 'Unlock PIN or password', 'Entsperr-PIN oder Passwort', 'Code PIN ou mot de passe de déverrouillage'],
            'erepair.field.barcode' => ['Codice a barre del ricambio', 'Spare part barcode', 'Barcode des Ersatzteils', 'Code-barres de la pièce'],
            'erepair.field.serialBatch' => ['Seriale / lotto', 'Serial / batch', 'Serien- / Chargennummer', 'Série / lot'],
            'erepair.field.totalDue' => ['Totale dovuto', 'Total due', 'Offener Betrag', 'Total dû'],
            'erepair.field.batteryHealth' => ['Salute batteria (%)', 'Battery health (%)', 'Akkuzustand (%)', 'Santé de la batterie (%)'],
            'erepair.field.overrideReason' => ['Motivo della deroga (responsabile)', 'Override reason (manager)', 'Grund der Freigabe (Leitung)', 'Motif de la dérogation (responsable)'],
            'erepair.field.photo' => ['Foto al microscopio', 'Microscope photo', 'Mikroskopfoto', 'Photo au microscope'],
            'erepair.field.finding' => ['Anomalia riscontrata', 'Finding', 'Befund', 'Constat'],
            'erepair.field.extraCost' => ['Costo aggiuntivo', 'Extra cost', 'Mehrkosten', 'Coût supplémentaire'],
            'erepair.field.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'erepair.field.reorderLevel' => ['Scorta minima', 'Reorder level', 'Mindestbestand', 'Stock minimal'],
            'erepair.field.vat' => ['P. IVA / UID', 'VAT / UID number', 'MWST- / UID-Nummer', 'N° TVA / IDE'],
            'erepair.field.taxCode' => ['Codice fiscale', 'Tax code', 'Steuernummer', 'Code fiscal'],
            'erepair.field.idDocument' => ['Documento d\'identità', 'ID document', 'Ausweisdokument', 'Pièce d\'identité'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'erepair.column.sku' => ['Codice', 'SKU', 'Artikelnummer', 'Référence'],
            'erepair.column.part' => ['Ricambio', 'Part', 'Teil', 'Pièce'],
            'erepair.column.tier' => ['Qualità', 'Quality', 'Qualität', 'Qualité'],
            'erepair.column.bin' => ['Cassetto', 'Drawer', 'Schublade', 'Tiroir'],
            'erepair.column.stock' => ['Giacenza', 'Stock', 'Bestand', 'Stock'],
            'erepair.column.retail' => ['Prezzo al pubblico', 'Retail price', 'Verkaufspreis', 'Prix public'],
            'erepair.column.b2b' => ['Prezzo B2B', 'B2B price', 'B2B-Preis', 'Prix B2B'],
            'erepair.column.warranty' => ['Garanzia fornitore', 'Supplier warranty', 'Lieferantengarantie', 'Garantie fournisseur'],
            'erepair.column.serialBatch' => ['Seriale / lotto', 'Serial / batch', 'Serien- / Chargennummer', 'Série / lot'],
            'erepair.column.quantity' => ['Q.tà', 'Qty', 'Menge', 'Qté'],
            'erepair.column.total' => ['Totale', 'Total', 'Summe', 'Total'],
            'erepair.column.rma' => ['RMA', 'RMA', 'RMA', 'RMA'],
            'erepair.column.ticket' => ['Ticket', 'Ticket', 'Auftrag', 'Ticket'],
            'erepair.column.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'erepair.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'erepair.column.tracking' => ['Tracking', 'Tracking', 'Sendungsverfolgung', 'Suivi'],
            'erepair.column.creditNote' => ['Nota di credito', 'Credit note', 'Gutschrift', 'Avoir'],
            'erepair.column.dealer' => ['Laboratorio partner', 'Partner shop', 'Partnerwerkstatt', 'Atelier partenaire'],
            'erepair.column.priceTier' => ['Listino', 'Price tier', 'Preisstufe', 'Niveau tarifaire'],
            'erepair.column.discount' => ['Sconto', 'Discount', 'Rabatt', 'Remise'],
            'erepair.column.orders' => ['Ordini', 'Orders', 'Aufträge', 'Commandes'],
            'erepair.column.order' => ['Ordine', 'Order', 'Auftrag', 'Commande'],
            'erepair.column.service' => ['Servizio', 'Service', 'Leistung', 'Service'],
            'erepair.column.device' => ['Dispositivo', 'Device', 'Gerät', 'Appareil'],
            'erepair.column.price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'erepair.column.condition' => ['Condizione', 'Condition', 'Zustand', 'État'],
            'erepair.column.deposit' => ['Cauzione', 'Deposit', 'Kaution', 'Caution'],
            'erepair.column.daysWaiting' => ['Giorni in attesa', 'Days waiting', 'Wartetage', 'Jours d\'attente'],
            'erepair.column.reminders' => ['Solleciti', 'Reminders', 'Erinnerungen', 'Rappels'],
            'erepair.column.balance' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'erepair.column.deed' => ['Atto', 'Deed', 'Vertrag', 'Acte'],
            'erepair.column.seller' => ['Venditore', 'Seller', 'Verkäufer', 'Vendeur'],
            'erepair.column.purpose' => ['Destinazione', 'Purpose', 'Verwendung', 'Destination'],
            'erepair.column.date' => ['Data', 'Date', 'Datum', 'Date'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'erepair.action.submitIntake' => ['Apri il ticket', 'Open the ticket', 'Auftrag eröffnen', 'Ouvrir le ticket'],
            'erepair.action.newIntake' => ['Nuova accettazione', 'New intake', 'Neue Annahme', 'Nouvelle réception'],
            'erepair.action.printBoth' => ['Stampa etichette', 'Print labels', 'Etiketten drucken', 'Imprimer les étiquettes'],
            'erepair.action.printEsd' => ['Stampa etichetta vassoio ESD', 'Print ESD tray label', 'ESD-Schalenetikett drucken', 'Imprimer l\'étiquette du bac ESD'],
            'erepair.action.printReceipt' => ['Stampa ricevuta con QR', 'Print receipt with QR', 'Beleg mit QR drucken', 'Imprimer le reçu avec QR'],
            'erepair.action.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'erepair.action.move' => ['Sposta in…', 'Move to…', 'Verschieben nach…', 'Déplacer vers…'],
            'erepair.action.fitPart' => ['Monta il ricambio', 'Fit the part', 'Teil verbauen', 'Poser la pièce'],
            'erepair.action.flagDefective' => ['Difettoso (RMA)', 'Defective (RMA)', 'Defekt (RMA)', 'Défectueux (RMA)'],
            'erepair.action.assignLoaner' => ['Presta dispositivo', 'Lend device', 'Gerät verleihen', 'Prêter l\'appareil'],
            'erepair.action.returnLoaner' => ['Dispositivo rientrato', 'Device returned', 'Gerät zurück', 'Appareil rendu'],
            'erepair.action.sendQuote' => ['Invia preventivo al cliente', 'Send quote to the customer', 'Angebot an den Kunden senden', 'Envoyer le devis au client'],
            'erepair.action.reveal' => ['Mostra credenziali (registrato)', 'Show credentials (logged)', 'Zugangsdaten anzeigen (protokolliert)', 'Afficher les identifiants (journalisé)'],
            'erepair.action.complete' => ['Chiudi la riparazione e avvisa il cliente', 'Complete the repair and notify the customer', 'Reparatur abschliessen und Kunden benachrichtigen', 'Terminer la réparation et prévenir le client'],
            'erepair.action.deliver' => ['Consegna e cancella le credenziali', 'Hand over and wipe the credentials', 'Übergeben und Zugangsdaten löschen', 'Remettre et effacer les identifiants'],
            'erepair.action.newPart' => ['Nuovo ricambio', 'New part', 'Neues Teil', 'Nouvelle pièce'],
            'erepair.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'erepair.action.receiveStock' => ['Carico giacenza', 'Receive stock', 'Bestand einbuchen', 'Entrée de stock'],
            'erepair.action.markShipped' => ['Segna spedita', 'Mark shipped', 'Als versandt markieren', 'Marquer expédié'],
            'erepair.action.markCredited' => ['Segna accreditata', 'Mark credited', 'Als gutgeschrieben markieren', 'Marquer crédité'],
            'erepair.action.markRejected' => ['Segna respinta', 'Mark rejected', 'Als abgelehnt markieren', 'Marquer refusé'],
            'erepair.action.newDealer' => ['Nuovo laboratorio partner', 'New partner shop', 'Neue Partnerwerkstatt', 'Nouvel atelier partenaire'],
            'erepair.action.newOrder' => ['Nuovo ordine livello 3', 'New level 3 order', 'Neuer Level-3-Auftrag', 'Nouvelle commande niveau 3'],
            'erepair.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'erepair.action.closeBilling' => ['Chiudi fatturazione del mese', 'Close the month billing', 'Monatsabrechnung abschliessen', 'Clôturer la facturation du mois'],
            'erepair.action.newLoaner' => ['Nuovo dispositivo sostitutivo', 'New loaner device', 'Neues Leihgerät', 'Nouvel appareil de courtoisie'],
            'erepair.action.runReminders' => ['Invia i solleciti dovuti', 'Send the due reminders', 'Fällige Erinnerungen senden', 'Envoyer les rappels dus'],
            'erepair.action.abandon' => ['Smaltisci (RAEE) e recupera spese', 'Dispose (WEEE) and recover costs', 'Entsorgen (Elektroschrott) und Kosten einfordern', 'Éliminer (DEEE) et récupérer les frais'],
            'erepair.action.newBuyback' => ['Nuovo acquisto usato', 'New used-device purchase', 'Neuer Gebrauchtgeräte-Ankauf', 'Nouvel achat d\'occasion'],
            'erepair.action.deed' => ['Atto di acquisto (PDF)', 'Purchase deed (PDF)', 'Ankaufsvertrag (PDF)', 'Acte d\'achat (PDF)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sections(): array
    {
        return [
            'erepair.section.intakeSubtitle' => ['Accettazione in 45 secondi: scansiona l\'IMEI, scegli la qualità del ricambio, registra lo sblocco, la checklist e la firma.', 'A 45 second intake: scan the IMEI, pick the part quality, record the unlock, the checklist and the signature.', 'Annahme in 45 Sekunden: IMEI scannen, Teilequalität wählen, Entsperrung, Checkliste und Unterschrift erfassen.', 'Réception en 45 secondes : scannez l\'IMEI, choisissez la qualité de la pièce, saisissez le déverrouillage, la checklist et la signature.'],
            'erepair.section.boardSubtitle' => ['Le riparazioni per stato, con il conto alla rovescia delle express e la consegna con cancellazione delle credenziali.', 'Repairs by status with the express countdown and the handover that wipes the credentials.', 'Reparaturen nach Status mit Express-Countdown und Übergabe mit Löschung der Zugangsdaten.', 'Les réparations par statut, avec le compte à rebours express et la remise qui efface les identifiants.'],
            'erepair.section.partsSubtitle' => ['Ricambi per qualità con giacenza del cassetto e pratiche RMA verso i fornitori.', 'Parts by quality with the drawer stock and the supplier RMA claims.', 'Teile nach Qualität mit Schubladenbestand und Lieferanten-RMA.', 'Pièces par qualité avec le stock du tiroir et les dossiers RMA fournisseurs.'],
            'erepair.section.networkSubtitle' => ['Laboratori partner B2B, dispositivi sostitutivi, dispositivi non ritirati e acquisto di usato.', 'B2B partner shops, loaner devices, unclaimed devices and used-device buyback.', 'B2B-Partnerwerkstätten, Leihgeräte, nicht abgeholte Geräte und Gebrauchtgeräte-Ankauf.', 'Ateliers partenaires B2B, appareils de courtoisie, appareils non retirés et rachat d\'occasion.'],
            'erepair.section.deviceStep' => ['Dispositivo', 'Device', 'Gerät', 'Appareil'],
            'erepair.section.qualityStep' => ['Qualità del ricambio', 'Part quality', 'Teilequalität', 'Qualité de la pièce'],
            'erepair.section.customerStep' => ['Cliente e preventivo', 'Customer and quote', 'Kunde und Angebot', 'Client et devis'],
            'erepair.section.credentialsStep' => ['Sblocco del dispositivo', 'Device unlock', 'Gerätentsperrung', 'Déverrouillage de l\'appareil'],
            'erepair.section.checklistStep' => ['Checklist di accettazione e liberatorie', 'Intake checklist and waivers', 'Annahme-Checkliste und Haftungsverzicht', 'Checklist de réception et décharges'],
            'erepair.section.signatureStep' => ['Firma del cliente', 'Customer signature', 'Unterschrift des Kunden', 'Signature du client'],
            'erepair.section.resultTitle' => ['Ticket aperto', 'Ticket opened', 'Auftrag eröffnet', 'Ticket ouvert'],
            'erepair.section.loaner' => ['Dispositivo sostitutivo', 'Loaner device', 'Leihgerät', 'Appareil de courtoisie'],
            'erepair.section.quote' => ['Preventivo al microscopio', 'Microscope quote', 'Mikroskop-Angebot', 'Devis au microscope'],
            'erepair.section.credentials' => ['Credenziali del cliente', 'Customer credentials', 'Zugangsdaten des Kunden', 'Identifiants du client'],
            'erepair.section.part' => ['Ricambio', 'Spare part', 'Ersatzteil', 'Pièce détachée'],
            'erepair.section.dealerOrders' => ['Ordini dei laboratori partner', 'Partner shop orders', 'Aufträge der Partnerwerkstätten', 'Commandes des ateliers partenaires'],
            'erepair.section.billing' => ['Fatturazione cumulativa mensile', 'Monthly cumulative billing', 'Monatliche Sammelabrechnung', 'Facturation mensuelle cumulée'],
            'erepair.tab.catalogue' => ['Ricambi', 'Parts', 'Teile', 'Pièces'],
            'erepair.tab.rma' => ['RMA fornitori', 'Supplier RMA', 'Lieferanten-RMA', 'RMA fournisseurs'],
            'erepair.tab.parts' => ['Ricambi montati', 'Fitted parts', 'Verbaute Teile', 'Pièces posées'],
            'erepair.tab.workshop' => ['Banco', 'Bench', 'Werkbank', 'Établi'],
            'erepair.tab.handover' => ['Controllo finale e consegna', 'Final check and handover', 'Endkontrolle und Übergabe', 'Contrôle final et remise'],
            'erepair.tab.dealers' => ['Laboratori partner B2B', 'B2B partner shops', 'B2B-Partnerwerkstätten', 'Ateliers partenaires B2B'],
            'erepair.tab.loaners' => ['Dispositivi sostitutivi', 'Loaner devices', 'Leihgeräte', 'Appareils de courtoisie'],
            'erepair.tab.unclaimed' => ['Non ritirati', 'Unclaimed', 'Nicht abgeholt', 'Non retirés'],
            'erepair.tab.buyback' => ['Acquisto usato', 'Buyback', 'Ankauf', 'Rachat'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'erepair.kpi.expressOverdue' => ['Express in ritardo', 'Express overdue', 'Express überfällig', 'Express en retard'],
            'erepair.kpi.pendingQuotes' => ['Preventivi in attesa', 'Quotes waiting', 'Offene Angebote', 'Devis en attente'],
            'erepair.kpi.lowStock' => ['Ricambi sotto scorta', 'Parts below reorder level', 'Teile unter Mindestbestand', 'Pièces sous le stock minimal'],
            'erepair.kpi.openRma' => ['RMA aperte', 'Open RMA', 'Offene RMA', 'RMA ouverts'],
            'erepair.kpi.credentialsHeld' => ['Credenziali in custodia', 'Credentials held', 'Gespeicherte Zugangsdaten', 'Identifiants conservés'],
            'erepair.kpi.unclaimed' => ['Dispositivi non ritirati', 'Unclaimed devices', 'Nicht abgeholte Geräte', 'Appareils non retirés'],
            'erepair.label.tray' => ['Vassoio ESD', 'ESD tray', 'ESD-Schale', 'Bac ESD'],
            'erepair.label.scanToTrack' => ['Inquadra per seguire la riparazione', 'Scan to follow the repair', 'Scannen, um die Reparatur zu verfolgen', 'Scannez pour suivre la réparation'],
            'erepair.express.minutes' => ['{count} minuti', '{count} minutes', '{count} Minuten', '{count} minutes'],
            'erepair.express.overdue' => ['In ritardo', 'Overdue', 'Überfällig', 'En retard'],
            'erepair.imei.valid' => ['IMEI valido', 'Valid IMEI', 'Gültige IMEI', 'IMEI valide'],
            'erepair.imei.serial' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'erepair.imei.invalid' => ['IMEI non valido (Luhn)', 'Invalid IMEI (Luhn)', 'Ungültige IMEI (Luhn)', 'IMEI invalide (Luhn)'],
            'erepair.fmi.warning' => ['Find My / iCloud attivo: serve lo sblocco del cliente', 'Find My / iCloud is on: the customer must unlock it', 'Find My / iCloud aktiv: der Kunde muss entsperren', 'Find My / iCloud activé : le client doit le déverrouiller'],
            'erepair.quality.none' => ['Nessun ricambio in elenco per questo modello: inserisci l\'IMEI per vedere le qualità disponibili.', 'No part listed for this model: enter the IMEI to see the available qualities.', 'Kein Teil für dieses Modell gelistet: IMEI eingeben, um die verfügbaren Qualitäten zu sehen.', 'Aucune pièce listée pour ce modèle : saisissez l\'IMEI pour voir les qualités disponibles.'],
            'erepair.quality.stock' => ['{count} in cassetto {bin}', '{count} in drawer {bin}', '{count} in Schublade {bin}', '{count} dans le tiroir {bin}'],
            'erepair.credentials.pattern' => ['Sequenza Android', 'Android pattern', 'Android-Muster', 'Schéma Android'],
            'erepair.credentials.pin' => ['PIN / password', 'PIN / password', 'PIN / Passwort', 'PIN / mot de passe'],
            'erepair.credentials.none' => ['Nessuno sblocco', 'No unlock', 'Keine Entsperrung', 'Aucun déverrouillage'],
            'erepair.gdpr.autoWipe' => ['Cancellazione automatica GDPR / nLPD al ritiro', 'GDPR / nLPD auto-wipe at pickup', 'DSGVO- / nDSG-Autolöschung bei Abholung', 'Effacement automatique RGPD / nLPD au retrait'],
            'erepair.gdpr.explain' => ['Il PIN e la sequenza vengono cifrati (AES-256), visibili solo ai tecnici autorizzati e cancellati in modo irreversibile alla consegna o all\'emissione della fattura.', 'The PIN and the pattern are encrypted (AES-256), visible only to authorised technicians and wiped irreversibly at handover or when the invoice is issued.', 'PIN und Muster werden verschlüsselt (AES-256), sind nur für berechtigte Techniker sichtbar und werden bei Übergabe oder Rechnungsstellung unwiderruflich gelöscht.', 'Le PIN et le schéma sont chiffrés (AES-256), visibles uniquement par les techniciens autorisés et effacés de façon irréversible à la remise ou à l\'émission de la facture.'],
            'erepair.gdpr.wipeOnInvoice' => ['Cancella le credenziali anche all\'emissione della fattura', 'Also wipe the credentials when the invoice is issued', 'Zugangsdaten auch bei Rechnungsstellung löschen', 'Effacer aussi les identifiants à l\'émission de la facture'],
            'erepair.gdpr.held' => ['Credenziali in custodia', 'Credentials held', 'Zugangsdaten gespeichert', 'Identifiants conservés'],
            'erepair.gdpr.wipedAt' => ['Credenziali cancellate il {at}', 'Credentials wiped on {at}', 'Zugangsdaten gelöscht am {at}', 'Identifiants effacés le {at}'],
            'erepair.gdpr.nothingHeld' => ['Nessuna credenziale in custodia.', 'No credentials held.', 'Keine Zugangsdaten gespeichert.', 'Aucun identifiant conservé.'],
            'erepair.gdpr.proof' => ['Prova di cancellazione: {hash}', 'Wipe proof: {hash}', 'Löschnachweis: {hash}', 'Preuve d\'effacement : {hash}'],
            'erepair.pattern.hint' => ['Disegna la sequenza sulla griglia 3x3', 'Draw the pattern on the 3x3 grid', 'Muster auf dem 3x3-Raster zeichnen', 'Dessinez le schéma sur la grille 3x3'],
            'erepair.pattern.clear' => ['Cancella e ridisegna', 'Clear and redraw', 'Löschen und neu zeichnen', 'Effacer et redessiner'],
            'erepair.pattern.valid' => ['Sequenza valida', 'Valid pattern', 'Gültiges Muster', 'Schéma valide'],
            'erepair.pattern.tooShort' => ['Servono almeno 4 punti', 'At least 4 dots are needed', 'Mindestens 4 Punkte nötig', 'Au moins 4 points sont nécessaires'],
            'erepair.signature.label' => ['Area di firma del cliente', 'Customer signature area', 'Unterschriftenfeld des Kunden', 'Zone de signature du client'],
            'erepair.signature.hint' => ['Firma qui con il dito o il mouse', 'Sign here with a finger or the mouse', 'Hier mit Finger oder Maus unterschreiben', 'Signez ici avec le doigt ou la souris'],
            'erepair.signature.captured' => ['Firma acquisita', 'Signature captured', 'Unterschrift erfasst', 'Signature enregistrée'],
            'erepair.signature.clear' => ['Cancella firma', 'Clear signature', 'Unterschrift löschen', 'Effacer la signature'],
            'erepair.checklist.allOk' => ['Tutto OK', 'All OK', 'Alles OK', 'Tout OK'],
            'erepair.checklist.reset' => ['Azzera', 'Reset', 'Zurücksetzen', 'Réinitialiser'],
            'erepair.checklist.missing' => ['{count} prove senza esito', '{count} tests without a result', '{count} Tests ohne Ergebnis', '{count} tests sans résultat'],
            'erepair.waiver.liquid' => ['Danno da liquidi / esclusione dalla garanzia', 'Liquid damage / no warranty', 'Flüssigkeitsschaden / keine Garantie', 'Dégât des liquides / sans garantie'],
            'erepair.waiver.untestable' => ['Non testabile all\'accettazione (schermo nero o rotto)', 'Untestable on intake (blank or broken screen)', 'Bei Annahme nicht testbar (schwarzer oder defekter Bildschirm)', 'Non testable à la réception (écran noir ou cassé)'],
            'erepair.waiver.statement' => ['Con la firma il cliente accetta le condizioni di riparazione, l\'esclusione dalla garanzia in caso di liquidi e che un dispositivo non testabile può avere guasti non rilevati all\'accettazione.', 'By signing, the customer accepts the repair terms, the loss of warranty after liquid damage and that a device that cannot be tested may have faults not detected at intake.', 'Mit der Unterschrift akzeptiert der Kunde die Reparaturbedingungen, den Garantieverlust bei Flüssigkeitsschäden und dass ein nicht testbares Gerät bei der Annahme unentdeckte Fehler haben kann.', 'En signant, le client accepte les conditions de réparation, la perte de garantie après un dégât des liquides et qu\'un appareil non testable peut avoir des défauts non détectés à la réception.'],
            'erepair.blocker.imei' => ['Inserisci un IMEI valido o un numero di serie.', 'Enter a valid IMEI or a serial number.', 'Gültige IMEI oder Seriennummer eingeben.', 'Saisissez un IMEI valide ou un numéro de série.'],
            'erepair.blocker.customer' => ['Inserisci il nome del cliente.', 'Enter the customer name.', 'Namen des Kunden eingeben.', 'Saisissez le nom du client.'],
            'erepair.blocker.liquid' => ['Un danno da liquidi richiede l\'esclusione dalla garanzia.', 'Liquid damage needs the no-warranty acknowledgement.', 'Flüssigkeitsschäden erfordern den Garantieausschluss.', 'Un dégât des liquides exige l\'exclusion de garantie.'],
            'erepair.blocker.pattern' => ['La sequenza deve unire almeno 4 punti.', 'The pattern must join at least 4 dots.', 'Das Muster muss mindestens 4 Punkte verbinden.', 'Le schéma doit relier au moins 4 points.'],
            'erepair.blocker.checklist' => ['Completa la checklist o segna il dispositivo come non testabile.', 'Complete the checklist or mark the device as untestable.', 'Checkliste vervollständigen oder Gerät als nicht testbar markieren.', 'Complétez la checklist ou marquez l\'appareil comme non testable.'],
            'erepair.blocker.signature' => ['Serve la firma del cliente.', 'The customer signature is needed.', 'Die Unterschrift des Kunden fehlt.', 'La signature du client est nécessaire.'],
            'erepair.handover.confirm' => ['Conferma la consegna del dispositivo al cliente.', 'Confirm the handover of the device to the customer.', 'Übergabe des Geräts an den Kunden bestätigen.', 'Confirmez la remise de l\'appareil au client.'],
            'erepair.handover.wipeNotice' => ['Alla consegna il PIN e la sequenza vengono cancellati in modo irreversibile e il dispositivo sostitutivo rientra.', 'At handover the PIN and the pattern are wiped irreversibly and the loaner comes back.', 'Bei der Übergabe werden PIN und Muster unwiderruflich gelöscht und das Leihgerät kommt zurück.', 'À la remise, le PIN et le schéma sont effacés de façon irréversible et l\'appareil de courtoisie revient.'],
            'erepair.handover.wiped' => ['Dispositivo consegnato: PIN e sequenza cancellati definitivamente.', 'Device handed over: the PIN and the pattern were wiped for good.', 'Gerät übergeben: PIN und Muster endgültig gelöscht.', 'Appareil remis : le PIN et le schéma ont été effacés définitivement.'],
            'erepair.handover.notYet' => ['La riparazione non è ancora arrivata al controllo finale.', 'The repair has not reached the final check yet.', 'Die Reparatur hat die Endkontrolle noch nicht erreicht.', 'La réparation n\'a pas encore atteint le contrôle final.'],
            'erepair.loaner.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'erepair.loaner.onLoan' => ['In prestito', 'On loan', 'Verliehen', 'Prêté'],
            'erepair.months' => ['{count} mesi', '{count} months', '{count} Monate', '{count} mois'],
            'erepair.billing.summary' => ['{count} ordini, totale {total} {currency}', '{count} orders, total {total} {currency}', '{count} Aufträge, Summe {total} {currency}', '{count} commandes, total {total} {currency}'],
            'erepair.billing.none' => ['Nessun ordine completato da fatturare nel mese.', 'No completed order to bill in the month.', 'Keine abgeschlossenen Aufträge zur Abrechnung im Monat.', 'Aucune commande terminée à facturer dans le mois.'],
            'erepair.unclaimed.ladder' => ['Solleciti a 15, 30, 60, 90 e 180 giorni; l\'ultimo annuncia lo smaltimento RAEE.', 'Reminders at 15, 30, 60, 90 and 180 days; the last one announces the WEEE disposal.', 'Erinnerungen nach 15, 30, 60, 90 und 180 Tagen; die letzte kündigt die Entsorgung als Elektroschrott an.', 'Rappels à 15, 30, 60, 90 et 180 jours ; le dernier annonce l\'élimination DEEE.'],
            'erepair.unclaimed.next' => ['prossimo a {days} giorni', 'next at {days} days', 'nächste nach {days} Tagen', 'prochain à {days} jours'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'erepair.message.ticketCreated' => ['Il ticket di riparazione è stato aperto.', 'The repair ticket was opened.', 'Der Reparaturauftrag wurde eröffnet.', 'Le ticket de réparation a été ouvert.'],
            'erepair.message.ticketMoved' => ['Il ticket è stato spostato.', 'The ticket was moved.', 'Der Auftrag wurde verschoben.', 'Le ticket a été déplacé.'],
            'erepair.message.partFitted' => ['Il ricambio è stato montato.', 'The part was fitted.', 'Das Teil wurde verbaut.', 'La pièce a été posée.'],
            'erepair.message.rmaOpened' => ['La pratica RMA è stata aperta.', 'The RMA claim was opened.', 'Der RMA-Vorgang wurde eröffnet.', 'Le dossier RMA a été ouvert.'],
            'erepair.message.loanerAssigned' => ['Il dispositivo sostitutivo è stato assegnato.', 'The loaner device was assigned.', 'Das Leihgerät wurde zugewiesen.', 'L\'appareil de courtoisie a été attribué.'],
            'erepair.message.loanerReturned' => ['Il dispositivo sostitutivo è rientrato.', 'The loaner device came back.', 'Das Leihgerät ist zurück.', 'L\'appareil de courtoisie est revenu.'],
            'erepair.message.quoteSent' => ['Il preventivo è stato inviato al cliente.', 'The quote was sent to the customer.', 'Das Angebot wurde an den Kunden gesendet.', 'Le devis a été envoyé au client.'],
            'erepair.message.credentialsRevealed' => ['Credenziali mostrate: l\'accesso è stato registrato.', 'Credentials shown: the access was logged.', 'Zugangsdaten angezeigt: Zugriff protokolliert.', 'Identifiants affichés : l\'accès a été enregistré.'],
            'erepair.message.ticketReady' => ['Riparazione chiusa: il cliente è stato avvisato.', 'Repair completed: the customer was notified.', 'Reparatur abgeschlossen: Kunde benachrichtigt.', 'Réparation terminée : le client a été prévenu.'],
            'erepair.message.readyNotNotified' => ['Riparazione chiusa, ma il messaggio al cliente non è partito: avvisalo a mano.', 'Repair completed, but the message to the customer was not delivered: call them.', 'Reparatur abgeschlossen, aber die Nachricht an den Kunden ging nicht raus: bitte anrufen.', 'Réparation terminée, mais le message au client n\'est pas parti : appelez-le.'],
            'erepair.message.readyWithFailures' => ['Riparazione chiusa con {count} prove non superate.', 'Repair completed with {count} failed tests.', 'Reparatur abgeschlossen mit {count} nicht bestandenen Tests.', 'Réparation terminée avec {count} tests échoués.'],
            'erepair.message.ticketDelivered' => ['Dispositivo consegnato: credenziali cancellate.', 'Device handed over: credentials wiped.', 'Gerät übergeben: Zugangsdaten gelöscht.', 'Appareil remis : identifiants effacés.'],
            'erepair.message.ticketAbandoned' => ['Il dispositivo è stato chiuso come non ritirato.', 'The device was closed as unclaimed.', 'Das Gerät wurde als nicht abgeholt abgeschlossen.', 'L\'appareil a été clôturé comme non retiré.'],
            'erepair.message.partSaved' => ['Il ricambio è stato salvato.', 'The part was saved.', 'Das Teil wurde gespeichert.', 'La pièce a été enregistrée.'],
            'erepair.message.stockAdjusted' => ['La giacenza è stata aggiornata.', 'The stock was updated.', 'Der Bestand wurde aktualisiert.', 'Le stock a été mis à jour.'],
            'erepair.message.rmaSaved' => ['La pratica RMA è stata aggiornata.', 'The RMA claim was updated.', 'Der RMA-Vorgang wurde aktualisiert.', 'Le dossier RMA a été mis à jour.'],
            'erepair.message.dealerSaved' => ['Il laboratorio partner è stato salvato.', 'The partner shop was saved.', 'Die Partnerwerkstatt wurde gespeichert.', 'L\'atelier partenaire a été enregistré.'],
            'erepair.message.dealerDeleted' => ['Il laboratorio partner è stato eliminato.', 'The partner shop was deleted.', 'Die Partnerwerkstatt wurde gelöscht.', 'L\'atelier partenaire a été supprimé.'],
            'erepair.message.orderSubmitted' => ['L\'ordine è stato registrato.', 'The order was submitted.', 'Der Auftrag wurde erfasst.', 'La commande a été enregistrée.'],
            'erepair.message.orderSaved' => ['L\'ordine è stato aggiornato.', 'The order was updated.', 'Der Auftrag wurde aktualisiert.', 'La commande a été mise à jour.'],
            'erepair.message.billingClosed' => ['Gli ordini del mese sono stati chiusi.', 'The orders of the month were closed.', 'Die Aufträge des Monats wurden abgeschlossen.', 'Les commandes du mois ont été clôturées.'],
            'erepair.message.loanerSaved' => ['Il dispositivo sostitutivo è stato salvato.', 'The loaner device was saved.', 'Das Leihgerät wurde gespeichert.', 'L\'appareil de courtoisie a été enregistré.'],
            'erepair.message.loanerDeleted' => ['Il dispositivo sostitutivo è stato eliminato.', 'The loaner device was deleted.', 'Das Leihgerät wurde gelöscht.', 'L\'appareil de courtoisie a été supprimé.'],
            'erepair.message.remindersRun' => ['I solleciti dovuti sono stati inviati.', 'The due reminders were sent.', 'Die fälligen Erinnerungen wurden versendet.', 'Les rappels dus ont été envoyés.'],
            'erepair.message.buybackRecorded' => ['L\'acquisto è stato registrato.', 'The purchase was recorded.', 'Der Ankauf wurde erfasst.', 'L\'achat a été enregistré.'],
            'erepair.message.quoteApproved' => ['Grazie, il costo aggiuntivo è stato approvato.', 'Thank you, the extra cost was approved.', 'Danke, die Mehrkosten wurden genehmigt.', 'Merci, le coût supplémentaire a été approuvé.'],
            'erepair.message.quoteRejected' => ['Il costo aggiuntivo è stato rifiutato.', 'The extra cost was rejected.', 'Die Mehrkosten wurden abgelehnt.', 'Le coût supplémentaire a été refusé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function public(): array
    {
        return [
            'erepair.public.language' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'erepair.public.notFound' => ['Questa pagina di riparazione non esiste.', 'This repair page does not exist.', 'Diese Reparaturseite existiert nicht.', 'Cette page de réparation n\'existe pas.'],
            'erepair.public.step.intake' => ['Accettato', 'Received', 'Angenommen', 'Reçu'],
            'erepair.public.step.repair' => ['In riparazione', 'In repair', 'In Reparatur', 'En réparation'],
            'erepair.public.step.ready' => ['Pronto', 'Ready', 'Bereit', 'Prêt'],
            'erepair.public.step.delivered' => ['Consegnato', 'Delivered', 'Übergeben', 'Remis'],
            'erepair.public.remaining' => ['Tempo stimato: {time}', 'Estimated time: {time}', 'Geschätzte Zeit: {time}', 'Temps estimé : {time}'],
            'erepair.public.ready' => ['Il tuo dispositivo è pronto per il ritiro.', 'Your device is ready for pickup.', 'Ihr Gerät ist abholbereit.', 'Votre appareil est prêt à être retiré.'],
            'erepair.public.balance' => ['Saldo da pagare: {balance} {currency}. Orari: {hours}.', 'Balance due: {balance} {currency}. Opening hours: {hours}.', 'Offener Betrag: {balance} {currency}. Öffnungszeiten: {hours}.', 'Solde à payer : {balance} {currency}. Horaires : {hours}.'],
            'erepair.public.wiped' => ['Il tuo PIN e la tua sequenza di sblocco sono stati cancellati.', 'Your PIN and unlock pattern were wiped.', 'Ihre PIN und Ihr Entsperrmuster wurden gelöscht.', 'Votre PIN et votre schéma de déverrouillage ont été effacés.'],
            'erepair.public.wipeNotice' => ['Il PIN e la sequenza di sblocco saranno cancellati alla consegna.', 'Your PIN and unlock pattern will be wiped at handover.', 'PIN und Entsperrmuster werden bei der Übergabe gelöscht.', 'Le PIN et le schéma de déverrouillage seront effacés à la remise.'],
            'erepair.public.quoteWaiting' => ['Serve la tua approvazione di un costo aggiuntivo: usa il link che ti abbiamo inviato.', 'We need your approval of an extra cost: use the link we sent you.', 'Wir brauchen Ihre Genehmigung für Mehrkosten: nutzen Sie den gesendeten Link.', 'Nous avons besoin de votre accord pour un coût supplémentaire : utilisez le lien envoyé.'],
            'erepair.public.quoteTitle' => ['Costo aggiuntivo da approvare', 'Extra cost to approve', 'Mehrkosten zur Genehmigung', 'Coût supplémentaire à approuver'],
            'erepair.public.approve' => ['Approvo', 'Approve', 'Genehmigen', 'J\'approuve'],
            'erepair.public.reject' => ['Rifiuto', 'Reject', 'Ablehnen', 'Je refuse'],
            'erepair.public.expires' => ['Il link scade il {at}.', 'The link expires on {at}.', 'Der Link läuft am {at} ab.', 'Le lien expire le {at}.'],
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
